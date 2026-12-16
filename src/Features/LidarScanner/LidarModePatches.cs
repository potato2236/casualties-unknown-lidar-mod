using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>Registers the Blackout Mode run setting before <see cref="PreRunScript"/> copies preset values.</summary>
    [HarmonyPatch(typeof(PreRunScript), "Awake")]
    internal static class LidarPreRunAwakePatch
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            LidarGameMode.EnsureRunSettingRegistered();
        }
    }

    /// <summary>Attaches the top-right Blackout Mode toggle to the Run Settings menu.</summary>
    [HarmonyPatch(typeof(PreRunScript), "Start")]
    internal static class LidarPreRunStartPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PreRunScript __instance)
        {
            LidarMenuUI.Attach(__instance);
        }
    }

    /// <summary>Preserves the player's Blackout Mode toggle when switching difficulty presets.</summary>
    [HarmonyPatch(typeof(PreRunScript), nameof(PreRunScript.ApplyPreset))]
    internal static class LidarPreRunApplyPresetPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PreRunScript __instance)
        {
            LidarMenuUI.SyncAfterPreset(__instance);
        }
    }

    /// <summary>Syncs the Blackout Mode checkbox when run settings are pasted from the clipboard.</summary>
    [HarmonyPatch(typeof(PreRunScript), nameof(PreRunScript.PasteFromClipboard))]
    internal static class LidarPreRunPastePatch
    {
        [HarmonyPostfix]
        private static void Postfix(PreRunScript __instance)
        {
            LidarMenuUI.SyncFromRunSettings(__instance);
        }
    }

    /// <summary>Ensures the Blackout Mode checkbox state is written into run settings before launch.</summary>
    [HarmonyPatch(typeof(PreRunScript), nameof(PreRunScript.StartRun))]
    internal static class LidarPreRunStartRunPatch
    {
        [HarmonyPrefix]
        private static void Prefix(PreRunScript __instance)
        {
            LidarMenuUI.ApplyToRunSettings(__instance);
        }
    }

    /// <summary>Ensures the Blackout Mode run setting is registered even when entering the game scene directly.</summary>
    [HarmonyPatch(typeof(WorldGeneration), "Awake")]
    internal static class LidarWorldAwakePatch
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            LidarGameMode.EnsureRunSettingRegistered();
        }
    }

    /// <summary>Applies blindness, total blackout, and starting scanner enforcement on new or loaded runs.</summary>
    [HarmonyPatch(typeof(WorldGeneration), "Start")]
    internal static class LidarWorldStartPatch
    {
        [HarmonyPostfix]
        private static void Postfix(WorldGeneration __instance)
        {
            LidarGameMode.OnRunStarted(__instance);
        }
    }

    /// <summary>Scopes starting-light replacement strictly to <see cref="WorldGeneration"/> player placement.</summary>
    [HarmonyPatch(typeof(WorldGeneration), "WorldPlacePlayer", MethodType.Enumerator)]
    internal static class LidarWorldPlacePlayerPatch
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            LidarGameMode.SetInWorldPlacePlayer(true);
        }

        [HarmonyFinalizer]
        private static Exception Finalizer(Exception __exception)
        {
            LidarGameMode.SetInWorldPlacePlayer(false);
            return __exception;
        }
    }

    /// <summary>Replaces starting <c>emergencylight</c> or <c>lantern</c> with the Basic LiDAR Scanner in Blackout Mode.</summary>
    [HarmonyPatch(typeof(Utils), nameof(Utils.Create), new Type[] { typeof(string), typeof(Vector2), typeof(float) })]
    internal static class LidarReplaceStartingLightPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.High)]
        private static void Prefix(ref string id)
        {
            if (LidarGameMode.ShouldReplaceStartingLight(id))
                id = LidarSettings.ItemId;
        }
    }

    /// <summary>Removes the blinding eye-loss blur and vignette shader pass while Blackout Mode is active.</summary>
    [HarmonyPatch(typeof(PlayerCamera), "HandleScreenShaders")]
    internal static class LidarHandleScreenShadersPatch
    {
        [HarmonyPostfix]
        private static void Postfix(PlayerCamera __instance)
        {
            LidarBlackout.SuppressBlindVignette(__instance);
        }
    }

    /// <summary>Immediately suppresses newly enabled <see cref="Light2D"/> components to prevent single-frame flashes.</summary>
    [HarmonyPatch(typeof(Light2D), "OnEnable")]
    internal static class LidarLight2DOnEnablePatch
    {
        [HarmonyPostfix]
        private static void Postfix(Light2D __instance)
        {
            LidarBlackout.OnLightEnabled(__instance);
        }
    }
}
