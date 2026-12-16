using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Odradek-exclusive smart Threat Tracker. When worn with the Threat Tracker Chip and powered,
    /// scans within <see cref="LidarSettings.TrackerRadius"/> for living enemies and active hazards,
    /// painting pulsing hitbox-sized outlines and emitting proximity-proportional stereo beeps.
    /// </summary>
    public static class LidarTracker
    {
        private const float ScanInterval = 0.22f;
        private const float MarkerLifetime = 0.50f;
        private const float FarBeepInterval = 1.35f;
        private const float NearBeepInterval = 0.14f;
        private const float MinOutlineHalfExtent = 0.24f;
        private const float FallingStalactiteVelocityY = -1.2f;

        private static readonly Color OutlineColor = new Color(1.0f, 0.06f, 0.28f, 1.0f);
        private static readonly Color CenterHighlightColor = new Color(1.0f, 0.72f, 0.78f, 1.0f);

        private static readonly FieldInfo BearTrapActivatedField =
            typeof(BearTrap).GetField("activated", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo MineExplodedField =
            typeof(MineScript).GetField("exploded", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo SpikeStabberActivatedField =
            typeof(SpikeStabberScript).GetField("activated", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo SoundCannonSpentField =
            typeof(SoundCannon).GetField("spent", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo CaveTickSpawnerStartedField =
            typeof(CaveTickSpawner).GetField("started", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly Dictionary<int, Bounds> DetectedTargets = new Dictionary<int, Bounds>(32);

        private static float _nextScanTime;
        private static float _lastBeepTime = -10f;
        private static bool _hasActiveThreat;
        private static Bounds _closestThreatBounds;

        /// <summary>
        /// Advances threat tracking for a worn Odradek. Consumes passive battery upkeep, emits
        /// hitbox-sized outlines around active threats, and drives proximity-scaled stereo beeps.
        /// </summary>
        public static void Tick(Body body, LidarCapabilities caps, float dt)
        {
            if (body == null || !caps.IsValid || !caps.IsWornOdradek || !caps.HasTrackerModule || !caps.HasCharge)
            {
                _hasActiveThreat = false;
                return;
            }

            if (!LidarPower.TryConsumeTrackerUpkeep(caps.ScannerItem, dt))
            {
                _hasActiveThreat = false;
                return;
            }

            float radius = Mathf.Clamp(
                LidarSettings.TrackerRadius,
                LidarSettings.MinTrackerRadius,
                LidarSettings.MaxTrackerRadius);

            if (Time.time >= _nextScanTime)
            {
                _nextScanTime = Time.time + ScanInterval;
                ScanAndMarkThreats(body, radius);
            }

            TickProximityBeep(body.transform.position, radius);
        }

        private static void ScanAndMarkThreats(Body body, float radius)
        {
            Vector2 bodyPos = body.transform.position;
            Collider2D[] hits = Physics2D.OverlapCircleAll(bodyPos, radius);
            DetectedTargets.Clear();

            if (hits != null)
            {
                for (int i = 0; i < hits.Length; i++)
                {
                    Collider2D col = hits[i];
                    if (col == null)
                        continue;
                    if (col.transform == body.transform || col.transform.IsChildOf(body.transform))
                        continue;

                    if (!TryResolveThreatTarget(body, col, out int targetId))
                        continue;

                    Bounds colBounds = col.bounds;
                    if (DetectedTargets.TryGetValue(targetId, out Bounds existing))
                    {
                        existing.Encapsulate(colBounds);
                        DetectedTargets[targetId] = existing;
                    }
                    else
                    {
                        DetectedTargets[targetId] = colBounds;
                    }
                }
            }

            if (DetectedTargets.Count == 0)
            {
                _hasActiveThreat = false;
                return;
            }

            float minDist = float.MaxValue;
            Bounds closestBounds = default;

            foreach (Bounds bounds in DetectedTargets.Values)
            {
                EmitThreatOutline(bounds);

                Vector2 edgePoint = bounds.ClosestPoint(bodyPos);
                float dist = Vector2.Distance(bodyPos, edgePoint);
                if (dist < minDist)
                {
                    minDist = dist;
                    closestBounds = bounds;
                }
            }

            _hasActiveThreat = true;
            _closestThreatBounds = closestBounds;
        }

        private static void TickProximityBeep(Vector2 bodyPos, float radius)
        {
            if (!_hasActiveThreat || radius <= 0.001f)
                return;

            Vector2 edgePoint = _closestThreatBounds.ClosestPoint(bodyPos);
            float minDist = Vector2.Distance(bodyPos, edgePoint);
            float proximity = 1f - Mathf.Clamp01(minDist / radius);
            float interval = Mathf.Lerp(FarBeepInterval, NearBeepInterval, proximity);

            float now = Time.unscaledTime;
            if (now - _lastBeepTime < interval)
                return;

            _lastBeepTime = now;
            LidarAudio.PlayTrackerBeep((Vector2)_closestThreatBounds.center, proximity);
        }

        private static bool TryResolveThreatTarget(Body playerBody, Collider2D col, out int targetId)
        {
            targetId = 0;
            Transform t = col.transform;

            // Explicitly exclude non-threat props (Bouncecap and Waste pipe).
            if (t.GetComponentInParent<BounceShroom>() != null ||
                t.GetComponentInParent<OilPipeScript>() != null)
            {
                return false;
            }

            if (TryResolveConditionalHazard(t, out bool isHazard, out targetId))
                return isHazard;

            if (TryResolveAlwaysActiveHazard(t, out targetId))
                return true;

            if (LidarScannerService.IsEnemyCollider(col))
            {
                Body otherBody = t.GetComponentInParent<Body>();
                if (otherBody != null)
                {
                    if (otherBody == playerBody || !otherBody.alive)
                        return false;

                    targetId = otherBody.GetInstanceID();
                    return true;
                }

                targetId = t.root.GetInstanceID();
                return true;
            }

            return false;
        }

        private static bool TryResolveConditionalHazard(Transform t, out bool active, out int targetId)
        {
            active = false;
            targetId = 0;

            BearTrap bearTrap = t.GetComponentInParent<BearTrap>();
            if (bearTrap != null)
            {
                active = bearTrap.isActiveAndEnabled &&
                         bearTrap.transform.childCount > 0 &&
                         bearTrap.caughtLimb == null &&
                         !ReadPrivateBool(BearTrapActivatedField, bearTrap);
                targetId = bearTrap.GetInstanceID();
                return true;
            }

            MineScript mine = t.GetComponentInParent<MineScript>();
            if (mine != null)
            {
                active = mine.isActiveAndEnabled && !ReadPrivateBool(MineExplodedField, mine);
                targetId = mine.GetInstanceID();
                return true;
            }

            GunmineScript gunmine = t.GetComponentInParent<GunmineScript>();
            if (gunmine != null)
            {
                active = gunmine.isActiveAndEnabled && gunmine.cooldown <= 0f;
                targetId = gunmine.GetInstanceID();
                return true;
            }

            StalactiteDropper stalactite = t.GetComponentInParent<StalactiteDropper>();
            if (stalactite != null)
            {
                active = stalactite.isActiveAndEnabled &&
                         stalactite.TryGetComponent<Rigidbody2D>(out var rb) &&
                         rb.bodyType == RigidbodyType2D.Dynamic &&
                         rb.velocity.y < FallingStalactiteVelocityY;
                targetId = stalactite.GetInstanceID();
                return true;
            }

            SpikeStabberScript spike = t.GetComponentInParent<SpikeStabberScript>();
            if (spike != null)
            {
                active = spike.isActiveAndEnabled && !ReadPrivateBool(SpikeStabberActivatedField, spike);
                targetId = spike.GetInstanceID();
                return true;
            }

            JumpPadScript jumpPad = t.GetComponentInParent<JumpPadScript>();
            if (jumpPad != null)
            {
                active = jumpPad.isActiveAndEnabled && !jumpPad.disabled;
                targetId = jumpPad.GetInstanceID();
                return true;
            }

            SoundCannon soundCannon = t.GetComponentInParent<SoundCannon>();
            if (soundCannon != null)
            {
                active = soundCannon.isActiveAndEnabled && !ReadPrivateBool(SoundCannonSpentField, soundCannon);
                targetId = soundCannon.GetInstanceID();
                return true;
            }

            CaveTickSpawner tickSpawner = t.GetComponentInParent<CaveTickSpawner>();
            if (tickSpawner != null)
            {
                active = tickSpawner.isActiveAndEnabled && !ReadPrivateBool(CaveTickSpawnerStartedField, tickSpawner);
                targetId = tickSpawner.GetInstanceID();
                return true;
            }

            return false;
        }

        private static bool TryResolveAlwaysActiveHazard(Transform t, out int targetId)
        {
            return TryFindActive<GeyserScript>(t, out targetId) ||
                   TryFindActive<BarbedFence>(t, out targetId) ||
                   TryFindActive<CoilScript>(t, out targetId) ||
                   TryFindActive<RadioactiveObject>(t, out targetId) ||
                   TryFindActive<GrabberPlant>(t, out targetId) ||
                   TryFindActive<PistonScript>(t, out targetId) ||
                   TryFindActive<GroundGlass>(t, out targetId) ||
                   TryFindActive<SawbladeScript>(t, out targetId) ||
                   TryFindActive<TurretScript>(t, out targetId) ||
                   TryFindActive<CeilingTurret>(t, out targetId) ||
                   TryFindActive<LaserDroneScript>(t, out targetId);
        }

        private static bool TryFindActive<T>(Transform t, out int targetId) where T : Behaviour
        {
            T comp = t.GetComponentInParent<T>();
            if (comp != null && comp.isActiveAndEnabled)
            {
                targetId = comp.GetInstanceID();
                return true;
            }

            targetId = 0;
            return false;
        }

        private static bool ReadPrivateBool(FieldInfo field, object target)
        {
            return field != null && target != null && (bool)field.GetValue(target);
        }

        private static void EmitThreatOutline(Bounds bounds)
        {
            Vector2 center = bounds.center;
            Vector2 extents = bounds.extents;
            float sizeMult = Mathf.Clamp(extents.magnitude * 0.75f, 0.9f, 1.85f);

            float pulse = 1f + 0.08f * Mathf.Sin(Time.time * 10f);
            float hx = Mathf.Max(extents.x, MinOutlineHalfExtent) * pulse;
            float hy = Mathf.Max(extents.y, MinOutlineHalfExtent) * pulse;

            // 4 hitbox corners
            EmitDot(center + new Vector2(-hx, -hy), OutlineColor, sizeMult);
            EmitDot(center + new Vector2(hx, -hy), OutlineColor, sizeMult);
            EmitDot(center + new Vector2(hx, hy), OutlineColor, sizeMult);
            EmitDot(center + new Vector2(-hx, hy), OutlineColor, sizeMult);

            // 4 edge midpoints
            float midSize = sizeMult * 0.9f;
            EmitDot(center + new Vector2(0f, hy), OutlineColor, midSize);
            EmitDot(center + new Vector2(0f, -hy), OutlineColor, midSize);
            EmitDot(center + new Vector2(hx, 0f), OutlineColor, midSize);
            EmitDot(center + new Vector2(-hx, 0f), OutlineColor, midSize);

            // Center cross with high-contrast white-pink core
            float cx = Mathf.Clamp(extents.x * 0.42f, 0.14f, 0.65f);
            float cy = Mathf.Clamp(extents.y * 0.42f, 0.14f, 0.65f);
            float armSize = sizeMult * 0.8f;

            EmitDot(center, CenterHighlightColor, sizeMult * 1.15f);
            EmitDot(center + new Vector2(cx, 0f), CenterHighlightColor, armSize);
            EmitDot(center + new Vector2(-cx, 0f), CenterHighlightColor, armSize);
            EmitDot(center + new Vector2(0f, cy), CenterHighlightColor, armSize);
            EmitDot(center + new Vector2(0f, -cy), CenterHighlightColor, armSize);
        }

        private static void EmitDot(Vector2 position, Color color, float sizeMult)
        {
            LidarDots.AddTransient(
                position,
                color,
                LidarMarkKind.Tracker,
                MarkerLifetime,
                sizeMult,
                isWater: false,
                playAudio: false);
        }
    }
}
