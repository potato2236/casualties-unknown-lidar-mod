using System;
using System.Collections.Generic;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Raycasting, surface classification, terrain passability analysis, pseudo-volume wall depth,
    /// ricochets, void dust/backwall pings, 360-degree pulse rock-budget marching, and emergency
    /// beacon emission.
    /// </summary>
    public static class LidarScannerService
    {
        private const int LayerIgnoreRaycast = 2;
        private const int LayerUi = 5;
        private const int LayerLimb = 8;
        private const int LayerBody = 9;
        private const int LayerDescriptor = 10;
        private const ushort BlockThinIce = 28;
        private const ushort BlockPowderSnow = 29;
        private const ushort BlockCopperOre = 34;
        private const ushort BlockTitaniumOre = 35;
        private const float OreProbeStep = 0.65f;
        private const int MaxOreSamplesPerRay = 2;

        // Descriptor (10) holds non-solid props such as bushes, glow plants and lamps, so it must be
        // scanned; only Ignore Raycast helper colliders and UI stay out.
        private const int ScanMask = ~((1 << LayerIgnoreRaycast) | (1 << LayerUi));

        private sealed class HitDistanceComparerImpl : IComparer<RaycastHit2D>
        {
            public int Compare(RaycastHit2D a, RaycastHit2D b) => a.distance.CompareTo(b.distance);
        }

        private static readonly RaycastHit2D[] HitBuffer = new RaycastHit2D[64];
        private static readonly IComparer<RaycastHit2D> HitDistanceComparer = new HitDistanceComparerImpl();
        private static float _nextLmbScan;
        private static int _copperColorPhase;

        /// <summary>Returns true if the collider belongs to a mechanical trap, turret, or environmental hazard.</summary>
        public static bool IsTrapCollider(Collider2D collider)
        {
            if (collider == null)
                return false;

            Transform t = collider.transform;
            return t.GetComponentInParent<BearTrap>() != null ||
                   t.GetComponentInParent<MineScript>() != null ||
                   t.GetComponentInParent<GunmineScript>() != null ||
                   t.GetComponentInParent<TurretScript>() != null ||
                   t.GetComponentInParent<CeilingTurret>() != null ||
                   t.GetComponentInParent<SpikeStabberScript>() != null ||
                   t.GetComponentInParent<SawbladeScript>() != null ||
                   t.GetComponentInParent<FanTrap>() != null ||
                   t.GetComponentInParent<CoilScript>() != null ||
                   t.GetComponentInParent<LaserDroneScript>() != null ||
                   t.GetComponentInParent<JumpPadScript>() != null ||
                   t.GetComponentInParent<CaveTickSpawner>() != null ||
                   t.GetComponentInParent<SoundCannon>() != null ||
                   t.GetComponentInParent<BarbedFence>() != null ||
                   t.GetComponentInParent<RadioactiveObject>() != null ||
                   t.GetComponentInParent<PistonScript>() != null ||
                   t.GetComponentInParent<GroundGlass>() != null ||
                   t.GetComponentInParent<GrabberPlant>() != null;
        }

        /// <summary>Returns true if the collider belongs to a special traversal/interactive object (vines, ladders, geysers, bouncecap).</summary>
        public static bool IsSpecialBlockCollider(Collider2D collider)
        {
            if (collider == null)
                return false;

            Transform t = collider.transform;
            return t.GetComponentInParent<Climbable>() != null ||
                   t.GetComponentInParent<GeyserScript>() != null ||
                   t.GetComponentInChildren<GeyserScript>() != null ||
                   t.GetComponentInParent<BounceShroom>() != null;
        }

        /// <summary>Returns true if the collider belongs to a living creature or hostile NPC.</summary>
        public static bool IsEnemyCollider(Collider2D collider)
        {
            if (collider == null)
                return false;

            Transform t = collider.transform;
            if (collider.gameObject.layer == LayerBody || collider.gameObject.layer == LayerLimb)
            {
                if (t.GetComponentInParent<Body>() != null)
                    return true;
            }

            if (collider.CompareTag("Guard") || collider.CompareTag("Scientist"))
                return true;

            if (t.GetComponentInParent<CaveTicks>() != null ||
                t.GetComponentInParent<CrystalEnemy>() != null ||
                t.GetComponentInParent<GuardScript>() != null ||
                t.GetComponentInParent<SpiderHandler>() != null)
            {
                return true;
            }

            BuildingEntity building = t.GetComponentInParent<BuildingEntity>();
            return building != null && building.animal;
        }

        /// <summary>
        /// Raises the player's arm into the aiming pose while holding a handheld LiDAR scanner
        /// (Basic or Upgraded) and rotates the held item toward <see cref="Body.targetLookPos"/>.
        /// Invoked from a Postfix on <c>Body.HandleVisuals</c>.
        /// </summary>
        public static void ApplyRaisedHoldPose(Body body)
        {
            if (body == null || body.armsAnimator == null || !body.HoldingItem(body.handSlot))
                return;

            Item item = body.GetItem(body.handSlot);
            if (item == null ||
                !LidarCapabilities.IsScannerId(item.id) ||
                LidarCapabilities.GetTier(item.id) == LidarTier.Odradek)
            {
                return;
            }

            body.armsAnimator.SetBool("gun", true);

            float facing = body.isRight ? 1f : -1f;
            Vector2 toTarget = (Vector2)body.targetLookPos - (Vector2)item.transform.position;
            if (toTarget.sqrMagnitude < 0.0001f)
                toTarget = Vector2.right * facing;
            float z = Vector2.SignedAngle(Vector2.right * facing, toTarget.normalized);

            if (body.forceNoMovement)
                item.transform.localEulerAngles = new Vector3(0f, 0f, item.Stats.slotRotation);
            else
                item.transform.eulerAngles = new Vector3(0f, 0f, z);
        }

        /// <summary>LMB sweep: a fan of rays from a handheld scanner toward the cursor.</summary>
        public static void ScanFan(Body body, Item item)
        {
            if (body == null || item == null)
                return;
            if (!body.HoldingItem(body.handSlot) || body.GetItem(body.handSlot) != item)
                return;

            LidarCapabilities caps = LidarCapabilities.FromItem(item, isWornOdradek: false);
            ScanFanWithCaps(body, item.transform.position, caps);
        }

        /// <summary>LMB sweep using resolved capabilities (handheld scanner or worn Odradek).</summary>
        public static void ScanFanWithCaps(Body body, Vector2 origin, LidarCapabilities caps)
        {
            if (body == null || !caps.IsValid)
                return;
            if (LidarOverlay.Visible || LidarSweep.Active)
                return;
            if (Time.time < _nextLmbScan)
                return;

            _nextLmbScan = Time.time + LidarSettings.LmbInterval;

            if (!caps.HasCharge || !LidarPower.TryConsumeFanCharge(caps.ScannerItem))
            {
                LidarAudio.PlayLowBattery();
                return;
            }

            Vector3 lookTarget = body.targetLookPos;
            Vector2 direction = new Vector2(lookTarget.x, lookTarget.y) - origin;
            if (direction.sqrMagnitude < 0.0001f)
                direction = new Vector2(lookTarget.x, lookTarget.y) - (Vector2)body.transform.position;
            if (direction.sqrMagnitude < 0.0001f)
                direction = body.transform.right;
            direction.Normalize();

            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            int rays = LidarSettings.FanRayCount;
            float fanAngle = Mathf.Clamp(LidarSettings.LmbFanAngle, LidarSettings.MinFanAngle, LidarSettings.MaxFanAngle);
            float range = LidarSettings.LmbRange;
            float halfAngle = fanAngle * 0.5f;
            float step = fanAngle / rays;

            bool lowBatteryFlicker = caps.IsWornOdradek && caps.ChargeFraction < 0.10f;
            float flickerSeverity = lowBatteryFlicker
                ? Mathf.Clamp01((0.10f - caps.ChargeFraction) / 0.10f)
                : 0f;

            for (int i = 0; i < rays; i++)
            {
                if (lowBatteryFlicker && UnityEngine.Random.value < flickerSeverity * 0.65f)
                    continue;

                float t = (i + 0.5f) / rays;
                float angle = baseAngle - halfAngle + t * fanAngle;
                angle += UnityEngine.Random.Range(-0.3f, 0.3f) * step;
                ScanRay(body, origin, angle, range, true, caps);
            }
        }

        /// <summary>Starts the 360-degree pulse sweep (requires Pulse Scan Chip and battery).</summary>
        public static bool Pulse360(Body body)
        {
            return LidarSweep.TryStart(body);
        }

        /// <summary>Removes every mark, in-flight wave entry, beam, and running sweep.</summary>
        public static void ClearAll()
        {
            LidarSweep.Cancel();
            LidarWaveQueue.Clear();
            LidarDots.Clear();
            LidarBeams.Clear();
        }

        /// <summary>Backwards-compatible overload resolving capabilities from <paramref name="body"/>.</summary>
        public static void ScanRay(Body body, Vector2 origin, float angleDegrees, float range, bool withBeam)
        {
            LidarCapabilities caps = LidarCapabilities.Resolve(body);
            ScanRay(body, origin, angleDegrees, range, withBeam, caps);
        }

        /// <summary>
        /// Casts one ray from the scanner and schedules wave-delayed marks, air dust/backwall
        /// pings, pseudo-volume wall depth layers, buried ore probes, water ripples, and
        /// reflective ricochets.
        /// </summary>
        public static void ScanRay(
            Body body,
            Vector2 origin,
            float angleDegrees,
            float range,
            bool withBeam,
            LidarCapabilities caps)
        {
            float radians = angleDegrees * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            float beamBrightness = (caps.IsWornOdradek && caps.ChargeFraction < 0.10f)
                ? UnityEngine.Random.Range(0.15f, 1.0f)
                : 1f;

            bool hit = CastRay(
                body, origin, angleDegrees, range,
                out Vector2 point, out Vector2 normal, out Collider2D collider,
                out bool isSolid, out var extraHits);

            float hitDist = hit ? Vector2.Distance(origin, point) : range;

            if (TryFindWaterSurface(origin, angleDegrees, hitDist, out Vector2 waterPoint))
            {
                float waterDist = Vector2.Distance(origin, waterPoint);
                Color waterColor = caps.HasColorClassification ? LidarSettings.WaterColor : LidarSettings.MonoColor;
                LidarWaveQueue.Enqueue(
                    waterPoint, waterColor, LidarMarkKind.Water, waterDist,
                    sizeMult: 1f, isTransient: true, lifetime: UnityEngine.Random.Range(1.8f, 3.2f),
                    isWater: true, audioKind: LidarMarkKind.Water, playAudio: true,
                    isOdradek: caps.IsWornOdradek);

                if (!hit && withBeam)
                    LidarBeams.Add(origin, waterPoint, ScaleBrightness(waterColor, beamBrightness));
            }

            EmitAirEffects(origin, dir, hitDist);

            if (!hit)
                return;

            LidarMarkKind trueKind = Classify(collider);
            LidarMarkKind visualKind = trueKind;
            LidarMarkKind audioKind = trueKind;
            if (trueKind == LidarMarkKind.Wall)
            {
                if (IsHazardBlockAt(point, normal))
                    audioKind = LidarMarkKind.Trap;

                if (IsUnstableBlockAt(point, normal))
                    visualKind = LidarMarkKind.SpecialBlock;
                else if (caps.HasTerrainModule && normal.y > 0.25f)
                    visualKind = ClassifyTerrainPassability(point, normal);
            }

            Color color = ResolveColor(visualKind, caps);
            LidarWaveQueue.Enqueue(
                point, color, visualKind, hitDist,
                sizeMult: 1f, isTransient: false, lifetime: 0f,
                isWater: false, audioKind: audioKind, playAudio: true,
                isOdradek: caps.IsWornOdradek);

            if (extraHits != null)
            {
                for (int i = 0; i < extraHits.Count; i++)
                {
                    var (extraPoint, extraCollider) = extraHits[i];
                    LidarMarkKind extraKind = Classify(extraCollider);
                    Color extraColor = ResolveColor(extraKind, caps);
                    float extraDist = Vector2.Distance(origin, extraPoint);
                    LidarWaveQueue.Enqueue(
                        extraPoint, extraColor, extraKind, extraDist,
                        sizeMult: 1f, isTransient: false, lifetime: 0f,
                        isWater: false, audioKind: extraKind, playAudio: true,
                        isOdradek: caps.IsWornOdradek);
                }
            }

            if (withBeam)
                LidarBeams.Add(origin, point, ScaleBrightness(color, beamBrightness));

            if (isSolid && trueKind == LidarMarkKind.Wall)
            {
                if (LidarSettings.DepthLayerCount >= 2)
                    EmitWallDepthLayers(point, dir, hitDist, color, visualKind);

                if (caps.Tier >= LidarTier.Upgraded)
                    EmitOreProbes(point, dir, hitDist, caps);
            }

            if (LidarSettings.RicochetEnabled)
                TryEmitRicochet(body, point, normal, dir, collider, isSolid, hitDist, withBeam, beamBrightness, caps);
        }

        /// <summary>
        /// Marches a 360-degree pulse ray outward in 0.35u steps with separate rock-penetration
        /// and open-air budgets. Marks are emitted at surface boundaries and collider hits, with
        /// behind-wall sparsity and dimming once at least one wall has been crossed.
        /// </summary>
        public static void ScanPulseRay(
            Body body,
            Vector2 origin,
            float angleDegrees,
            int rayIndex,
            LidarCapabilities caps)
        {
            WorldGeneration world = WorldGeneration.world;
            float airRange = Mathf.Max(5f, LidarSettings.PulseAirRange);
            if (world == null)
            {
                ScanRay(body, origin, angleDegrees, airRange, false, caps);
                return;
            }

            const float step = 0.35f;
            float rockBudget = Mathf.Max(1f, LidarSettings.PulseRockBudget);
            int behindStride = Mathf.Max(1, LidarSettings.PulseBehindWallStride);
            float maxRayDist = airRange + rockBudget;

            float radians = angleDegrees * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            int hitCount = Physics2D.RaycastNonAlloc(origin, dir, HitBuffer, maxRayDist, ScanMask);
            if (hitCount > 1)
                Array.Sort(HitBuffer, 0, hitCount, HitDistanceComparer);

            FluidManager fluids = FluidManager.main;
            bool hasFluids = fluids != null && fluids.fluid != null;

            float rockUsed = 0f;
            float airUsed = 0f;
            int wallCrossings = 0;
            bool wasSolid = world.GetBlock(origin) != 0;
            bool wasInLiquid = hasFluids && fluids.GetLiquid(origin) > 0;
            int hitIdx = 0;

            for (float dist = step; rockUsed < rockBudget && airUsed < airRange; dist += step)
            {
                Vector2 pos = origin + dir * dist;
                bool isSolid = world.GetBlock(pos) != 0;
                if (isSolid)
                    rockUsed += step;
                else
                    airUsed += step;

                if (hasFluids)
                {
                    bool inLiquid = fluids.GetLiquid(pos) > 0;
                    if (inLiquid && !wasInLiquid && (wallCrossings == 0 || rayIndex % behindStride == 0))
                    {
                        Color wc = caps.HasColorClassification ? LidarSettings.WaterColor : LidarSettings.MonoColor;
                        if (wallCrossings >= 1)
                            wc = ScaleBrightness(wc, 0.55f);
                        float sizeM = wallCrossings >= 1 ? 0.65f : 1f;
                        LidarWaveQueue.Enqueue(
                            pos, wc, LidarMarkKind.Water, dist, sizeM,
                            isTransient: true, lifetime: UnityEngine.Random.Range(1.8f, 3.2f),
                            isWater: true, audioKind: LidarMarkKind.Water, playAudio: wallCrossings == 0,
                            isOdradek: caps.IsWornOdradek);
                    }
                    wasInLiquid = inLiquid;
                }

                if (isSolid && !wasSolid)
                {
                    EmitPulseWallBoundary(world, pos, dir, dist, wallCrossings, rayIndex, behindStride, caps);
                    wallCrossings++;
                }
                else if (!isSolid && wasSolid)
                {
                    int behindLevel = Mathf.Max(1, wallCrossings);
                    if (rayIndex % behindStride == 0)
                    {
                        Color backCol = ScaleBrightness(ResolveColor(LidarMarkKind.Wall, caps), 0.55f);
                        LidarWaveQueue.Enqueue(
                            pos, backCol, LidarMarkKind.Wall, dist, sizeMult: 0.65f,
                            isTransient: false, lifetime: 0f, isWater: false,
                            audioKind: LidarMarkKind.Wall, playAudio: false);
                    }
                    wallCrossings = behindLevel;
                }

                wasSolid = isSolid;
                EmitPulseColliderHits(body, dist, hitCount, ref hitIdx, wallCrossings, rayIndex, behindStride, caps);
            }
        }

        /// <summary>
        /// Emits a small expanding cyan-white ring plus 16 short-range monochrome rays so a
        /// dropped 0%-charge scanner remains findable in total darkness.
        /// </summary>
        public static void EmitEmergencyBeacon(Vector2 origin)
        {
            Color ringColor = new Color(0.55f, 0.95f, 1.0f, 0.9f);
            LidarBeams.AddRing(origin, 1.25f, ringColor, 32);
            LidarAudio.PlayEmergencyBeacon(origin);

            var beaconCaps = new LidarCapabilities
            {
                Tier = LidarTier.Basic,
                HasColorClassification = false
            };

            const int rays = 16;
            const float range = 6f;
            float step = 360f / rays;
            for (int i = 0; i < rays; i++)
            {
                float angle = i * step;
                ScanRay(null, origin, angle, range, withBeam: false, beaconCaps);
            }
        }

        /// <summary>Backwards-compatible CastRay overload without surface normal or solidity flag.</summary>
        public static bool CastRay(
            Body body, Vector2 origin, float angleDegrees, float range,
            out Vector2 point, out Collider2D collider,
            out List<(Vector2 point, Collider2D collider)> extraHits)
        {
            return CastRay(body, origin, angleDegrees, range, out point, out _, out collider, out _, out extraHits);
        }

        /// <summary>
        /// Casts a ray and returns all meaningful hits (passthrough, climbable, and the first solid).
        /// Passthrough objects (doors, showers, buttons) and climbables (vines, ladders) are
        /// recorded in <paramref name="extraHits"/> while the ray continues to the first solid.
        /// </summary>
        public static bool CastRay(
            Body body, Vector2 origin, float angleDegrees, float range,
            out Vector2 point, out Vector2 normal, out Collider2D collider, out bool isSolid,
            out List<(Vector2 point, Collider2D collider)> extraHits)
        {
            point = Vector2.zero;
            normal = Vector2.up;
            collider = null;
            isSolid = false;
            extraHits = null;

            float radians = angleDegrees * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            int hitCount = Physics2D.RaycastNonAlloc(origin, direction, HitBuffer, range, ScanMask);
            if (hitCount == 0)
                return false;

            if (hitCount > 1)
                Array.Sort(HitBuffer, 0, hitCount, HitDistanceComparer);

            Vector2 lastExtraNormal = Vector2.up;
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit2D hit = HitBuffer[i];
                Collider2D candidate = hit.collider;
                if (candidate == null || IsBodyCollider(body, candidate))
                    continue;

                bool isPassthrough = candidate.gameObject.layer == LayerDescriptor ||
                                     IsPassthroughObject(candidate) ||
                                     (candidate.isTrigger && (IsTrapCollider(candidate) || IsSpecialBlockCollider(candidate)));
                bool isClimbable = IsClimbable(candidate);

                if (isPassthrough || isClimbable)
                {
                    if (extraHits == null)
                        extraHits = new List<(Vector2, Collider2D)>(4);
                    extraHits.Add((hit.point, candidate));
                    lastExtraNormal = hit.normal;
                    continue;
                }

                if (candidate.isTrigger)
                    continue;

                collider = candidate;
                point = hit.point;
                normal = hit.normal;
                isSolid = true;
                return true;
            }

            if (extraHits != null && extraHits.Count > 0)
            {
                var last = extraHits[extraHits.Count - 1];
                collider = last.collider;
                point = last.point;
                normal = lastExtraNormal;
                return true;
            }

            return false;
        }

        private static bool IsBodyCollider(Body body, Collider2D candidate)
        {
            return body != null &&
                   (candidate.transform == body.transform || candidate.transform.IsChildOf(body.transform));
        }

        private static bool IsPassthroughObject(Collider2D collider)
        {
            Transform t = collider.transform;
            return t.GetComponentInParent<CosmeticDoor>() != null ||
                   t.GetComponentInParent<LifepodShower>() != null ||
                   t.GetComponentInParent<LifepodButton>() != null;
        }

        private static bool IsClimbable(Collider2D collider)
        {
            return collider.transform.GetComponentInParent<Climbable>() != null;
        }

        private static void EmitAirEffects(Vector2 origin, Vector2 dir, float hitDist)
        {
            if (hitDist <= 1.2f)
                return;

            if (LidarSettings.DustChance > 0f && UnityEngine.Random.value < LidarSettings.DustChance)
            {
                float d = UnityEngine.Random.Range(0.8f, Mathf.Min(hitDist - 0.3f, 28f));
                LidarWaveQueue.Enqueue(
                    origin + dir * d, LidarSettings.DustColor, LidarMarkKind.Dust, d,
                    sizeMult: 0.45f, isTransient: true, lifetime: UnityEngine.Random.Range(0.6f, 1.2f),
                    isWater: false, audioKind: LidarMarkKind.Dust, playAudio: false);
            }

            WorldGeneration world = WorldGeneration.world;
            if (LidarSettings.BackgroundPingChance > 0f &&
                world != null &&
                UnityEngine.Random.value < LidarSettings.BackgroundPingChance)
            {
                float d = UnityEngine.Random.Range(1.0f, Mathf.Min(hitDist - 0.25f, 36f));
                Vector2 bgPos = origin + dir * d;
                if (world.GetBlock(bgPos) == 0)
                {
                    LidarWaveQueue.Enqueue(
                        bgPos, LidarSettings.BackgroundColor, LidarMarkKind.Background, d,
                        sizeMult: 0.7f, isTransient: false, lifetime: 0f,
                        isWater: false, audioKind: LidarMarkKind.Background, playAudio: false);
                }
            }
        }

        private static void EmitWallDepthLayers(
            Vector2 point,
            Vector2 dir,
            float hitDist,
            Color baseColor,
            LidarMarkKind visualKind)
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null)
                return;

            int layers = LidarSettings.DepthLayerCount;
            if (layers >= 2)
                TryEnqueueDepthLayer(world, point, dir, hitDist, 0.38f, ScaleBrightness(baseColor, 0.42f), visualKind);
            if (layers >= 3)
                TryEnqueueDepthLayer(world, point, dir, hitDist, 0.80f, ScaleBrightness(baseColor, 0.18f), visualKind);
        }

        private static void TryEnqueueDepthLayer(
            WorldGeneration world,
            Vector2 point,
            Vector2 dir,
            float hitDist,
            float depthOffset,
            Color color,
            LidarMarkKind visualKind)
        {
            Vector2 sample = point + dir * depthOffset;
            if (world.GetBlock(sample) == 0)
                return;

            LidarWaveQueue.Enqueue(
                sample, color, visualKind, hitDist + depthOffset,
                sizeMult: 0.85f, isTransient: false, lifetime: 0f,
                isWater: false, audioKind: LidarMarkKind.Wall, playAudio: false);
        }

        private static void EmitOreProbes(Vector2 point, Vector2 dir, float hitDist, LidarCapabilities caps)
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null)
                return;

            float maxDepth = Mathf.Clamp(
                LidarSettings.OreScanDepth,
                LidarSettings.MinOreScanDepth,
                LidarSettings.MaxOreScanDepth);

            int found = 0;
            bool enteredSolid = false;
            Vector2Int lastOreBlock = new Vector2Int(int.MinValue, int.MinValue);

            for (float depth = 0.35f; depth <= maxDepth && found < MaxOreSamplesPerRay; depth += OreProbeStep)
            {
                Vector2 sample = point + dir * depth;
                ushort blockId = world.GetBlock(sample);
                if (blockId == 0)
                {
                    if (enteredSolid)
                        break;
                    continue;
                }

                enteredSolid = true;
                if (blockId != BlockCopperOre && blockId != BlockTitaniumOre)
                    continue;

                Vector2Int blockPos = world.WorldToBlockPos(sample);
                if (blockPos == lastOreBlock)
                    continue;
                lastOreBlock = blockPos;

                LidarMarkKind oreKind;
                Color oreColor;
                if (blockId == BlockCopperOre)
                {
                    oreKind = LidarMarkKind.OreCopper;
                    oreColor = (_copperColorPhase++ & 1) == 0
                        ? LidarSettings.OreCopperWarmColor
                        : LidarSettings.OreCopperPatinaColor;
                }
                else
                {
                    oreKind = LidarMarkKind.OreTitanium;
                    oreColor = LidarSettings.OreTitaniumColor;
                }

                LidarWaveQueue.Enqueue(
                    sample, oreColor, oreKind, hitDist + depth,
                    sizeMult: 0.9f, isTransient: false, lifetime: 0f,
                    isWater: false, audioKind: oreKind, playAudio: false,
                    isOdradek: caps.IsWornOdradek);
                found++;
            }
        }

        private static void TryEmitRicochet(
            Body body,
            Vector2 point,
            Vector2 normal,
            Vector2 dir,
            Collider2D collider,
            bool isSolid,
            float hitDist,
            bool withBeam,
            float beamBrightness,
            LidarCapabilities caps)
        {
            if (!IsReflectiveSurface(point, normal, collider, isSolid))
                return;

            Vector2 reflected = Vector2.Reflect(dir, normal).normalized;
            Vector2 bounceOrigin = point + normal * 0.08f;
            float bounceAngle = Mathf.Atan2(reflected.y, reflected.x) * Mathf.Rad2Deg;

            if (!CastRay(
                    body, bounceOrigin, bounceAngle, LidarSettings.RicochetRange,
                    out Vector2 bouncePoint, out _, out Collider2D bounceCollider, out _, out _))
            {
                return;
            }

            float d2 = Vector2.Distance(bounceOrigin, bouncePoint);
            LidarMarkKind bounceKind = Classify(bounceCollider);
            Color bounceColor = ScaleBrightness(ResolveColor(bounceKind, caps), 0.65f);

            LidarWaveQueue.Enqueue(
                bouncePoint, bounceColor, bounceKind, hitDist + d2,
                sizeMult: 0.9f, isTransient: false, lifetime: 0f,
                isWater: false, audioKind: bounceKind, playAudio: false,
                isOdradek: caps.IsWornOdradek);

            if (withBeam)
                LidarBeams.Add(bounceOrigin, bouncePoint, ScaleBrightness(bounceColor, 0.55f * beamBrightness));
        }

        private static bool IsReflectiveSurface(Vector2 point, Vector2 normal, Collider2D collider, bool isSolid)
        {
            if (collider != null && collider.transform.GetComponentInParent<CosmeticDoor>() != null)
                return true;

            if (!isSolid || WorldGeneration.world == null)
                return false;

            ushort blockId = WorldGeneration.world.GetBlock(point - normal * 0.35f);
            if (blockId == 0)
                return false;

            BlockInfo info = WorldGeneration.world.GetBlockInfo(blockId);
            return info != null && (info.metallic || info.slippery);
        }

        private static bool IsUnstableBlockAt(Vector2 point, Vector2 normal)
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null)
                return false;

            ushort blockId = world.GetBlock(point - normal * 0.35f);
            return blockId == BlockThinIce || blockId == BlockPowderSnow;
        }

        private static bool IsHazardBlockAt(Vector2 point, Vector2 normal)
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null)
                return false;

            ushort blockId = world.GetBlock(point - normal * 0.35f);
            if (blockId == 0)
                return false;

            BlockInfo info = world.GetBlockInfo(blockId);
            return info != null && (info.hot || info.toxicity > 0f);
        }

        private static LidarMarkKind ClassifyTerrainPassability(Vector2 point, Vector2 normal)
        {
            WorldGeneration world = WorldGeneration.world;
            if (world == null)
                return normal.y < 0.72f ? LidarMarkKind.TerrainCaution : LidarMarkKind.TerrainSafe;

            Vector2 sample = point - normal * 0.35f;
            Vector2Int surfaceBlock = world.WorldToBlockPos(sample);
            ushort blockId = world.GetBlock(surfaceBlock);
            BlockInfo info = blockId != 0 ? world.GetBlockInfo(blockId) : null;
            BlockDamage damage = world.GetBlockDamage(surfaceBlock);

            if (info != null && (info.hot || info.toxicity > 0f))
                return LidarMarkKind.TerrainDanger;

            int dropDepth = Mathf.Max(
                MeasureDropDepth(world, surfaceBlock, -1),
                MeasureDropDepth(world, surfaceBlock, 1));

            if (dropDepth >= 8)
                return LidarMarkKind.TerrainDanger;

            if (normal.y < 0.72f ||
                (info != null && info.slippery) ||
                damage != null ||
                blockId == BlockThinIce ||
                blockId == BlockPowderSnow ||
                dropDepth >= 4)
            {
                return LidarMarkKind.TerrainCaution;
            }

            return LidarMarkKind.TerrainSafe;
        }

        private static int MeasureDropDepth(WorldGeneration world, Vector2Int surfaceBlock, int dx)
        {
            int adjacentX = surfaceBlock.x + dx;
            if (world.GetBlock(new Vector2Int(adjacentX, surfaceBlock.y)) != 0)
                return 0;

            const int maxDropProbe = 10;
            int depth = 0;
            for (int dy = 0; dy < maxDropProbe; dy++)
            {
                if (world.GetBlock(new Vector2Int(adjacentX, surfaceBlock.y - dy)) != 0)
                    break;
                depth++;
            }

            return depth;
        }

        private static void EmitPulseWallBoundary(
            WorldGeneration world,
            Vector2 pos,
            Vector2 dir,
            float dist,
            int wallCrossings,
            int rayIndex,
            int behindStride,
            LidarCapabilities caps)
        {
            bool behindWall = wallCrossings >= 1;
            if (behindWall && rayIndex % behindStride != 0)
                return;

            LidarMarkKind visualKind = LidarMarkKind.Wall;
            LidarMarkKind audioKind = LidarMarkKind.Wall;
            if (!behindWall)
            {
                if (IsHazardBlockAt(pos, -dir))
                    audioKind = LidarMarkKind.Trap;

                if (IsUnstableBlockAt(pos, -dir))
                    visualKind = LidarMarkKind.SpecialBlock;
                else if (caps.HasTerrainModule && dir.y < -0.25f && world.GetBlock(pos + Vector2.up * 0.4f) == 0)
                    visualKind = ClassifyTerrainPassability(pos, Vector2.up);
            }

            Color color = ResolveColor(visualKind, caps);
            if (behindWall)
                color = ScaleBrightness(color, 0.55f);

            float sizeMult = behindWall ? 0.65f : 1f;
            LidarWaveQueue.Enqueue(
                pos, color, visualKind, dist, sizeMult,
                isTransient: false, lifetime: 0f, isWater: false,
                audioKind: audioKind, playAudio: !behindWall,
                isOdradek: caps.IsWornOdradek);
        }

        private static void EmitPulseColliderHits(
            Body body,
            float stepDist,
            int hitCount,
            ref int hitIdx,
            int wallCrossings,
            int rayIndex,
            int behindStride,
            LidarCapabilities caps)
        {
            while (hitIdx < hitCount && HitBuffer[hitIdx].distance <= stepDist)
            {
                RaycastHit2D hit = HitBuffer[hitIdx++];
                Collider2D col = hit.collider;
                if (col == null || IsBodyCollider(body, col))
                    continue;

                LidarMarkKind kind = Classify(col);
                if (kind == LidarMarkKind.Wall)
                    continue;

                bool behindWall = wallCrossings >= 1;
                if (behindWall && rayIndex % behindStride != 0)
                    continue;

                Color color = ResolveColor(kind, caps);
                if (behindWall)
                    color = ScaleBrightness(color, 0.55f);

                float sizeMult = behindWall ? 0.65f : 1f;
                LidarWaveQueue.Enqueue(
                    hit.point, color, kind, hit.distance, sizeMult,
                    isTransient: false, lifetime: 0f, isWater: false,
                    audioKind: kind, playAudio: !behindWall,
                    isOdradek: caps.IsWornOdradek);
            }
        }

        private static LidarMarkKind Classify(Collider2D collider)
        {
            if (IsTrapCollider(collider))
                return LidarMarkKind.Trap;

            if (IsEnemyCollider(collider))
                return LidarMarkKind.Enemy;

            if (IsSpecialBlockCollider(collider))
                return LidarMarkKind.SpecialBlock;

            Transform transform = collider.transform;
            if (transform.GetComponentInParent<Item>() != null ||
                transform.GetComponentInParent<Container>() != null ||
                transform.GetComponentInParent<Openable>() != null ||
                transform.GetComponentInParent<DamagingCrate>() != null)
            {
                return LidarMarkKind.Loot;
            }

            BuildingEntity building = transform.GetComponentInParent<BuildingEntity>();
            if (IsPlant(transform, building))
                return LidarMarkKind.Plant;

            return LidarMarkKind.Wall;
        }

        private static bool IsPlant(Transform transform, BuildingEntity building)
        {
            if (transform.GetComponentInParent<BushCol>() != null ||
                transform.GetComponentInParent<CactusScript>() != null ||
                transform.GetComponentInParent<GeigeFruitScript>() != null ||
                transform.GetComponentInParent<LeadbushScript>() != null ||
                transform.GetComponentInParent<BananaPlantSlip>() != null ||
                transform.GetComponentInParent<PusSackScript>() != null)
            {
                return true;
            }

            string objectName = building != null ? building.name : transform.root.name;
            objectName = objectName.ToLowerInvariant();
            return objectName.Contains("plant") ||
                   objectName.Contains("bush") ||
                   objectName.Contains("tree") ||
                   objectName.Contains("shroom") ||
                   objectName.Contains("cactus") ||
                   objectName.Contains("banana") ||
                   objectName.Contains("geige") ||
                   objectName.Contains("grabber");
        }

        private static bool TryFindWaterSurface(Vector2 origin, float angleDegrees, float maxDistance, out Vector2 waterPoint)
        {
            waterPoint = Vector2.zero;
            FluidManager fluids = FluidManager.main;
            if (fluids == null || fluids.fluid == null || WorldGeneration.world == null || maxDistance <= 0.25f)
                return false;

            float radians = angleDegrees * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            const float step = 0.25f;

            bool wasInLiquid = fluids.GetLiquid(origin) > 0;
            for (float d = step; d <= maxDistance; d += step)
            {
                Vector2 sample = origin + direction * d;
                bool inLiquid = fluids.GetLiquid(sample) > 0;
                if (inLiquid && !wasInLiquid)
                {
                    waterPoint = sample;
                    return true;
                }
                wasInLiquid = inLiquid;
            }

            return false;
        }

        private static Color ResolveColor(LidarMarkKind kind, LidarCapabilities caps)
        {
            if (!caps.HasColorClassification)
                return LidarSettings.MonoColor;
            return ColorFor(kind);
        }

        private static Color ScaleBrightness(Color color, float factor)
        {
            return new Color(color.r * factor, color.g * factor, color.b * factor, color.a);
        }

        private static Color ColorFor(LidarMarkKind kind)
        {
            switch (kind)
            {
                case LidarMarkKind.Enemy:
                    return LidarSettings.EnemyColor;
                case LidarMarkKind.Loot:
                    return LidarSettings.LootColor;
                case LidarMarkKind.Plant:
                    return LidarSettings.PlantColor;
                case LidarMarkKind.Water:
                    return LidarSettings.WaterColor;
                case LidarMarkKind.Trap:
                    return LidarSettings.TrapColor;
                case LidarMarkKind.Background:
                    return LidarSettings.BackgroundColor;
                case LidarMarkKind.Dust:
                    return LidarSettings.DustColor;
                case LidarMarkKind.TerrainSafe:
                    return LidarSettings.TerrainSafeColor;
                case LidarMarkKind.TerrainCaution:
                    return LidarSettings.TerrainCautionColor;
                case LidarMarkKind.TerrainDanger:
                    return LidarSettings.TerrainDangerColor;
                case LidarMarkKind.Tracker:
                    return LidarSettings.TrackerColor;
                case LidarMarkKind.OreCopper:
                    return LidarSettings.OreCopperWarmColor;
                case LidarMarkKind.OreTitanium:
                    return LidarSettings.OreTitaniumColor;
                case LidarMarkKind.SpecialBlock:
                    return LidarSettings.TerrainCautionColor;
                default:
                    return LidarSettings.WallColor;
            }
        }
    }
}
