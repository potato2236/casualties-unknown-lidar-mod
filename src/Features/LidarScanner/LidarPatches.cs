using System;
using HarmonyLib;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>Adds all custom LiDAR items and chips after the vanilla item dictionary is rebuilt.</summary>
    [HarmonyPatch(typeof(Item), nameof(Item.SetupItems))]
    internal static class LidarSetupItemsPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            LidarItemRegistry.RegisterItemInfo();
        }
    }

    /// <summary>Registers all 5 LiDAR progression and module chip recipes after vanilla recipes build.</summary>
    [HarmonyPatch(typeof(Recipes), nameof(Recipes.SetUpRecipes))]
    internal static class LidarSetupRecipesPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            LidarRecipes.RegisterRecipes();
        }
    }

    /// <summary>Resolves custom LiDAR item names and descriptions in the vanilla localization table.</summary>
    [HarmonyPatch(typeof(Locale), nameof(Locale.GetItem))]
    internal static class LidarLocaleGetItemPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(string str, ref string __result)
        {
            if (!LidarItemRegistry.TryGetLocale(str, out string text))
                return true;

            __result = text;
            return false;
        }
    }

    /// <summary>Supplies custom LiDAR prefabs to <see cref="Resources.Load(string, Type)"/> (SaveSystem & UI).</summary>
    [HarmonyPatch(typeof(Resources), nameof(Resources.Load), new Type[] { typeof(string), typeof(Type) })]
    internal static class LidarResourcesLoadPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(string path, Type systemTypeInstance, ref UnityEngine.Object __result)
        {
            if (string.IsNullOrEmpty(path) || !LidarItemRegistry.IsCustomItemId(path))
                return true;
            if (systemTypeInstance != null && !systemTypeInstance.IsAssignableFrom(typeof(GameObject)))
                return true;

            LidarItemRegistry.RegisterItemInfo();
            __result = LidarItemRegistry.GetPrefab(path);
            return false;
        }
    }

    /// <summary>Supplies procedural icon sprites directly to <see cref="Recipe.resultSprite"/> for custom items.</summary>
    [HarmonyPatch(typeof(Recipe), nameof(Recipe.resultSprite), MethodType.Getter)]
    internal static class LidarRecipeResultSpritePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Recipe __instance, ref (Sprite, Color) __result)
        {
            if (__instance?.result == null || __instance.result.isLiquid)
                return true;
            if (!LidarItemRegistry.IsCustomItemId(__instance.result.id))
                return true;

            Sprite icon = LidarItemRegistry.GetIcon(__instance.result.id);
            if (icon == null)
                return true;

            __result = (icon, Color.white);
            return false;
        }
    }

    /// <summary>Instantiates any of the 6 custom LiDAR items via <see cref="Utils.Create(string, Vector2, float)"/>.</summary>
    [HarmonyPatch(typeof(Utils), nameof(Utils.Create), new Type[] { typeof(string), typeof(Vector2), typeof(float) })]
    internal static class LidarCreatePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(string id, Vector2 pos, float rot, ref GameObject __result)
        {
            if (!LidarItemRegistry.IsCustomItemId(id))
                return true;

            __result = LidarItemRegistry.Spawn(id, pos, rot);
            return false;
        }
    }

    /// <summary>Same interception for the parent-transform overload of <see cref="Utils.Create"/>.</summary>
    [HarmonyPatch(typeof(Utils), nameof(Utils.Create), new Type[] { typeof(string), typeof(Transform) })]
    internal static class LidarCreateAtTransformPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(string id, Transform trans, ref GameObject __result)
        {
            if (!LidarItemRegistry.IsCustomItemId(id))
                return true;

            GameObject go = LidarItemRegistry.Spawn(id, trans.position, 0f);
            if (go != null)
            {
                go.transform.SetParent(trans, false);
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
            }

            __result = go;
            return false;
        }
    }

    /// <summary>Locks the sealed built-in battery on all LiDAR scanners (blocks UI unload and crafting strip).</summary>
    [HarmonyPatch(typeof(BatteryItem), nameof(BatteryItem.UnloadBattery))]
    internal static class LidarBlockBatteryUnloadPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(BatteryItem __instance)
        {
            return !LidarPower.ShouldBlockBatteryUnload(__instance);
        }
    }

    /// <summary>Routes inventory self-use of Basic/Upgraded LiDAR scanners into the HandCrankMinigame.</summary>
    [HarmonyPatch(typeof(Body), nameof(Body.UseItem))]
    internal static class LidarInventoryHandCrankPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Body __instance, Item item)
        {
            return !LidarPower.TryStartHandCrank(__instance, item);
        }
    }

    /// <summary>Keeps world ambient light off when blackout mode is active.</summary>
    [HarmonyPatch(typeof(WorldGeneration), "UpdateAmbientLight")]
    internal static class LidarUpdateAmbientLightPatch
    {
        [HarmonyPostfix]
        private static void Postfix(WorldGeneration __instance)
        {
            LidarBlackout.OnAmbientLightUpdated(__instance);
        }
    }

    /// <summary>Raises the player's arm toward the cursor while holding a handheld LiDAR scanner.</summary>
    [HarmonyPatch(typeof(Body), "HandleVisuals")]
    internal static class LidarRaisedHoldPosePatch
    {
        [HarmonyPostfix]
        private static void Postfix(Body __instance)
        {
            LidarScannerService.ApplyRaisedHoldPose(__instance);
        }
    }

    /// <summary>Prevents selling or giving away any LiDAR scanner tier to traders.</summary>
    [HarmonyPatch(typeof(TraderScript), nameof(TraderScript.GiveItem))]
    internal static class LidarPreventSellPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Item item)
        {
            if (item == null || !LidarCapabilities.IsScannerId(item.id))
                return true;

            if (PlayerCamera.main != null)
                PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.Deny);
            return false;
        }
    }

    /// <summary>Prevents INT crafting failure from deleting a LiDAR scanner upgrade and softlocking the run.</summary>
    [HarmonyPatch(typeof(RecipeResult), nameof(RecipeResult.SpawnResult))]
    internal static class LidarPreventCraftSoftlockPatch
    {
        [HarmonyPrefix]
        private static void Prefix(RecipeResult __instance, ref int recipeInt)
        {
            if (__instance == null || __instance.isLiquid || !LidarCapabilities.IsScannerId(__instance.id))
                return;
            if (PlayerCamera.main == null || PlayerCamera.main.body == null || PlayerCamera.main.body.skills == null)
                return;

            int playerInt = PlayerCamera.main.body.skills.INT;
            if (recipeInt > playerInt + 1)
                recipeInt = playerInt + 1;
        }
    }
}
