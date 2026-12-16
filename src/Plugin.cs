using BepInEx;
using HarmonyLib;
using CU_LiDAR_Blackout.Features.LidarScanner;

namespace CU_LiDAR_Blackout
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "com.potato2236.cu_lidar_blackout";
        public const string PLUGIN_NAME = "CU_LiDAR_Blackout";
        public const string PLUGIN_VERSION = "1.0.0";

        private Harmony _harmony;

        private void Awake()
        {
            LidarConfig.Bind(Config);
            LidarGameMode.EnsureRunSettingRegistered();
            LidarRuntime.Ensure();
            LidarAudio.Ensure();

            _harmony = new Harmony(PLUGIN_GUID);
            _harmony.PatchAll();

            Logger.LogInfo(
                $"[{PLUGIN_NAME}] LiDAR & Blackout Mode loaded (v{PLUGIN_VERSION}). " +
                $"LMB: fan scan, Wheel: fan angle (2..100 deg), {LidarSettings.PulseKey}: 360 pulse (with chip), " +
                $"{LidarSettings.OverlayKey}: config overlay, {LidarSettings.DebugBlackoutKey}: debug blackout/eyes.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
            LidarBlackout.SetMode(false, false);
        }
    }
}
