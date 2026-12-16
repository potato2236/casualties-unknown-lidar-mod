using System;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>Hardware tier of a LiDAR scanner item.</summary>
    public enum LidarTier
    {
        None = 0,
        Basic = 1,
        Upgraded = 2,
        Odradek = 3
    }

    /// <summary>
    /// Resolved capabilities of the player's currently active LiDAR scanner (worn Odradek or
    /// handheld scanner) including installed module chips and battery state.
    /// </summary>
    public struct LidarCapabilities
    {
        public Item ScannerItem;
        public LidarTier Tier;
        public bool IsWornOdradek;
        public bool HasColorClassification;
        public bool HasTerrainModule;
        public bool HasPulseModule;
        public bool HasTrackerModule;
        public bool HasCharge;
        public float ChargeFraction;

        public bool IsValid => ScannerItem != null && Tier != LidarTier.None;

        /// <summary>Returns the hardware tier for an item ID, or <see cref="LidarTier.None"/>.</summary>
        public static LidarTier GetTier(string id)
        {
            if (string.IsNullOrEmpty(id))
                return LidarTier.None;
            if (string.Equals(id, LidarSettings.ItemId, StringComparison.OrdinalIgnoreCase))
                return LidarTier.Basic;
            if (string.Equals(id, LidarSettings.UpgradedItemId, StringComparison.OrdinalIgnoreCase))
                return LidarTier.Upgraded;
            if (string.Equals(id, LidarSettings.OdradekItemId, StringComparison.OrdinalIgnoreCase))
                return LidarTier.Odradek;
            return LidarTier.None;
        }

        public static bool IsScannerId(string id) => GetTier(id) != LidarTier.None;

        public static bool IsChipId(string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;
            return string.Equals(id, LidarSettings.ChipTerrainId, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(id, LidarSettings.ChipPulseId, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(id, LidarSettings.ChipTrackerId, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsCustomItemId(string id) => IsScannerId(id) || IsChipId(id);

        /// <summary>Resolves capabilities for a specific scanner item.</summary>
        public static LidarCapabilities FromItem(Item item, bool isWornOdradek = false)
        {
            if (item == null)
                return default;

            LidarTier tier = GetTier(item.id);
            if (tier == LidarTier.None)
                return default;

            var caps = new LidarCapabilities
            {
                ScannerItem = item,
                Tier = tier,
                IsWornOdradek = isWornOdradek && tier == LidarTier.Odradek,
                HasColorClassification = tier >= LidarTier.Upgraded,
                ChargeFraction = Mathf.Clamp01(item.condition),
                HasCharge = item.battery != null ? item.battery.hasCharge : item.condition > 0f
            };

            if (tier >= LidarTier.Upgraded)
                InspectInstalledChips(item, ref caps);

            return caps;
        }

        /// <summary>
        /// Resolves the player's currently active scanner: prefers a worn Odradek on the back,
        /// falling back to a handheld scanner in the active hand slot.
        /// </summary>
        public static LidarCapabilities Resolve(Body body)
        {
            if (body == null)
                return default;

            Item backWearable = body.GetWearableBySlotID("back");
            if (backWearable != null && GetTier(backWearable.id) == LidarTier.Odradek)
                return FromItem(backWearable, isWornOdradek: true);

            if (body.HoldingItem(body.handSlot))
            {
                Item handItem = body.GetItem(body.handSlot);
                if (handItem != null && IsScannerId(handItem.id))
                    return FromItem(handItem, isWornOdradek: false);
            }

            return default;
        }

        private static void InspectInstalledChips(Item scanner, ref LidarCapabilities caps)
        {
            Transform root = scanner.transform;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.TryGetComponent<Item>(out var chip))
                    continue;

                if (string.Equals(chip.id, LidarSettings.ChipTerrainId, StringComparison.OrdinalIgnoreCase))
                    caps.HasTerrainModule = true;
                else if (string.Equals(chip.id, LidarSettings.ChipPulseId, StringComparison.OrdinalIgnoreCase))
                    caps.HasPulseModule = true;
                else if (caps.Tier == LidarTier.Odradek &&
                         string.Equals(chip.id, LidarSettings.ChipTrackerId, StringComparison.OrdinalIgnoreCase))
                    caps.HasTrackerModule = true;
            }
        }
    }
}
