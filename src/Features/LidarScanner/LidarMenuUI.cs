using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Builds and synchronizes the "[ ] Blackout Mode" toggle on the top-left of the Run Settings
    /// presets screen (<see cref="PreRunScript.presetsMenu"/>), hiding the duplicate row in the
    /// custom settings sidebar, preserving selection across difficulty preset changes, and hiding
    /// automatically when advancing to Character Select.
    /// </summary>
    public static class LidarMenuUI
    {
        public const string RootObjectName = "CU_LiDAR_Blackout_BlackoutModeToggle";
        private const string TooltipTitle = "Blackout Mode";
        private const string TooltipDescription =
            "Start blind in absolute darkness with a Basic LiDAR Scanner. Upgrade it with chips into an Odradek.";

        private static bool _selected;
        private static GameObject _activeToggleObject;
        private static Toggle _activeToggle;
        private static RunSettingDisplay _hiddenDisplay;

        private static Type _tmpType;
        private static PropertyInfo _tmpTextProp;
        private static PropertyInfo _tmpFontSizeProp;
        private static PropertyInfo _tmpColorProp;
        private static PropertyInfo _tmpRaycastProp;
        private static PropertyInfo _tmpWordWrapProp;

        /// <summary>Current menu selection state for Blackout Mode.</summary>
        public static bool Selected => _selected;

        /// <summary>Root GameObject of the active menu toggle (for diagnostics and tests).</summary>
        public static GameObject ActiveToggleObject => _activeToggleObject;

        /// <summary>
        /// Attaches the top-left Blackout Mode toggle to <see cref="PreRunScript.presetsMenu"/>
        /// (falling back to <see cref="PreRunScript.runSettingsScreen"/>) and hides the duplicate
        /// custom-sidebar entry.
        /// </summary>
        public static void Attach(PreRunScript preRun)
        {
            if (preRun == null || preRun.runSettingsScreen == null)
                return;

            _hiddenDisplay = HideSidebarDuplicate(preRun);
            Transform parent = preRun.presetsMenu != null
                ? (Transform)preRun.presetsMenu
                : preRun.runSettingsScreen.transform;

            Transform existing = parent.Find(RootObjectName);
            if (existing != null)
            {
                _activeToggleObject = existing.gameObject;
                _activeToggle = existing.GetComponentInChildren<Toggle>(true);
                EnsureVisibilitySync(preRun, _activeToggleObject);
                ApplyToRunSettings(preRun);
                return;
            }

            GameObject container = CreateContainer(parent);
            _activeToggleObject = container;
            _activeToggle = AttachCheckbox(container, preRun, _hiddenDisplay);
            AttachLabel(container.transform, _hiddenDisplay);
            AttachTooltip(container);
            EnsureVisibilitySync(preRun, container);

            ApplyToRunSettings(preRun);
        }

        /// <summary>
        /// Restores the player's Blackout Mode toggle state after switching difficulty presets.
        /// </summary>
        public static void SyncAfterPreset(PreRunScript preRun)
        {
            ApplyToRunSettings(preRun);
        }

        /// <summary>
        /// Syncs the checkbox state from <see cref="PreRunScript.runSettings"/> (e.g. after
        /// pasting run settings from clipboard).
        /// </summary>
        public static void SyncFromRunSettings(PreRunScript preRun)
        {
            if (preRun?.runSettings == null)
                return;

            if (preRun.runSettings.TryGetValue(LidarGameMode.RunSettingKey, out object val) && val is bool enabled)
                _selected = enabled;

            if (_activeToggle != null)
                _activeToggle.SetIsOnWithoutNotify(_selected);
        }

        /// <summary>
        /// Writes the current Blackout Mode checkbox state into <see cref="PreRunScript.runSettings"/>.
        /// </summary>
        public static void ApplyToRunSettings(PreRunScript preRun)
        {
            if (preRun?.runSettings == null)
                return;

            preRun.runSettings[LidarGameMode.RunSettingKey] = _selected;
            if (_activeToggle != null)
                _activeToggle.SetIsOnWithoutNotify(_selected);
            if (_hiddenDisplay != null)
                _hiddenDisplay.UpdateSettingDisplay(preRun.runSettings);
        }

        private static RunSettingDisplay HideSidebarDuplicate(PreRunScript preRun)
        {
            if (preRun.runSettingObjects == null)
                return null;

            for (int i = 0; i < preRun.runSettingObjects.Count; i++)
            {
                RunSettingDisplay display = preRun.runSettingObjects[i];
                if (display == null || display.associated == null)
                    continue;
                if (!string.Equals(display.associated.name, LidarGameMode.RunSettingKey, StringComparison.Ordinal))
                    continue;

                RectTransform rowRt = display.GetComponent<RectTransform>();
                if (rowRt != null && preRun.customSettingContent != null && i == preRun.runSettingObjects.Count - 1)
                {
                    float trimmedHeight = Mathf.Max(0f, preRun.customSettingContent.sizeDelta.y - (rowRt.sizeDelta.y - 3f));
                    preRun.customSettingContent.sizeDelta = new Vector2(preRun.customSettingContent.sizeDelta.x, trimmedHeight);
                }

                display.gameObject.SetActive(false);
                return display;
            }

            return null;
        }

        private static GameObject CreateContainer(Transform parent)
        {
            var container = new GameObject(RootObjectName, typeof(RectTransform), typeof(Image));
            container.transform.SetParent(parent, false);

            RectTransform rt = container.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -14f);
            rt.sizeDelta = new Vector2(246f, 36f);

            // Transparent hit area matching the top header bar (border sits only on the checkbox).
            Image hitArea = container.GetComponent<Image>();
            hitArea.color = new Color(0f, 0f, 0f, 0f);
            hitArea.raycastTarget = true;

            return container;
        }

        private static void EnsureVisibilitySync(PreRunScript preRun, GameObject container)
        {
            LidarMenuVisibilitySync sync = preRun.GetComponent<LidarMenuVisibilitySync>();
            if (sync == null)
                sync = preRun.gameObject.AddComponent<LidarMenuVisibilitySync>();

            sync.Bind(preRun, container);
        }

        private static void AttachLabel(Transform container, RunSettingDisplay templateRow)
        {
            if (templateRow != null && templateRow.transform.childCount > 0)
            {
                GameObject clonedLabel = UnityEngine.Object.Instantiate(templateRow.transform.GetChild(0).gameObject, container, false);
                clonedLabel.name = "Label";

                UITooltip oldTooltip = clonedLabel.GetComponent<UITooltip>();
                if (oldTooltip != null)
                    UnityEngine.Object.Destroy(oldTooltip);

                RectTransform rt = clonedLabel.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.offsetMin = new Vector2(42f, 2f);
                    rt.offsetMax = new Vector2(-6f, -2f);
                }

                if (ConfigureClonedTmp(clonedLabel, TooltipTitle))
                    return;

                UnityEngine.Object.Destroy(clonedLabel);
            }

            CreateFallbackLabel(container, TooltipTitle);
        }

        private static bool ConfigureClonedTmp(GameObject go, string text)
        {
            Component tmp = FindTmpComponent(go);
            if (tmp == null)
                return false;

            EnsureTmpReflection(tmp.GetType());
            _tmpTextProp?.SetValue(tmp, text);
            _tmpFontSizeProp?.SetValue(tmp, 22f);
            _tmpColorProp?.SetValue(tmp, Color.white);
            _tmpRaycastProp?.SetValue(tmp, false);
            _tmpWordWrapProp?.SetValue(tmp, false);
            return true;
        }

        private static Component FindTmpComponent(GameObject go)
        {
            Component[] components = go.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                Component c = components[i];
                if (c != null && c.GetType().FullName == "TMPro.TextMeshProUGUI")
                    return c;
            }
            return null;
        }

        private static void EnsureTmpReflection(Type type)
        {
            if (_tmpType == type)
                return;

            _tmpType = type;
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
            _tmpTextProp = type.GetProperty("text", flags);
            _tmpFontSizeProp = type.GetProperty("fontSize", flags);
            _tmpColorProp = type.GetProperty("color", flags);
            _tmpRaycastProp = type.GetProperty("raycastTarget", flags);
            _tmpWordWrapProp = type.GetProperty("enableWordWrapping", flags);
        }

        private static void CreateFallbackLabel(Transform container, string text)
        {
            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(container, false);

            RectTransform rt = labelGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(42f, 2f);
            rt.offsetMax = new Vector2(-6f, -2f);

            Text label = labelGo.GetComponent<Text>();
            label.text = text;
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 18;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private static Toggle AttachCheckbox(GameObject container, PreRunScript preRun, RunSettingDisplay templateRow)
        {
            Toggle toggle = null;
            if (templateRow != null && templateRow.transform.childCount > 1)
            {
                GameObject clonedToggle = UnityEngine.Object.Instantiate(templateRow.transform.GetChild(1).gameObject, container.transform, false);
                clonedToggle.name = "Checkbox";
                toggle = clonedToggle.GetComponent<Toggle>();

                RectTransform rt = clonedToggle.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0f, 0.5f);
                    rt.anchorMax = new Vector2(0f, 0.5f);
                    rt.pivot = new Vector2(0f, 0.5f);
                    rt.anchoredPosition = new Vector2(6f, 0f);
                    rt.sizeDelta = new Vector2(26f, 26f);
                }
            }

            if (toggle == null)
                toggle = CreateFallbackCheckbox(container.transform);

            toggle.onValueChanged = new Toggle.ToggleEvent();
            toggle.SetIsOnWithoutNotify(_selected);
            toggle.onValueChanged.AddListener(isOn => OnToggleChanged(preRun, isOn));

            Button boxButton = container.AddComponent<Button>();
            boxButton.transition = Selectable.Transition.None;
            boxButton.onClick.AddListener(() => toggle.isOn = !toggle.isOn);

            return toggle;
        }

        private static Toggle CreateFallbackCheckbox(Transform container)
        {
            var boxGo = new GameObject("Checkbox", typeof(RectTransform), typeof(Image), typeof(Toggle));
            boxGo.transform.SetParent(container, false);
            RectTransform rt = boxGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(6f, 0f);
            rt.sizeDelta = new Vector2(24f, 24f);

            Image border = boxGo.GetComponent<Image>();
            border.color = Color.white;

            var innerGo = new GameObject("CheckBg", typeof(RectTransform), typeof(Image));
            innerGo.transform.SetParent(boxGo.transform, false);
            RectTransform innerRt = innerGo.GetComponent<RectTransform>();
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.offsetMin = new Vector2(2f, 2f);
            innerRt.offsetMax = new Vector2(-2f, -2f);
            innerGo.GetComponent<Image>().color = Color.black;

            var markGo = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            markGo.transform.SetParent(innerGo.transform, false);
            RectTransform markRt = markGo.GetComponent<RectTransform>();
            markRt.anchorMin = Vector2.zero;
            markRt.anchorMax = Vector2.one;
            markRt.offsetMin = new Vector2(3f, 3f);
            markRt.offsetMax = new Vector2(-3f, -3f);
            Image mark = markGo.GetComponent<Image>();
            mark.color = Color.white;

            Toggle toggle = boxGo.GetComponent<Toggle>();
            toggle.targetGraphic = border;
            toggle.graphic = mark;
            return toggle;
        }

        private static void AttachTooltip(GameObject container)
        {
            UITooltip tooltip = container.AddComponent<UITooltip>();
            tooltip.skipLocale = true;
            tooltip.tipName = TooltipTitle;
            tooltip.tipDesc = TooltipDescription;
        }

        private static void OnToggleChanged(PreRunScript preRun, bool isOn)
        {
            _selected = isOn;
            if (preRun?.runSettings == null)
                return;

            preRun.runSettings[LidarGameMode.RunSettingKey] = _selected;
            if (_hiddenDisplay != null)
                _hiddenDisplay.UpdateSettingDisplay(preRun.runSettings);
        }
    }

    /// <summary>
    /// Keeps the Blackout Mode toggle visible strictly on the Run Settings presets screen and
    /// hidden when advancing to Character Select (Next) or leaving Run Settings.
    /// </summary>
    internal sealed class LidarMenuVisibilitySync : MonoBehaviour
    {
        private PreRunScript _preRun;
        private GameObject _toggleRoot;

        public void Bind(PreRunScript preRun, GameObject toggleRoot)
        {
            _preRun = preRun;
            _toggleRoot = toggleRoot;
            SyncNow();
        }

        private void LateUpdate()
        {
            SyncNow();
        }

        private void SyncNow()
        {
            if (_preRun == null || _toggleRoot == null)
                return;

            bool charSelectActive = _preRun.charImages != null &&
                                    _preRun.charImages.Count > 0 &&
                                    _preRun.charImages[0] != null &&
                                    _preRun.charImages[0].gameObject.activeInHierarchy;

            // When parented to presetsMenu, its own active state already hides/shows the toggle
            // synchronously; only deactivate self if Character Select is open on top or fallback-parented.
            bool shouldBeActiveSelf = !charSelectActive;
            if (_preRun.presetsMenu != null && _toggleRoot.transform.parent != _preRun.presetsMenu)
                shouldBeActiveSelf &= _preRun.presetsMenu.gameObject.activeInHierarchy;

            if (_toggleRoot.activeSelf != shouldBeActiveSelf)
                _toggleRoot.SetActive(shouldBeActiveSelf);
        }
    }
}
