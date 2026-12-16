using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>Surface/mark category stored with every dot.</summary>
    public enum LidarMarkKind
    {
        Wall,
        Loot,
        Plant,
        Enemy,
        Water,
        Trap,
        Background,
        Dust,
        TerrainSafe,
        TerrainCaution,
        TerrainDanger,
        Tracker,
        OreCopper,
        OreTitanium,
        SpecialBlock
    }

    /// <summary>
    /// Runtime settings for the LiDAR scanner. Values are assigned from BepInEx config in
    /// <see cref="LidarConfig"/> and can be changed live from <see cref="LidarOverlay"/>.
    /// </summary>
    public static class LidarSettings
    {
        // Canonical item IDs for the progression tree and module chips.
        public const string ItemId = "lidar";
        public const string ItemName = "Basic LiDAR Scanner";
        public const string UpgradedItemId = "lidar_upgraded";
        public const string UpgradedItemName = "Upgraded LiDAR Scanner";
        public const string OdradekItemId = "lidar_odradek";
        public const string OdradekItemName = "Odradek LiDAR Rig";
        public const string ChipTag = "lidarchip";
        public const string ChipTerrainId = "lidar_chip_terrain";
        public const string ChipTerrainName = "Terrain Analysis Chip";
        public const string ChipPulseId = "lidar_chip_pulse";
        public const string ChipPulseName = "Pulse Scan Chip";
        public const string ChipTrackerId = "lidar_chip_tracker";
        public const string ChipTrackerName = "Threat Tracker Chip";

        // Live tuning limits shared by the overlay and the mouse wheel.
        public const float MinRayStep = 0.1f;
        public const float MaxRayStep = 12f;
        public const float MinPulseDuration = 0.5f;
        public const float MaxPulseDuration = 20f;
        public const float MinPulseCooldown = 0f;
        public const float MaxPulseCooldown = 20f;
        public const float MinLmbInterval = 0.02f;
        public const float MaxLmbInterval = 2f;
        public const float MinFanAngle = 2f;
        public const float MaxFanAngle = 100f;
        public const int MinFanRays = 3;
        public const int MaxFanRays = 120;
        public const float MinLmbRange = 1f;
        public const float MaxLmbRange = 100f;
        public const float MinRmbRange = 1f;
        public const float MaxRmbRange = 100f;
        public const float MinDotSize = 0.02f;
        public const float MaxDotSize = 1f;
        public const float MinBeamLifetime = 0.05f;
        public const float MaxBeamLifetime = 2f;
        public const float MinBeamWidth = 0.005f;
        public const float MaxBeamWidth = 0.3f;
        public const float MinBeamIntensity = 0.05f;
        public const float MaxBeamIntensity = 1f;
        public const float MinBeamMaxDistance = 1f;
        public const float MaxBeamMaxDistance = 50f;
        public const float MinWaveSpeed = 8f;
        public const float MaxWaveSpeed = 160f;
        public const float MinPulseRockBudget = 4f;
        public const float MaxPulseRockBudget = 40f;
        public const float MinPulseAirRange = 15f;
        public const float MaxPulseAirRange = 100f;
        public const float MinTrackerRadius = 6f;
        public const float MaxTrackerRadius = 40f;
        public const float MinOreScanDepth = 4f;
        public const float MaxOreScanDepth = 20f;

        // Memory and scan tuning (defaults; overwritten by config at startup).
        public static int MaxDots = 4000;
        public static float LmbFanAngle = 40f;
        public static int LmbFanRays = 10;
        public static float LmbRange = 100f;
        public static float LmbInterval = 0.07f;
        public static float RayStep = 10.4f;
        public static float PulseDuration = 2.5f;
        public static float PulseCooldown = 5f;
        public static float RmbRange = 100f;
        public static float DotSize = 0.35f;
        public static float DedupeCell = 0.11f;
        public static float BeamLifetime = 0.25f;
        public static float BeamWidth = 0.035f;
        public static float BeamIntensity = 0.20f;
        public static float BeamMaxDistance = 7.9f;
        public static KeyCode OverlayKey = KeyCode.F8;
        public static KeyCode DebugBlackoutKey = KeyCode.F7;
        public static KeyCode PulseKey = KeyCode.Mouse2;

        // Wave propagation, pseudo-volume, dust, background and ricochet tuning.
        public static float WaveSpeed = 42f;
        public static float DotPopDuration = 0.18f;
        public static int DepthLayerCount = 3;
        public static bool RicochetEnabled = true;
        public static float RicochetRange = 12f;
        public static float DustChance = 0.08f;
        public static float BackgroundPingChance = 0.14f;

        // Pulse rock-penetration budget, battery economy and threat tracker.
        public static float PulseRockBudget = 18f;
        public static float PulseAirRange = 60f;
        public static int PulseBehindWallStride = 3;
        public static float PulseBatteryCost = 18f;
        public static float FanDrainPerScan = 0.16f;
        public static float KineticChargePerUnit = 0.45f;
        public static float KineticIdleDrainPerSec = 0.65f;
        public static float TrackerRadius = 18f;
        public static float TrackerUpkeepPerSec = 0.25f;
        public static float OreScanDepth = 10f;

        // Mark colors by surface category.
        public static readonly Color MonoColor = new Color(0.84f, 0.94f, 1.00f, 1f);
        public static readonly Color WallColor = new Color(0.88f, 0.94f, 1.00f, 1f);
        public static readonly Color LootColor = new Color(1.00f, 0.60f, 0.10f, 1f);
        public static readonly Color PlantColor = new Color(0.25f, 1.00f, 0.38f, 1f);
        public static readonly Color EnemyColor = new Color(1.00f, 0.14f, 0.12f, 1f);
        public static readonly Color WaterColor = new Color(0.20f, 0.78f, 1.00f, 1f);
        public static readonly Color TrapColor = new Color(1.00f, 0.22f, 0.65f, 1f);
        public static readonly Color BackgroundColor = new Color(0.32f, 0.38f, 0.48f, 0.42f);
        public static readonly Color DustColor = new Color(0.55f, 0.68f, 0.80f, 0.35f);
        public static readonly Color TerrainSafeColor = new Color(0.18f, 0.74f, 1.00f, 1f);
        public static readonly Color TerrainCautionColor = new Color(1.00f, 0.76f, 0.12f, 1f);
        public static readonly Color TerrainDangerColor = new Color(1.00f, 0.18f, 0.12f, 1f);
        public static readonly Color TrackerColor = new Color(1.00f, 0.38f, 0.08f, 1f);
        public static readonly Color OreCopperWarmColor = new Color(1.00f, 0.54f, 0.12f, 0.95f);
        public static readonly Color OreCopperPatinaColor = new Color(0.24f, 0.96f, 0.52f, 0.95f);
        public static readonly Color OreTitaniumColor = new Color(0.16f, 0.38f, 1.00f, 0.96f);

        /// <summary>Fixed number of rays in the LMB fan; narrowing LmbFanAngle increases resolution.</summary>
        public static int FanRayCount => Mathf.Clamp(LmbFanRays, MinFanRays, MaxFanRays);

        /// <summary>Rays in a full 360-degree sweep at the current angular resolution.</summary>
        public static int PulseRayCount => Mathf.Clamp(Mathf.CeilToInt(360f / RayStep), 12, 3600);

        /// <summary>Restores every runtime value to the shipped default (overlay "Reset").</summary>
        public static void ResetToDefaults()
        {
            MaxDots = 4000;
            LmbFanAngle = 40f;
            LmbFanRays = 10;
            LmbRange = 100f;
            LmbInterval = 0.07f;
            RayStep = 10.4f;
            PulseDuration = 2.5f;
            PulseCooldown = 5f;
            RmbRange = 100f;
            DotSize = 0.35f;
            DedupeCell = 0.11f;
            BeamLifetime = 0.25f;
            BeamWidth = 0.035f;
            BeamIntensity = 0.20f;
            BeamMaxDistance = 7.9f;
            OverlayKey = KeyCode.F8;
            DebugBlackoutKey = KeyCode.F7;
            PulseKey = KeyCode.Mouse2;

            WaveSpeed = 42f;
            DotPopDuration = 0.18f;
            DepthLayerCount = 3;
            RicochetEnabled = true;
            RicochetRange = 12f;
            DustChance = 0.08f;
            BackgroundPingChance = 0.14f;

            PulseRockBudget = 18f;
            PulseAirRange = 60f;
            PulseBehindWallStride = 3;
            PulseBatteryCost = 18f;
            FanDrainPerScan = 0.16f;
            KineticChargePerUnit = 0.45f;
            KineticIdleDrainPerSec = 0.65f;
            TrackerRadius = 18f;
            TrackerUpkeepPerSec = 0.25f;
            OreScanDepth = 10f;
        }

        /// <summary>Clamp sanity limits after config or overlay values are assigned.</summary>
        public static void Clamp()
        {
            MaxDots = Mathf.Clamp(MaxDots, 64, 10000);
            LmbFanAngle = Mathf.Clamp(LmbFanAngle, MinFanAngle, MaxFanAngle);
            LmbFanRays = Mathf.Clamp(LmbFanRays, MinFanRays, MaxFanRays);
            LmbRange = Mathf.Clamp(LmbRange, MinLmbRange, MaxLmbRange);
            LmbInterval = Mathf.Clamp(LmbInterval, MinLmbInterval, MaxLmbInterval);
            RayStep = Mathf.Clamp(RayStep, MinRayStep, MaxRayStep);
            PulseDuration = Mathf.Clamp(PulseDuration, MinPulseDuration, MaxPulseDuration);
            PulseCooldown = Mathf.Clamp(PulseCooldown, MinPulseCooldown, MaxPulseCooldown);
            RmbRange = Mathf.Clamp(RmbRange, MinRmbRange, MaxRmbRange);
            DotSize = Mathf.Clamp(DotSize, MinDotSize, MaxDotSize);
            DedupeCell = Mathf.Clamp(DedupeCell, 0.02f, 1f);
            BeamLifetime = Mathf.Clamp(BeamLifetime, MinBeamLifetime, MaxBeamLifetime);
            BeamWidth = Mathf.Clamp(BeamWidth, MinBeamWidth, MaxBeamWidth);
            BeamIntensity = Mathf.Clamp(BeamIntensity, MinBeamIntensity, MaxBeamIntensity);
            BeamMaxDistance = Mathf.Clamp(BeamMaxDistance, MinBeamMaxDistance, MaxBeamMaxDistance);

            WaveSpeed = Mathf.Clamp(WaveSpeed, MinWaveSpeed, MaxWaveSpeed);
            DotPopDuration = Mathf.Clamp(DotPopDuration, 0.02f, 0.8f);
            DepthLayerCount = Mathf.Clamp(DepthLayerCount, 1, 4);
            RicochetRange = Mathf.Clamp(RicochetRange, 2f, 35f);
            DustChance = Mathf.Clamp(DustChance, 0f, 0.5f);
            BackgroundPingChance = Mathf.Clamp(BackgroundPingChance, 0f, 0.5f);

            PulseRockBudget = Mathf.Clamp(PulseRockBudget, MinPulseRockBudget, MaxPulseRockBudget);
            PulseAirRange = Mathf.Clamp(PulseAirRange, MinPulseAirRange, MaxPulseAirRange);
            PulseBehindWallStride = Mathf.Clamp(PulseBehindWallStride, 1, 8);
            PulseBatteryCost = Mathf.Clamp(PulseBatteryCost, 0f, 80f);
            FanDrainPerScan = Mathf.Clamp(FanDrainPerScan, 0f, 5f);
            KineticChargePerUnit = Mathf.Clamp(KineticChargePerUnit, 0.05f, 5f);
            KineticIdleDrainPerSec = Mathf.Clamp(KineticIdleDrainPerSec, 0f, 5f);
            TrackerRadius = Mathf.Clamp(TrackerRadius, MinTrackerRadius, MaxTrackerRadius);
            TrackerUpkeepPerSec = Mathf.Clamp(TrackerUpkeepPerSec, 0f, 3f);
            OreScanDepth = Mathf.Clamp(OreScanDepth, MinOreScanDepth, MaxOreScanDepth);
        }

        /// <summary>
        /// Mouse wheel input: adjusts the LMB fan angle (2..100 deg). Scrolling up narrows the cone
        /// (higher resolution at the target point); scrolling down widens it.
        /// </summary>
        public static void AdjustFanAngle(float wheelDelta)
        {
            if (Mathf.Abs(wheelDelta) < 0.0001f)
                return;

            LmbFanAngle *= Mathf.Pow(1.18f, -wheelDelta * 10f);
            LmbFanAngle = Mathf.Clamp(LmbFanAngle, MinFanAngle, MaxFanAngle);
        }
    }
}
