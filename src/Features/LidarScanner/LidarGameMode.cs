using System;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Manages the Blackout Mode run setting: registration in <see cref="RunSettings"/>,
    /// blindness and total blackout enforcement on run start/load, starting light replacement,
    /// and the F7 debug vision override.
    /// </summary>
    public static class LidarGameMode
    {
        public const string RunSettingKey = "blackoutmode";

        private static bool _inWorldPlacePlayer;

        /// <summary>
        /// True when a world is loaded and the active run settings enable Blackout Mode.
        /// </summary>
        public static bool IsBlackoutRunActive =>
            WorldGeneration.world != null &&
            WorldGeneration.runSettings != null &&
            WorldGeneration.runSettings.ContainsKey(RunSettingKey) &&
            WorldGeneration.GetRunSettingBool(RunSettingKey);

        /// <summary>True while debug vision override (F7) temporarily pauses blackout and blindness.</summary>
        public static bool DebugVisionOverride { get; private set; }

        internal static void SetInWorldPlacePlayer(bool active) => _inWorldPlacePlayer = active;

        /// <summary>
        /// Registers <see cref="RunSettingKey"/> in <see cref="RunSettings.settingTypes"/> and
        /// every preset in <see cref="RunSettings.presets"/> if not already present.
        /// </summary>
        public static void EnsureRunSettingRegistered()
        {
            if (RunSettings.settingTypes != null)
            {
                bool exists = false;
                for (int i = 0; i < RunSettings.settingTypes.Count; i++)
                {
                    RunSetting setting = RunSettings.settingTypes[i];
                    if (setting != null && string.Equals(setting.name, RunSettingKey, StringComparison.Ordinal))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                    RunSettings.settingTypes.Add(new RunSettingBool(RunSettingKey));
            }

            if (RunSettings.presets != null)
            {
                for (int i = 0; i < RunSettings.presets.Count; i++)
                {
                    RunSettingsPreset preset = RunSettings.presets[i];
                    if (preset?.presetValues != null && !preset.presetValues.ContainsKey(RunSettingKey))
                        preset.presetValues[RunSettingKey] = false;
                }
            }
        }

        /// <summary>
        /// Called after <see cref="WorldGeneration"/> initializes a new or loaded run.
        /// Applies blindness, total blackout, and guarantees a starting Basic LiDAR Scanner
        /// when <c>startingsupplies</c> is set to <c>0</c> ("none").
        /// </summary>
        public static void OnRunStarted(WorldGeneration world)
        {
            DebugVisionOverride = false;
            _inWorldPlacePlayer = false;

            if (!IsBlackoutRunActive)
            {
                if (LidarBlackout.Enabled)
                    LidarBlackout.SetMode(enabled: false, suppressTraps: false);
                return;
            }

            Body body = PlayerCamera.main != null ? PlayerCamera.main.body : null;
            if (body != null)
            {
                body.eyeGone = true;
                body.bothEyesGone = true;

                FacialExpression expression = body.GetComponentInChildren<FacialExpression>();
                if (expression != null)
                    expression.eyeTimeHealed = 500f;

                TryGrantScannerForNoSupplies(world, body);
            }

            LidarBlackout.SetMode(enabled: true, suppressTraps: true);
        }

        /// <summary>
        /// Toggles debug vision override during a Blackout Mode run, or toggles standard
        /// blackout during a normal run.
        /// </summary>
        public static void ToggleDebugVision()
        {
            if (!IsBlackoutRunActive)
            {
                LidarBlackout.Toggle();
                LidarOverlay.ShowHint(LidarBlackout.Enabled ? "Blackout: ON" : "Blackout: OFF");
                return;
            }

            DebugVisionOverride = !DebugVisionOverride;
            Body body = PlayerCamera.main != null ? PlayerCamera.main.body : null;

            if (DebugVisionOverride)
            {
                LidarBlackout.SetMode(enabled: false, suppressTraps: false);
                if (body != null)
                {
                    body.eyeGone = false;
                    body.bothEyesGone = false;
                }

                LidarOverlay.ShowHint("Debug Vision: ON (Blackout & blindness paused)");
            }
            else
            {
                LidarBlackout.SetMode(enabled: true, suppressTraps: true);
                if (body != null)
                {
                    body.eyeGone = true;
                    body.bothEyesGone = true;
                }

                LidarOverlay.ShowHint("Debug Vision: OFF (Blackout Mode active)");
            }
        }

        /// <summary>
        /// Returns true during Blackout Mode starting-supply placement when <paramref name="id"/>
        /// is a vanilla starting light (<c>emergencylight</c> or <c>lantern</c>) that should be
        /// replaced with the Basic LiDAR Scanner.
        /// </summary>
        public static bool ShouldReplaceStartingLight(string id)
        {
            if (!_inWorldPlacePlayer || !IsBlackoutRunActive || string.IsNullOrEmpty(id))
                return false;

            return string.Equals(id, "emergencylight", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(id, "lantern", StringComparison.OrdinalIgnoreCase);
        }

        private static void TryGrantScannerForNoSupplies(WorldGeneration world, Body body)
        {
            if (SaveSystem.loadedRun || world == null)
                return;
            if (world.biomeDepth != 0 || world.biomeOverride != WorldGeneration.OverrideSceneType.None)
                return;
            if (WorldGeneration.runSettings == null || !WorldGeneration.runSettings.ContainsKey("startingsupplies"))
                return;
            if (WorldGeneration.GetRunSettingInt("startingsupplies") != 0)
                return;

            GameObject go = Utils.Create(LidarSettings.ItemId, body.transform.position, 0f);
            Item scanner = go != null ? go.GetComponent<Item>() : null;
            if (scanner != null)
                body.PickUpItem(scanner, 3, force: true);
        }
    }
}
