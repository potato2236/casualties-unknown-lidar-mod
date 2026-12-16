using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// In-game IMGUI overlay with the live scanner settings (<see cref="LidarSettings.OverlayKey"/>)
    /// and short fading hints.
    /// </summary>
    public sealed class LidarOverlay : MonoBehaviour
    {
        private const string RootName = "CU_LiDAR_Blackout_LidarOverlay";

        private static LidarOverlay _instance;
        private static string _hintText;
        private static float _hintUntil;
        private static GUIStyle _titleStyle;
        private static GUIStyle _hintStyle;
        private static GUIStyle _statusStyle;

        private bool _visible;
        private Vector2 _scroll;

        /// <summary>True while the config panel is open.</summary>
        public static bool Visible => _instance != null && _instance._visible;

        public static void Ensure()
        {
            if (_instance != null)
                return;

            var go = new GameObject(RootName);
            Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            _instance = go.AddComponent<LidarOverlay>();
        }

        public static void Toggle()
        {
            Ensure();
            _instance._visible = !_instance._visible;
            LidarAudio.PlayOverlayToggle(_instance._visible);
        }

        public static void SetVisible(bool visible)
        {
            Ensure();
            _instance._visible = visible;
        }

        /// <summary>Shows a short fading hint (used by fan angle, pulse gating, and charge warnings).</summary>
        public static void ShowHint(string text)
        {
            _hintText = text;
            _hintUntil = Time.unscaledTime + 1.8f;
        }

        private void Update()
        {
            if (Input.GetKeyDown(LidarSettings.OverlayKey))
                Toggle();
        }

        /// <summary>Mouse wheel fan angle control used while the scanner is held or worn in game.</summary>
        public static void AdjustFanAngle(float wheelDelta)
        {
            if (Mathf.Abs(wheelDelta) < 0.0001f)
                return;

            LidarSettings.AdjustFanAngle(wheelDelta);
            float degPerRay = LidarSettings.LmbFanAngle / LidarSettings.FanRayCount;
            ShowHint($"Fan angle: {LidarSettings.LmbFanAngle:0.0}°   ({LidarSettings.FanRayCount} rays, {degPerRay:0.00}°/ray)");
        }

        private void OnGUI()
        {
            DrawHint();

            if (!_visible)
                return;

            DrawPanel();
        }

        private void DrawHint()
        {
            float now = Time.unscaledTime;
            if (string.IsNullOrEmpty(_hintText) || now >= _hintUntil)
                return;

            if (_hintStyle == null)
            {
                _hintStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 15,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(0.2f, 1f, 1f, 1f) }
                };
            }

            Color previous = GUI.color;
            GUI.color = new Color(0.2f, 1f, 1f, Mathf.Clamp01((_hintUntil - now) / 0.6f));
            GUI.Label(new Rect(Screen.width * 0.5f - 280f, Screen.height - 118f, 560f, 40f), _hintText, _hintStyle);
            GUI.color = previous;
        }

        private void DrawPanel()
        {
            EnsureStyles();

            const float margin = 16f;
            float width = Mathf.Min(540f, Screen.width - margin * 2f);
            float height = Mathf.Min(560f, Screen.height - margin * 2f);
            Rect panel = new Rect(margin, margin, width, height);

            Color previous = GUI.color;
            GUI.color = new Color(0.15f, 0.18f, 0.22f, 0.97f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = previous;

            GUILayout.BeginArea(new Rect(panel.x + 12f, panel.y + 8f, panel.width - 24f, panel.height - 16f));
            GUILayout.Label("LiDAR Scanner - live config", _titleStyle);
            GUILayout.Label(
                $"{LidarSettings.OverlayKey}: close   |   MMB: 360° pulse   |   F7: debug blackout/eyes   |   Wheel: fan angle 2..100°",
                _statusStyle);

            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));
            DrawScannerSliders();
            DrawPhysicsAndPulseSliders();
            DrawBlackoutAndActions();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private static void DrawScannerSliders()
        {
            LidarSettings.LmbInterval = Row(
                "Fan refresh interval, s", LidarSettings.LmbInterval,
                LidarSettings.MinLmbInterval, LidarSettings.MaxLmbInterval, "0.00");

            LidarSettings.LmbFanAngle = Row(
                "Fan angle (2..100), deg", LidarSettings.LmbFanAngle,
                LidarSettings.MinFanAngle, LidarSettings.MaxFanAngle, "0.0");

            LidarSettings.LmbFanRays = Mathf.RoundToInt(Row(
                "Fan ray count", LidarSettings.LmbFanRays,
                LidarSettings.MinFanRays, LidarSettings.MaxFanRays, "0"));
            float fanRes = LidarSettings.LmbFanAngle / LidarSettings.FanRayCount;
            GUILayout.Label($"   {LidarSettings.FanRayCount} rays ({fanRes:0.00}°/ray)", _statusStyle);

            LidarSettings.LmbRange = Row(
                "Fan range, units", LidarSettings.LmbRange,
                LidarSettings.MinLmbRange, LidarSettings.MaxLmbRange, "0.0");

            float prevDotSize = LidarSettings.DotSize;
            LidarSettings.DotSize = Row(
                "Mark size", LidarSettings.DotSize,
                LidarSettings.MinDotSize, LidarSettings.MaxDotSize, "0.00");
            if (!Mathf.Approximately(prevDotSize, LidarSettings.DotSize))
                LidarDots.MarkDirty();

            LidarSettings.BeamLifetime = Row(
                "Beam lifetime, s", LidarSettings.BeamLifetime,
                LidarSettings.MinBeamLifetime, LidarSettings.MaxBeamLifetime, "0.00");

            LidarSettings.BeamWidth = Row(
                "Beam width", LidarSettings.BeamWidth,
                LidarSettings.MinBeamWidth, LidarSettings.MaxBeamWidth, "0.000");

            LidarSettings.BeamIntensity = Row(
                "Beam intensity", LidarSettings.BeamIntensity,
                LidarSettings.MinBeamIntensity, LidarSettings.MaxBeamIntensity, "0.00");

            LidarSettings.BeamMaxDistance = Row(
                "Beam max distance", LidarSettings.BeamMaxDistance,
                LidarSettings.MinBeamMaxDistance, LidarSettings.MaxBeamMaxDistance, "0.0");
        }

        private static void DrawPhysicsAndPulseSliders()
        {
            GUILayout.Space(6f);
            GUILayout.Label("Wave Physics, Pulse Chip & Tracker", _titleStyle);

            LidarSettings.WaveSpeed = Row(
                "Wave speed, units/s", LidarSettings.WaveSpeed,
                LidarSettings.MinWaveSpeed, LidarSettings.MaxWaveSpeed, "0.0");

            LidarSettings.DepthLayerCount = Mathf.RoundToInt(Row(
                "Depth layer count", LidarSettings.DepthLayerCount, 1f, 4f, "0"));

            GUILayout.BeginHorizontal();
            GUILayout.Label("Ricochet reflections", _statusStyle, GUILayout.Width(220f));
            LidarSettings.RicochetEnabled = GUILayout.Toggle(LidarSettings.RicochetEnabled, "", GUILayout.Width(30f));
            GUILayout.EndHorizontal();

            LidarSettings.PulseCooldown = Row(
                "Pulse chip cooldown, s", LidarSettings.PulseCooldown,
                LidarSettings.MinPulseCooldown, LidarSettings.MaxPulseCooldown, "0.00");

            LidarSettings.PulseDuration = Row(
                "Pulse chip sweep time, s", LidarSettings.PulseDuration,
                LidarSettings.MinPulseDuration, LidarSettings.MaxPulseDuration, "0.0");

            LidarSettings.RayStep = Row(
                "Pulse chip ray step, deg", LidarSettings.RayStep,
                LidarSettings.MinRayStep, LidarSettings.MaxRayStep, "0.00");
            GUILayout.Label($"   {LidarSettings.PulseRayCount} rays per pulse wave", _statusStyle);

            LidarSettings.PulseRockBudget = Row(
                "Pulse rock budget, units", LidarSettings.PulseRockBudget,
                LidarSettings.MinPulseRockBudget, LidarSettings.MaxPulseRockBudget, "0.0");

            LidarSettings.PulseAirRange = Row(
                "Pulse air range, units", LidarSettings.PulseAirRange,
                LidarSettings.MinPulseAirRange, LidarSettings.MaxPulseAirRange, "0.0");

            LidarSettings.TrackerRadius = Row(
                "Threat tracker radius, units", LidarSettings.TrackerRadius,
                LidarSettings.MinTrackerRadius, LidarSettings.MaxTrackerRadius, "0.0");

            LidarSettings.Clamp();
        }

        private static void DrawBlackoutAndActions()
        {
            GUILayout.Space(8f);
            GUILayout.Label("Blackout Mode", _titleStyle);
            string blackoutHint = LidarGameMode.IsBlackoutRunActive
                ? "Blackout Run active  |  F7: debug blackout/eyes"
                : "B: toggle standalone  |  F7: debug blackout/eyes";
            GUILayout.Label(blackoutHint, _statusStyle);

            GUILayout.BeginHorizontal();
            if (LidarGameMode.IsBlackoutRunActive)
            {
                GUILayout.Label("Debug vision override (F7)", _statusStyle, GUILayout.Width(220f));
                bool dbg = LidarGameMode.DebugVisionOverride;
                bool newDbg = GUILayout.Toggle(dbg, "", GUILayout.Width(30f));
                if (newDbg != dbg)
                    LidarGameMode.ToggleDebugVision();
            }
            else
            {
                GUILayout.Label("Enabled", _statusStyle, GUILayout.Width(220f));
                bool blackout = LidarBlackout.Enabled;
                bool newBlackout = GUILayout.Toggle(blackout, "", GUILayout.Width(30f));
                if (newBlackout != blackout)
                {
                    LidarBlackout.Enabled = newBlackout;
                    LidarAudio.PlayOverlayToggle(newBlackout);
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear marks (F)"))
                LidarScannerService.ClearAll();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save to config"))
                LidarConfig.WriteBack();

            if (GUILayout.Button("Reset defaults"))
                LidarConfig.ResetToDefaults();
            GUILayout.EndHorizontal();

            GUILayout.Space(4f);
            GUILayout.Label(
                LidarSweep.Active
                    ? $"Sweeping {LidarSweep.Progress * 100f:0}% ({LidarSweep.EmittedRays} rays)  marks={LidarDots.Count} beams={LidarBeams.Count}"
                    : $"Idle   CD={LidarSweep.CooldownRemaining:0.0}s   marks={LidarDots.Count} beams={LidarBeams.Count}",
                _statusStyle);
        }

        private static void EnsureStyles()
        {
            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 15,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(0.95f, 0.97f, 1f, 1f) }
                };
            }

            if (_statusStyle == null)
            {
                _statusStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 11,
                    normal = { textColor = new Color(0.75f, 0.80f, 0.90f, 1f) }
                };
            }
        }

        private static float Row(string label, float value, float min, float max, string format)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, _statusStyle, GUILayout.Width(220f));
            float result = GUILayout.HorizontalSlider(value, min, max, GUILayout.Width(190f));
            GUILayout.Label(result.ToString(format), _statusStyle, GUILayout.Width(52f));
            GUILayout.EndHorizontal();
            return Mathf.Clamp(result, min, max);
        }
    }
}
