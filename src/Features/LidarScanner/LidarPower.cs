using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Power, built-in battery lock, hand-crank winding, kinetic Odradek auto-charging, and
    /// dropped-scanner emergency beacon logic for all LiDAR tiers.
    /// </summary>
    public static class LidarPower
    {
        private const float BasicMaxCharge = 100f;
        private const float AdvancedMaxCharge = 150f;
        private const float KineticMoveSpeedThreshold = 0.6f;
        private const float KineticTeleportGuardDistance = 12f;
        private const float DroppedBeaconInterval = 2.4f;

        private static int _lastBodyInstanceId;
        private static Vector2 _lastBodyPosition;
        private static bool _hasLastBodyPosition;

        /// <summary>
        /// Returns true when <see cref="BatteryItem.UnloadBattery"/> should be blocked so
        /// LiDAR scanners keep their sealed built-in power cell.
        /// </summary>
        public static bool ShouldBlockBatteryUnload(BatteryItem battery)
        {
            return battery != null &&
                   battery.TryGetComponent<Item>(out var item) &&
                   LidarCapabilities.IsScannerId(item.id);
        }

        /// <summary>
        /// Ensures a scanner item has its built-in <see cref="BatteryItem"/> configured with
        /// the correct tier capacity (100 for Basic, 150 for Upgraded/Odradek).
        /// </summary>
        public static void EnsureBuiltInBattery(Item scanner)
        {
            if (scanner == null)
                return;

            LidarTier tier = LidarCapabilities.GetTier(scanner.id);
            if (tier == LidarTier.None)
                return;

            BatteryItem battery = scanner.battery;
            if (battery == null)
                battery = scanner.GetComponent<BatteryItem>() ?? scanner.gameObject.AddComponent<BatteryItem>();

            scanner.battery = battery;

            float targetMax = tier == LidarTier.Basic ? BasicMaxCharge : AdvancedMaxCharge;
            battery.preset = BatteryItem.BatteryPreset.Medium;
            battery.notSpawnWithBattery = true;
            battery.batteryType = "mediumbattery";

            if (battery.maxCharge <= 0f || Mathf.Abs(battery.maxCharge - targetMax) > 0.01f)
                battery.maxCharge = targetMax;

            battery.maxAllowedCharge = targetMax;
        }

        /// <summary>
        /// Intercepts self-use of a LiDAR scanner in inventory: starts the hand-crank minigame
        /// for Basic/Upgraded scanners, or displays a kinetic-charge hint for the Odradek.
        /// </summary>
        public static bool TryStartHandCrank(Body body, Item item)
        {
            if (item == null || !LidarCapabilities.IsScannerId(item.id))
                return false;

            LidarTier tier = LidarCapabilities.GetTier(item.id);
            if (tier == LidarTier.Odradek)
            {
                LidarOverlay.ShowHint("Odradek charges automatically from movement.");
                return true;
            }

            EnsureBuiltInBattery(item);

            if (MinigameBase.main != null)
                MinigameBase.main.StartMinigame(new HandCrankMinigame(), item);

            return true;
        }

        /// <summary>Consumes battery charge for one LMB fan scan burst. Returns false if empty.</summary>
        public static bool TryConsumeFanCharge(Item scanner)
        {
            if (scanner == null || !LidarCapabilities.IsScannerId(scanner.id))
                return false;

            EnsureBuiltInBattery(scanner);
            if (scanner.battery == null || !scanner.battery.hasCharge)
                return false;

            DrainChargeUnits(scanner, LidarSettings.FanDrainPerScan);
            return true;
        }

        /// <summary>Consumes battery charge for a 360-degree wave pulse. Returns false if insufficient.</summary>
        public static bool TryConsumePulseCharge(Item scanner)
        {
            if (scanner == null || !LidarCapabilities.IsScannerId(scanner.id))
                return false;

            EnsureBuiltInBattery(scanner);
            if (scanner.battery == null || !scanner.battery.hasCharge)
                return false;

            float cost = LidarSettings.PulseBatteryCost;
            if (cost > 0f && scanner.battery.GetCharge() + 0.001f < cost)
                return false;

            DrainChargeUnits(scanner, cost);
            return true;
        }

        /// <summary>Consumes continuous battery upkeep for the Threat Tracker chip.</summary>
        public static bool TryConsumeTrackerUpkeep(Item scanner, float dt)
        {
            if (scanner == null || !LidarCapabilities.IsScannerId(scanner.id))
                return false;

            EnsureBuiltInBattery(scanner);
            if (scanner.battery == null || !scanner.battery.hasCharge)
                return false;

            if (dt > 0f)
                DrainChargeUnits(scanner, LidarSettings.TrackerUpkeepPerSec * dt);

            return true;
        }

        /// <summary>
        /// Updates the worn Odradek's kinetic dynamo: movement adds charge, standing still
        /// slowly drains idle power.
        /// </summary>
        public static void TickKineticCharge(Body body, Item odradek, float dt)
        {
            if (body == null || odradek == null || dt <= 0f)
                return;

            EnsureBuiltInBattery(odradek);

            int bodyId = body.GetInstanceID();
            Vector2 currentPos = body.transform.position;

            if (!_hasLastBodyPosition || _lastBodyInstanceId != bodyId)
            {
                _lastBodyInstanceId = bodyId;
                _lastBodyPosition = currentPos;
                _hasLastBodyPosition = true;
                return;
            }

            float distance = Vector2.Distance(currentPos, _lastBodyPosition);
            _lastBodyPosition = currentPos;

            if (distance > KineticTeleportGuardDistance)
                return;

            float speed = distance / dt;
            if (speed > KineticMoveSpeedThreshold)
                DrainChargeUnits(odradek, -distance * LidarSettings.KineticChargePerUnit);
            else
                DrainChargeUnits(odradek, LidarSettings.KineticIdleDrainPerSec * dt);
        }

        /// <summary>
        /// Emits a periodic emergency locator beacon when a scanner is dropped loose in the
        /// world. Works even at 0% battery so the player can always recover their scanner.
        /// </summary>
        public static void TickDroppedBeacon(Item scanner, ref float nextBeaconTime)
        {
            if (scanner == null)
                return;

            bool isLooseInWorld = scanner.transform.parent == null &&
                                  scanner.rb != null &&
                                  scanner.rb.simulated;
            if (!isLooseInWorld)
                return;

            if (Time.unscaledTime < nextBeaconTime)
                return;

            nextBeaconTime = Time.unscaledTime + DroppedBeaconInterval;
            LidarScannerService.EmitEmergencyBeacon(scanner.transform.position);
        }

        /// <summary>
        /// Drains (or adds, when negative) charge expressed in the same units as
        /// <see cref="BatteryItem.GetCharge"/> / <see cref="BatteryItem.maxCharge"/>.
        /// </summary>
        private static void DrainChargeUnits(Item scanner, float chargeUnits)
        {
            BatteryItem battery = scanner.battery;
            if (battery == null || !battery.hasBattery)
                return;

            // BatteryItem.DrainCharge computes: myItem.condition -= change / (maxCharge * 0.01f).
            // Multiplying by 0.01f aligns the delta with GetCharge() = condition * maxCharge.
            battery.DrainCharge(chargeUnits * 0.01f);
            scanner.condition = Mathf.Clamp01(scanner.condition);
        }
    }
}
