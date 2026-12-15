using BepInEx;
using HarmonyLib;
using MyCoolMod69.Features.LidarScanner;

namespace MyCoolMod69
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "com.palim.mycoolmod69";
        public const string PLUGIN_NAME = "MyCoolMod69";
        public const string PLUGIN_VERSION = "0.5.0";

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
