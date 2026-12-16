using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Gradual 360-degree pulse scan. Starting at the player's cursor direction, two ray fronts
    /// expand in opposite directions and meet behind the player after
    /// <see cref="LidarSettings.PulseDuration"/> seconds, accompanied by an expanding wave ring
    /// synchronized with <see cref="LidarSettings.WaveSpeed"/> and global capacitor cooldown audio.
    /// </summary>
    public static class LidarSweep
    {
        private const float RingEmitInterval = 0.05f;
        private const int RingSegments = 40;

        private static bool _active;
        private static Body _body;
        private static LidarCapabilities _caps;
        private static Vector2 _origin;
        private static float _baseAngle;
        private static float _elapsed;
        private static float _duration;
        private static float _covered;
        private static float _rayStep;
        private static int _emitted;
        private static int _raysThisFrame;

        private static bool _ringActive;
        private static Vector2 _ringOrigin;
        private static float _ringElapsed;
        private static float _nextRingEmitTime;

        private static float _cooldownStart;
        private static float _cooldownUntil;
        private static bool _readyNotified = true;

        /// <summary>True while a sweep is running.</summary>
        public static bool Active => _active;

        /// <summary>0..1 progress of the running sweep.</summary>
        public static float Progress => _active && _duration > 0f ? Mathf.Clamp01(_elapsed / _duration) : 0f;

        /// <summary>Number of rays fired since the sweep started.</summary>
        public static int EmittedRays => _emitted;

        /// <summary>Seconds remaining on the global 360-degree pulse cooldown.</summary>
        public static float CooldownRemaining => Mathf.Max(0f, _cooldownUntil - Time.unscaledTime);

        /// <summary>
        /// Gameplay entry point (MMB): verifies Pulse Scan Chip, global cooldown, and battery charge
        /// before launching the 360-degree pulse sweep.
        /// </summary>
        public static bool TryStart(Body body)
        {
            if (body == null)
                return false;

            LidarCapabilities caps = LidarCapabilities.Resolve(body);
            if (!caps.IsValid || !caps.HasPulseModule)
            {
                LidarAudio.PlayPulseMisfire();
                LidarOverlay.ShowHint("Requires Pulse Scan Chip");
                return false;
            }

            if (_active || Time.unscaledTime < _cooldownUntil)
            {
                LidarAudio.PlayPulseMisfire();
                return false;
            }

            if (!LidarPower.TryConsumePulseCharge(caps.ScannerItem))
            {
                LidarAudio.PlayLowBattery();
                LidarOverlay.ShowHint("Insufficient charge for 360° pulse");
                return false;
            }

            Vector2 origin = ResolveOrigin(body, caps);
            float baseAngle = ResolveLookAngle(body);
            if (!StartInternal(body, origin, baseAngle, caps))
                return false;

            float cooldown = Mathf.Max(LidarSettings.MinPulseCooldown, LidarSettings.PulseCooldown);
            _cooldownStart = Time.unscaledTime;
            _cooldownUntil = _cooldownStart + cooldown;
            _readyNotified = cooldown <= 0f;
            return true;
        }

        /// <summary>Diagnostic/overlay overload: starts a sweep from the player toward the cursor.</summary>
        public static bool Start(Body body)
        {
            if (body == null)
                return false;

            LidarCapabilities caps = ResolveDiagnosticCaps(body);
            Vector2 origin = ResolveOrigin(body, caps);
            float baseAngle = ResolveLookAngle(body);
            return StartInternal(body, origin, baseAngle, caps);
        }

        /// <summary>Diagnostic/overlay overload: starts a sweep with an explicit origin and direction (degrees).</summary>
        public static bool Start(Body body, Vector2 origin, float baseAngle)
        {
            if (body == null)
                return false;

            LidarCapabilities caps = ResolveDiagnosticCaps(body);
            return StartInternal(body, origin, baseAngle, caps);
        }

        /// <summary>Advances the sweep fronts, expanding ring, and capacitor cooldown audio.</summary>
        public static void Tick(float deltaTime)
        {
            TickCooldownAudio();
            TickWaveRing(deltaTime);

            if (!_active)
                return;

            if (_body == null)
            {
                _active = false;
                return;
            }

            UpdateOrigin();

            _elapsed += Mathf.Max(0f, deltaTime);
            float progress = _duration > 0f ? Mathf.Clamp01(_elapsed / _duration) : 1f;
            float target = progress * 180f;

            _raysThisFrame = 0;
            EmitBand(target);

            if (_raysThisFrame > 0)
                LidarAudio.PlaySweepPing(progress, _raysThisFrame);

            if (progress >= 1f)
            {
                _active = false;
                LidarAudio.PlaySweepComplete();
            }
        }

        public static void Cancel()
        {
            _active = false;
            _ringActive = false;
        }

        private static bool StartInternal(Body body, Vector2 origin, float baseAngle, LidarCapabilities caps)
        {
            _body = body;
            _caps = caps;
            _origin = origin;
            _baseAngle = baseAngle;
            _elapsed = 0f;
            _duration = Mathf.Max(LidarSettings.MinPulseDuration, LidarSettings.PulseDuration);
            _rayStep = Mathf.Clamp(LidarSettings.RayStep, LidarSettings.MinRayStep, LidarSettings.MaxRayStep);
            _covered = 0f;
            _emitted = 0;
            _raysThisFrame = 0;
            _active = true;

            _ringActive = true;
            _ringOrigin = origin;
            _ringElapsed = 0f;
            _nextRingEmitTime = 0f;

            // Anchor ray lands immediately on the cursor direction.
            LidarScannerService.ScanPulseRay(body, _origin, _baseAngle, _emitted, _caps);
            _emitted++;

            LidarBeams.AddRing(_ringOrigin, 0.4f, LidarSettings.MonoColor, RingSegments);
            LidarAudio.PlaySweepStart();
            return true;
        }

        private static void TickCooldownAudio()
        {
            if (_readyNotified)
                return;

            float now = Time.unscaledTime;
            if (now < _cooldownUntil)
            {
                float duration = Mathf.Max(0.01f, _cooldownUntil - _cooldownStart);
                float progress = Mathf.Clamp01((now - _cooldownStart) / duration);
                LidarAudio.TickCapacitorCharge(progress);
                return;
            }

            _readyNotified = true;
            LidarAudio.PlayPulseReady();
        }

        private static void TickWaveRing(float deltaTime)
        {
            if (!_ringActive)
                return;

            _ringElapsed += Mathf.Max(0f, deltaTime);
            float waveSpeed = Mathf.Max(1f, LidarSettings.WaveSpeed);
            float maxRadius = Mathf.Clamp(LidarSettings.PulseAirRange, LidarSettings.MinPulseAirRange, LidarSettings.MaxPulseAirRange);
            float radius = _ringElapsed * waveSpeed;

            if (radius >= maxRadius)
            {
                _ringActive = false;
                return;
            }

            if (Time.time < _nextRingEmitTime)
                return;

            _nextRingEmitTime = Time.time + RingEmitInterval;
            float fade = 1f - Mathf.Clamp01(radius / maxRadius);
            Color ringColor = LidarSettings.MonoColor;
            ringColor.a = Mathf.Clamp01(0.25f + 0.65f * fade);
            LidarBeams.AddRing(_ringOrigin, radius, ringColor, RingSegments);
        }

        private static void UpdateOrigin()
        {
            if (_body == null)
                return;

            _origin = ResolveOrigin(_body, _caps);
        }

        private static Vector2 ResolveOrigin(Body body, LidarCapabilities caps)
        {
            if (caps.ScannerItem != null)
                return caps.ScannerItem.transform.position;

            Item handItem = body.GetItem(body.handSlot);
            return handItem != null ? (Vector2)handItem.transform.position : (Vector2)body.transform.position;
        }

        private static float ResolveLookAngle(Body body)
        {
            Vector2 bodyPosition = body.transform.position;
            Vector2 direction = (Vector2)body.targetLookPos - bodyPosition;
            if (direction.sqrMagnitude < 0.0001f)
                direction = body.transform.right;
            direction.Normalize();
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }

        private static LidarCapabilities ResolveDiagnosticCaps(Body body)
        {
            LidarCapabilities caps = LidarCapabilities.Resolve(body);
            if (caps.IsValid)
                return caps;

            return new LidarCapabilities
            {
                Tier = LidarTier.Upgraded,
                HasColorClassification = true,
                HasPulseModule = true,
                HasCharge = true,
                ChargeFraction = 1f
            };
        }

        private static void EmitBand(float targetOffset)
        {
            float band = targetOffset - _covered;
            if (band > 0f)
            {
                int steps = Mathf.Max(1, Mathf.CeilToInt(band / _rayStep));
                for (int i = 0; i < steps; i++)
                {
                    float offset = _covered + (i + 0.5f) * band / steps;
                    LidarScannerService.ScanPulseRay(_body, _origin, _baseAngle - offset, _emitted, _caps);
                    _emitted++;
                    LidarScannerService.ScanPulseRay(_body, _origin, _baseAngle + offset, _emitted, _caps);
                    _emitted++;
                    _raysThisFrame += 2;
                }
            }

            _covered = targetOffset;
        }
    }
}
