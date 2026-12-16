using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// URP 2D blackout mode: disables <see cref="Light2D"/> sources (including
    /// <see cref="WorldGeneration.ambientLight"/>, <see cref="WWMRLight"/>, lamps, flashlights,
    /// and player radiation glow). Preserves trap lights unless <see cref="SuppressTraps"/> is
    /// enabled (Blackout Mode), and suppresses the eye-loss vignette/blur shader pass.
    /// </summary>
    public static class LidarBlackout
    {
        private struct SavedLightState
        {
            public bool Enabled;
            public float Intensity;
        }

        private const float RescanInterval = 0.5f;

        private static readonly Dictionary<Light2D, SavedLightState> SavedLights =
            new Dictionary<Light2D, SavedLightState>();
        private static readonly List<Light2D> DeadKeys = new List<Light2D>();
        private static readonly Dictionary<SpriteRenderer, Material> SavedGlowRenderers =
            new Dictionary<SpriteRenderer, Material>();
        private static readonly List<SpriteRenderer> DeadGlowKeys = new List<SpriteRenderer>();

        private static bool _enabled;
        private static float _nextRescanTime;
        private static bool _hasSavedFogState;
        private static bool _savedFogEnabled;

        /// <summary>True when trap lights are also suppressed (Blackout Mode).</summary>
        public static bool SuppressTraps { get; private set; }

        /// <summary>True while blackout mode is active.</summary>
        public static bool Enabled
        {
            get => _enabled;
            set => SetMode(value, value && SuppressTraps);
        }

        /// <summary>Number of <see cref="Light2D"/> instances currently suppressed.</summary>
        public static int SuppressedLightCount => SavedLights.Count;

        public static void Toggle() => SetMode(!_enabled, false);

        /// <summary>
        /// Sets blackout state and whether trap lights are also suppressed.
        /// </summary>
        public static void SetMode(bool enabled, bool suppressTraps)
        {
            if (!enabled)
            {
                SuppressTraps = false;
                if (!_enabled)
                    return;

                _enabled = false;
                DisableBlackout();
                return;
            }

            if (!_enabled)
            {
                SuppressTraps = suppressTraps;
                _enabled = true;
                EnableBlackout();
                return;
            }

            if (SuppressTraps == suppressTraps)
                return;

            SuppressTraps = suppressTraps;
            if (SuppressTraps)
            {
                ScanAndSuppressLights();
            }
            else
            {
                _enabled = false;
                DisableBlackout();
                _enabled = true;
                EnableBlackout();
            }
        }

        /// <summary>
        /// Called from <see cref="LidarRuntimeBehaviour.LateUpdate"/> to keep newly spawned or
        /// script-driven lights dark while blackout is enabled.
        /// </summary>
        public static void Maintain()
        {
            if (!_enabled)
                return;

            if (Time.unscaledTime >= _nextRescanTime)
            {
                _nextRescanTime = Time.unscaledTime + RescanInterval;
                ScanAndSuppressLights();
            }

            EnforceSuppressedLights();
            SuppressAmbientAndWwmr();
            if (SuppressTraps)
                SuppressFog();
        }

        /// <summary>
        /// Called from the <see cref="WorldGeneration"/> ambient-light Harmony postfix.
        /// </summary>
        public static void OnAmbientLightUpdated(WorldGeneration world)
        {
            if (!_enabled || world == null || world.ambientLight == null)
                return;

            SuppressLight(world.ambientLight);
        }

        /// <summary>
        /// Immediately suppresses a newly enabled <see cref="Light2D"/> when blackout is active,
        /// preventing single-frame flashes from newly spawned light sources (e.g. glowplantfruit).
        /// </summary>
        public static void OnLightEnabled(Light2D light)
        {
            if (!_enabled || light == null)
                return;
            if (!SuppressTraps && IsTrapLight(light))
                return;

            SuppressLight(light);
        }

        /// <summary>
        /// Removes the <c>bothEyesGone</c> blur penalty and blinding eye-damage vignette during
        /// Blackout Mode so phosphene LiDAR dots render crisply while retaining consciousness,
        /// underwater, and stroke shader effects.
        /// </summary>
        public static void SuppressBlindVignette(PlayerCamera cam)
        {
            if (!LidarGameMode.IsBlackoutRunActive || LidarGameMode.DebugVisionOverride)
                return;
            if (cam == null || cam.body == null)
                return;

            if (cam.blurPass != null)
            {
                float blur = Mathf.Clamp01(1f - cam.body.consciousness * 0.01f) * 1.5f + cam.waterSmooth * 2f;
                cam.blurPass.SetFloat("_BlurIntensity", blur);
            }

            if (cam.damagePass != null)
            {
                float strokeEyeDamage = cam.body.strokeAmount * 0.7f / 100f;
                if (cam.body.hasCargo)
                    strokeEyeDamage *= 0.95f;
                cam.damagePass.SetFloat("_EyeDamage", strokeEyeDamage);
            }
        }

        /// <summary>
        /// Diagnostic helper: counts currently active <see cref="Light2D"/> components
        /// with positive intensity in the loaded scene (excluding traps unless
        /// <see cref="SuppressTraps"/> is true).
        /// </summary>
        public static int CountActiveNonTrapLights()
        {
            int count = 0;
            Light2D[] lights = Object.FindObjectsOfType<Light2D>(false);
            for (int i = 0; i < lights.Length; i++)
            {
                Light2D light = lights[i];
                if (light == null || !light.enabled || light.intensity <= 0.001f)
                    continue;
                if (!SuppressTraps && IsTrapLight(light))
                    continue;
                count++;
            }
            return count;
        }

        private static void EnableBlackout()
        {
            _nextRescanTime = Time.unscaledTime + RescanInterval;
            ScanAndSuppressLights();
            SuppressAmbientAndWwmr();
            if (SuppressTraps)
                SuppressFog();
            Debug.Log($"[CU_LiDAR_Blackout] Blackout enabled (suppressed {SavedLights.Count} Light2D sources).");
        }

        private static void DisableBlackout()
        {
            foreach (KeyValuePair<Light2D, SavedLightState> pair in SavedLights)
            {
                Light2D light = pair.Key;
                if (light == null)
                    continue;

                light.intensity = pair.Value.Intensity;
                light.enabled = pair.Value.Enabled;
            }

            SavedLights.Clear();
            DeadKeys.Clear();
            RestoreGlowRenderers();
            RestoreFog();
            Debug.Log("[CU_LiDAR_Blackout] Blackout disabled; restored original Light2D states.");
        }

        private static void SuppressFog()
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null || world.fogSprite == null)
                return;

            if (!_hasSavedFogState)
            {
                _savedFogEnabled = world.fogSprite.enabled;
                _hasSavedFogState = true;
            }
            if (world.fogSprite.enabled)
                world.fogSprite.enabled = false;
        }

        private static void RestoreFog()
        {
            WorldGeneration world = WorldGeneration.world;
            if (world != null && _hasSavedFogState && world.fogSprite != null)
                world.fogSprite.enabled = _savedFogEnabled;

            _hasSavedFogState = false;
        }

        private static void ScanAndSuppressLights()
        {
            Light2D[] lights = Object.FindObjectsOfType<Light2D>(false);
            for (int i = 0; i < lights.Length; i++)
            {
                Light2D light = lights[i];
                if (light == null || (!SuppressTraps && IsTrapLight(light)))
                    continue;

                SuppressLight(light);
            }

            if (SuppressTraps)
                SuppressGlowRenderers();
        }

        private static void SuppressGlowRenderers()
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null || world.defaultMat == null)
                return;

            Material glowMat = world.glowMat;
            Material defaultMat = world.defaultMat;

            DeadGlowKeys.Clear();
            foreach (SpriteRenderer sr in SavedGlowRenderers.Keys)
            {
                if (sr == null)
                    DeadGlowKeys.Add(sr);
                else if (sr.sharedMaterial != defaultMat)
                    sr.sharedMaterial = defaultMat;
            }
            for (int i = 0; i < DeadGlowKeys.Count; i++)
                SavedGlowRenderers.Remove(DeadGlowKeys[i]);

            SpriteRenderer[] renderers = Object.FindObjectsOfType<SpriteRenderer>(false);
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null || SavedGlowRenderers.ContainsKey(sr))
                    continue;
                if (sr.gameObject.layer == 5) // UI layer
                    continue;
                if (sr.gameObject.name.StartsWith("CU_LiDAR_Blackout_", System.StringComparison.Ordinal))
                    continue;

                Material mat = sr.sharedMaterial;
                if (mat == null || mat == defaultMat)
                    continue;
                if (mat == world.skyMaterial || IsSkyHoleRenderer(sr, mat))
                    continue;

                bool isEmissive = mat == glowMat ||
                                  (mat.name != null && mat.name.IndexOf("glow", System.StringComparison.OrdinalIgnoreCase) >= 0) ||
                                  (mat.shader != null && mat.shader.name != null &&
                                   (mat.shader.name.IndexOf("Unlit", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    mat.shader.name.IndexOf("Sprites/Default", System.StringComparison.OrdinalIgnoreCase) >= 0));
                if (!isEmissive)
                    continue;

                SavedGlowRenderers[sr] = mat;
                sr.sharedMaterial = defaultMat;
            }
        }

        private static void RestoreGlowRenderers()
        {
            foreach (KeyValuePair<SpriteRenderer, Material> pair in SavedGlowRenderers)
            {
                if (pair.Key != null && pair.Value != null)
                    pair.Key.sharedMaterial = pair.Value;
            }

            SavedGlowRenderers.Clear();
            DeadGlowKeys.Clear();
        }

        private static bool IsSkyHoleRenderer(SpriteRenderer sr, Material mat)
        {
            if (mat.name != null && mat.name.IndexOf("sky", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            if (sr.gameObject.name.IndexOf("wallhole", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            Transform parent = sr.transform.parent;
            return parent != null &&
                   parent.name.IndexOf("wallhole", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void SuppressAmbientAndWwmr()
        {
            WorldGeneration world = WorldGeneration.world;
            if (world != null && world.ambientLight != null)
                SuppressLight(world.ambientLight);

            WWMRLight wwmr = WWMRLight.inst;
            if (wwmr != null && wwmr.light != null)
                SuppressLight(wwmr.light);
        }

        private static void SuppressLight(Light2D light)
        {
            if (light == null)
                return;

            if (!SavedLights.ContainsKey(light))
            {
                SavedLights[light] = new SavedLightState
                {
                    Enabled = light.enabled,
                    Intensity = light.intensity
                };
            }

            if (light.intensity != 0f)
                light.intensity = 0f;

            // Keep Global Light2D enabled at intensity 0 so URP 2D still runs the 2D lighting
            // pass (disabling every Light2D in the scene causes URP 2D to fall back to unlit).
            if (light.lightType == Light2D.LightType.Global)
            {
                if (!light.enabled)
                    light.enabled = true;
            }
            else if (light.enabled)
            {
                light.enabled = false;
            }
        }

        private static void EnforceSuppressedLights()
        {
            DeadKeys.Clear();
            foreach (Light2D light in SavedLights.Keys)
            {
                if (light == null)
                {
                    DeadKeys.Add(light);
                    continue;
                }

                if (light.intensity != 0f)
                    light.intensity = 0f;

                if (light.lightType == Light2D.LightType.Global)
                {
                    if (!light.enabled)
                        light.enabled = true;
                }
                else if (light.enabled)
                {
                    light.enabled = false;
                }
            }

            for (int i = 0; i < DeadKeys.Count; i++)
                SavedLights.Remove(DeadKeys[i]);
        }

        /// <summary>
        /// Returns true if the light belongs to a trap/hazard that should remain visible in blackout.
        /// </summary>
        public static bool IsTrapLight(Light2D light)
        {
            if (light == null)
                return false;

            Transform t = light.transform;
            if (t.GetComponentInParent<BearTrap>() != null ||
                t.GetComponentInParent<CeilingTurret>() != null ||
                t.GetComponentInParent<CoilScript>() != null ||
                t.GetComponentInParent<FanTrap>() != null ||
                t.GetComponentInParent<GunmineScript>() != null ||
                t.GetComponentInParent<LaserDroneScript>() != null ||
                t.GetComponentInParent<LaserDroneCryoLine>() != null ||
                t.GetComponentInParent<MineScript>() != null ||
                t.GetComponentInParent<SawbladeScript>() != null ||
                t.GetComponentInParent<SpikeStabberScript>() != null ||
                t.GetComponentInParent<TurretScript>() != null)
            {
                return true;
            }

            return false;
        }
    }
}
