using System;
using BepInEx.Configuration;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Binds the scanner settings from BepInEx config and lets the in-game overlay write the current
    /// values back to disk.
    /// </summary>
    internal static class LidarConfig
    {
        private const string Section = "LiDAR Scanner";
        private const string PhysicsSection = "LiDAR Visual Physics";
        private const string ProgressionSection = "LiDAR Progression & Power";

        private static ConfigFile _file;
        private static ConfigEntry<int> _maxDots;
        private static ConfigEntry<float> _fanAngle;
        private static ConfigEntry<int> _fanRays;
        private static ConfigEntry<float> _lmbRange;
        private static ConfigEntry<float> _lmbInterval;
        private static ConfigEntry<float> _rayStep;
        private static ConfigEntry<float> _pulseDuration;
        private static ConfigEntry<float> _pulseCooldown;
        private static ConfigEntry<float> _dotSize;
        private static ConfigEntry<float> _dedupeCell;
        private static ConfigEntry<float> _beamLifetime;
        private static ConfigEntry<float> _beamWidth;
        private static ConfigEntry<float> _beamIntensity;
        private static ConfigEntry<float> _beamMaxDistance;
        private static ConfigEntry<string> _overlayKey;
        private static ConfigEntry<string> _debugBlackoutKey;
        private static ConfigEntry<string> _pulseKey;

        private static ConfigEntry<float> _waveSpeed;
        private static ConfigEntry<float> _dotPopDuration;
        private static ConfigEntry<int> _depthLayerCount;
        private static ConfigEntry<bool> _ricochetEnabled;
        private static ConfigEntry<float> _ricochetRange;
        private static ConfigEntry<float> _dustChance;
        private static ConfigEntry<float> _backgroundPingChance;

        private static ConfigEntry<float> _pulseRockBudget;
        private static ConfigEntry<float> _pulseAirRange;
        private static ConfigEntry<int> _pulseBehindWallStride;
        private static ConfigEntry<float> _pulseBatteryCost;
        private static ConfigEntry<float> _fanDrainPerScan;
        private static ConfigEntry<float> _kineticChargePerUnit;
        private static ConfigEntry<float> _kineticIdleDrainPerSec;
        private static ConfigEntry<float> _trackerRadius;
        private static ConfigEntry<float> _trackerUpkeepPerSec;

        public static void Bind(ConfigFile config)
        {
            _file = config;

            _maxDots = config.Bind(Section, "MaxDots", 4000,
                "Maximum number of marks kept in memory. New marks overwrite the oldest ones. Requires a mod reload.");
            _rayStep = config.Bind(Section, "RayStep", 10.4f,
                "Angular resolution in degrees between two rays in a 360 sweep (0.1..12).");
            _pulseDuration = config.Bind(Section, "PulseDuration", 2.5f,
                "Seconds the 360-degree pulse takes to sweep.");
            _pulseCooldown = config.Bind(Section, "PulseCooldown", 5f,
                "Minimum seconds between two Pulse Scan Chip waves.");
            _fanAngle = config.Bind(Section, "LmbFanAngle", 40f,
                "Width of the LMB fan in degrees (2..100). Mouse wheel adjusts it in game.");
            _fanRays = config.Bind(Section, "LmbFanRays", 10,
                "Fixed number of rays per LMB fan scan (3..120).");
            _lmbRange = config.Bind(Section, "LmbRange", 100f,
                "LMB fan range in world units.");
            _lmbInterval = config.Bind(Section, "LmbInterval", 0.07f,
                "Seconds between LMB fan refreshes while held or auto-scanning.");
            _dotSize = config.Bind(Section, "DotSize", 0.35f,
                "World-space size of a single mark.");
            _dedupeCell = config.Bind(Section, "DedupeCell", 0.11f,
                "Marks this close to each other are merged into one.");
            _beamLifetime = config.Bind(Section, "BeamLifetime", 0.25f,
                "Seconds a laser beam stays visible before it fades out.");
            _beamWidth = config.Bind(Section, "BeamWidth", 0.035f,
                "World-space thickness of a laser beam.");
            _beamIntensity = config.Bind(Section, "BeamIntensity", 0.20f,
                "Base brightness of laser beams (0.05..1).");
            _beamMaxDistance = config.Bind(Section, "BeamMaxDistance", 7.9f,
                "Distance at which beams become invisible (but still scan).");
            _overlayKey = config.Bind(Section, "OverlayKey", "F8",
                "Key that opens the live scanner config overlay (Unity KeyCode name).");
            _debugBlackoutKey = config.Bind(Section, "DebugBlackoutKey", "F7",
                "Debug key to toggle Blackout darkness and restore/remove eyes.");
            _pulseKey = config.Bind(Section, "PulseKey", "Mouse2",
                "Key/button for the 360-degree pulse scan (default Mouse2 / MMB).");

            _waveSpeed = config.Bind(PhysicsSection, "WaveSpeed", 42f,
                "Propagation speed of the light front in world units/sec (delay = distance / WaveSpeed).");
            _dotPopDuration = config.Bind(PhysicsSection, "DotPopDuration", 0.18f,
                "Seconds a newly arrived dot takes to grow/resolve from a spark.");
            _depthLayerCount = config.Bind(PhysicsSection, "DepthLayerCount", 3,
                "Pseudo-volume layers inside solid rock (1 = flat boundary, 3 = boundary + 2 inner strata).");
            _ricochetEnabled = config.Bind(PhysicsSection, "RicochetEnabled", true,
                "Enable secondary Dark Echo reflections off metallic/slippery surfaces.");
            _ricochetRange = config.Bind(PhysicsSection, "RicochetRange", 12f,
                "Maximum range of a reflected secondary ray.");
            _dustChance = config.Bind(PhysicsSection, "DustChance", 0.08f,
                "Per-ray chance to sample a transient airborne dust speck in open air.");
            _backgroundPingChance = config.Bind(PhysicsSection, "BackgroundPingChance", 0.14f,
                "Per-ray chance to drop a dimmed cave backwall ping along open corridors.");

            _pulseRockBudget = config.Bind(ProgressionSection, "PulseRockBudget", 18f,
                "Solid rock thickness budget (world units) a 360 pulse ray can penetrate.");
            _pulseAirRange = config.Bind(ProgressionSection, "PulseAirRange", 60f,
                "Open-air distance budget (world units) for a 360 pulse ray.");
            _pulseBehindWallStride = config.Bind(ProgressionSection, "PulseBehindWallStride", 3,
                "Sparsity stride for marks behind the first solid wall (3 = every 3rd ray).");
            _pulseBatteryCost = config.Bind(ProgressionSection, "PulseBatteryCost", 18f,
                "Battery charge units consumed by one 360 pulse wave.");
            _fanDrainPerScan = config.Bind(ProgressionSection, "FanDrainPerScan", 0.16f,
                "Battery charge units consumed per fan scan burst.");
            _kineticChargePerUnit = config.Bind(ProgressionSection, "KineticChargePerUnit", 0.45f,
                "Odradek kinetic charge gained per world unit moved.");
            _kineticIdleDrainPerSec = config.Bind(ProgressionSection, "KineticIdleDrainPerSec", 0.65f,
                "Odradek charge drained per second while standing still.");
            _trackerRadius = config.Bind(ProgressionSection, "TrackerRadius", 18f,
                "Detection radius of the Odradek Threat Tracker Chip.");
            _trackerUpkeepPerSec = config.Bind(ProgressionSection, "TrackerUpkeepPerSec", 0.25f,
                "Passive charge units/sec consumed by the Threat Tracker Chip.");

            ApplyFromConfig();
        }

        public static void ApplyFromConfig()
        {
            LidarSettings.MaxDots = _maxDots?.Value ?? LidarSettings.MaxDots;
            LidarSettings.RayStep = _rayStep?.Value ?? LidarSettings.RayStep;
            LidarSettings.PulseDuration = _pulseDuration?.Value ?? LidarSettings.PulseDuration;
            LidarSettings.PulseCooldown = _pulseCooldown?.Value ?? LidarSettings.PulseCooldown;
            LidarSettings.LmbFanAngle = _fanAngle?.Value ?? LidarSettings.LmbFanAngle;
            LidarSettings.LmbFanRays = _fanRays?.Value ?? LidarSettings.LmbFanRays;
            LidarSettings.LmbRange = _lmbRange?.Value ?? LidarSettings.LmbRange;
            LidarSettings.LmbInterval = _lmbInterval?.Value ?? LidarSettings.LmbInterval;
            LidarSettings.DotSize = _dotSize?.Value ?? LidarSettings.DotSize;
            LidarSettings.DedupeCell = _dedupeCell?.Value ?? LidarSettings.DedupeCell;
            LidarSettings.BeamLifetime = _beamLifetime?.Value ?? LidarSettings.BeamLifetime;
            LidarSettings.BeamWidth = _beamWidth?.Value ?? LidarSettings.BeamWidth;
            LidarSettings.BeamIntensity = _beamIntensity?.Value ?? LidarSettings.BeamIntensity;
            LidarSettings.BeamMaxDistance = _beamMaxDistance?.Value ?? LidarSettings.BeamMaxDistance;

            if (_overlayKey != null && Enum.TryParse(_overlayKey.Value, true, out KeyCode key))
                LidarSettings.OverlayKey = key;
            if (_debugBlackoutKey != null && Enum.TryParse(_debugBlackoutKey.Value, true, out KeyCode dbgKey))
                LidarSettings.DebugBlackoutKey = dbgKey;
            if (_pulseKey != null && Enum.TryParse(_pulseKey.Value, true, out KeyCode pulseKey))
                LidarSettings.PulseKey = pulseKey;

            LidarSettings.WaveSpeed = _waveSpeed?.Value ?? LidarSettings.WaveSpeed;
            LidarSettings.DotPopDuration = _dotPopDuration?.Value ?? LidarSettings.DotPopDuration;
            LidarSettings.DepthLayerCount = _depthLayerCount?.Value ?? LidarSettings.DepthLayerCount;
            LidarSettings.RicochetEnabled = _ricochetEnabled?.Value ?? LidarSettings.RicochetEnabled;
            LidarSettings.RicochetRange = _ricochetRange?.Value ?? LidarSettings.RicochetRange;
            LidarSettings.DustChance = _dustChance?.Value ?? LidarSettings.DustChance;
            LidarSettings.BackgroundPingChance = _backgroundPingChance?.Value ?? LidarSettings.BackgroundPingChance;

            LidarSettings.PulseRockBudget = _pulseRockBudget?.Value ?? LidarSettings.PulseRockBudget;
            LidarSettings.PulseAirRange = _pulseAirRange?.Value ?? LidarSettings.PulseAirRange;
            LidarSettings.PulseBehindWallStride = _pulseBehindWallStride?.Value ?? LidarSettings.PulseBehindWallStride;
            LidarSettings.PulseBatteryCost = _pulseBatteryCost?.Value ?? LidarSettings.PulseBatteryCost;
            LidarSettings.FanDrainPerScan = _fanDrainPerScan?.Value ?? LidarSettings.FanDrainPerScan;
            LidarSettings.KineticChargePerUnit = _kineticChargePerUnit?.Value ?? LidarSettings.KineticChargePerUnit;
            LidarSettings.KineticIdleDrainPerSec = _kineticIdleDrainPerSec?.Value ?? LidarSettings.KineticIdleDrainPerSec;
            LidarSettings.TrackerRadius = _trackerRadius?.Value ?? LidarSettings.TrackerRadius;
            LidarSettings.TrackerUpkeepPerSec = _trackerUpkeepPerSec?.Value ?? LidarSettings.TrackerUpkeepPerSec;

            LidarSettings.Clamp();
        }

        public static void WriteBack()
        {
            if (_file == null)
                return;

            if (_maxDots != null) _maxDots.Value = LidarSettings.MaxDots;
            if (_rayStep != null) _rayStep.Value = LidarSettings.RayStep;
            if (_pulseDuration != null) _pulseDuration.Value = LidarSettings.PulseDuration;
            if (_pulseCooldown != null) _pulseCooldown.Value = LidarSettings.PulseCooldown;
            if (_fanAngle != null) _fanAngle.Value = LidarSettings.LmbFanAngle;
            if (_fanRays != null) _fanRays.Value = LidarSettings.LmbFanRays;
            if (_lmbRange != null) _lmbRange.Value = LidarSettings.LmbRange;
            if (_lmbInterval != null) _lmbInterval.Value = LidarSettings.LmbInterval;
            if (_dotSize != null) _dotSize.Value = LidarSettings.DotSize;
            if (_dedupeCell != null) _dedupeCell.Value = LidarSettings.DedupeCell;
            if (_beamLifetime != null) _beamLifetime.Value = LidarSettings.BeamLifetime;
            if (_beamWidth != null) _beamWidth.Value = LidarSettings.BeamWidth;
            if (_beamIntensity != null) _beamIntensity.Value = LidarSettings.BeamIntensity;
            if (_beamMaxDistance != null) _beamMaxDistance.Value = LidarSettings.BeamMaxDistance;
            if (_overlayKey != null) _overlayKey.Value = LidarSettings.OverlayKey.ToString();
            if (_debugBlackoutKey != null) _debugBlackoutKey.Value = LidarSettings.DebugBlackoutKey.ToString();
            if (_pulseKey != null) _pulseKey.Value = LidarSettings.PulseKey.ToString();

            if (_waveSpeed != null) _waveSpeed.Value = LidarSettings.WaveSpeed;
            if (_dotPopDuration != null) _dotPopDuration.Value = LidarSettings.DotPopDuration;
            if (_depthLayerCount != null) _depthLayerCount.Value = LidarSettings.DepthLayerCount;
            if (_ricochetEnabled != null) _ricochetEnabled.Value = LidarSettings.RicochetEnabled;
            if (_ricochetRange != null) _ricochetRange.Value = LidarSettings.RicochetRange;
            if (_dustChance != null) _dustChance.Value = LidarSettings.DustChance;
            if (_backgroundPingChance != null) _backgroundPingChance.Value = LidarSettings.BackgroundPingChance;

            if (_pulseRockBudget != null) _pulseRockBudget.Value = LidarSettings.PulseRockBudget;
            if (_pulseAirRange != null) _pulseAirRange.Value = LidarSettings.PulseAirRange;
            if (_pulseBehindWallStride != null) _pulseBehindWallStride.Value = LidarSettings.PulseBehindWallStride;
            if (_pulseBatteryCost != null) _pulseBatteryCost.Value = LidarSettings.PulseBatteryCost;
            if (_fanDrainPerScan != null) _fanDrainPerScan.Value = LidarSettings.FanDrainPerScan;
            if (_kineticChargePerUnit != null) _kineticChargePerUnit.Value = LidarSettings.KineticChargePerUnit;
            if (_kineticIdleDrainPerSec != null) _kineticIdleDrainPerSec.Value = LidarSettings.KineticIdleDrainPerSec;
            if (_trackerRadius != null) _trackerRadius.Value = LidarSettings.TrackerRadius;
            if (_trackerUpkeepPerSec != null) _trackerUpkeepPerSec.Value = LidarSettings.TrackerUpkeepPerSec;

            _file.Save();
            Debug.Log("[CU_LiDAR_Blackout] LiDAR scanner settings saved to config.");
        }

        public static void ResetToDefaults()
        {
            LidarSettings.ResetToDefaults();
            LidarSettings.Clamp();
            WriteBack();
        }
    }
}
