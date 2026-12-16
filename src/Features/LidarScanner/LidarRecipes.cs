using System;
using System.Collections.Generic;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Registers the 5 crafting recipes for the LiDAR progression tree (Upgraded Scanner,
    /// Odradek LiDAR Rig, and the 3 module chips) after <see cref="Recipes.SetUpRecipes"/> runs.
    /// </summary>
    public static class LidarRecipes
    {
        /// <summary>Appends all custom LiDAR recipes to <see cref="Recipes.recipes"/> if not already present.</summary>
        public static void RegisterRecipes()
        {
            if (Recipes.recipes == null)
                return;

            AddRecipeIfMissing(
                resultId: LidarSettings.UpgradedItemId,
                reqInt: 10,
                category: Recipes.RecipeCategory.Tools,
                ingredients: new List<RecipeItem>
                {
                    Specific(LidarSettings.ItemId, 0f),
                    Specific("flexiglass", 0f),
                    Specific("lightbulb", 0f),
                    Specific("plasticchunk", 0f),
                    Specific("scrappanel", 0f),
                    Specific("scrappanel", 0f)
                });

            AddRecipeIfMissing(
                resultId: LidarSettings.ChipTerrainId,
                reqInt: 10,
                category: Recipes.RecipeCategory.Utilities,
                ingredients: new List<RecipeItem>
                {
                    Specific("circuitboard", 0.9f),
                    Specific("bundleofwires", 0f),
                    Specific("flexiglass", 0f)
                });

            AddRecipeIfMissing(
                resultId: LidarSettings.ChipPulseId,
                reqInt: 10,
                category: Recipes.RecipeCategory.Utilities,
                ingredients: new List<RecipeItem>
                {
                    Specific("circuitboard", 0.9f),
                    Specific("bundleofwires", 0f),
                    Specific("bundleofwires", 0f),
                    Specific("smallbattery", 0f),
                    Specific("smallbattery", 0f)
                });

            AddRecipeIfMissing(
                resultId: LidarSettings.OdradekItemId,
                reqInt: 12,
                category: Recipes.RecipeCategory.Tools,
                ingredients: new List<RecipeItem>
                {
                    Specific(LidarSettings.UpgradedItemId, 0f),
                    Specific("bigpack", 0f),
                    Specific("scraptube", 0f),
                    Specific("scrapcube", 0f),
                    Specific("bundleofwires", 0f),
                    Specific("bundleofwires", 0f),
                    Quality("nails", 2f)
                });

            AddRecipeIfMissing(
                resultId: LidarSettings.ChipTrackerId,
                reqInt: 11,
                category: Recipes.RecipeCategory.Utilities,
                ingredients: new List<RecipeItem>
                {
                    Specific("circuitboard", 0.9f),
                    Specific("bundleofwires", 0f),
                    Specific("lightbulb", 0f)
                });
        }

        private static void AddRecipeIfMissing(
            string resultId,
            int reqInt,
            Recipes.RecipeCategory category,
            List<RecipeItem> ingredients)
        {
            for (int i = 0; i < Recipes.recipes.Count; i++)
            {
                Recipe existing = Recipes.recipes[i];
                if (existing != null &&
                    existing.result != null &&
                    !existing.result.isLiquid &&
                    string.Equals(existing.result.id, resultId, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            for (int i = 0; i < ingredients.Count; i++)
                ingredients[i].ignoredId = resultId;

            var recipe = new Recipe
            {
                specialKnown = false,
                INT = reqInt,
                category = category,
                index = Recipes.recipes.Count,
                result = new RecipeResult
                {
                    id = resultId,
                    amount = 1,
                    resultCondition = 1f
                },
                items = ingredients
            };

            Recipes.recipes.Add(recipe);
        }

        private static RecipeItem Specific(string itemId, float minCondition)
        {
            return new RecipeItem(minCondition)
            {
                specific = true,
                specificId = itemId,
                destroyItem = true
            };
        }

        private static RecipeItem Quality(string qualityName, float amount)
        {
            return new RecipeItem(0f)
            {
                quality = new CraftingQuality(qualityName, amount),
                destroyItem = false
            };
        }
    }
}
