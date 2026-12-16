using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Procedural LiDAR sound effects using a 5-source 2D stereo pool (<c>spatialBlend = 0f</c>),
    /// pre-generated cached <see cref="AudioClip"/>s (no per-call allocations or native clip leaks),
    /// soft stereo panning, pitch micro-variation, and debounced ticks.
    /// </summary>
    public static class LidarAudio
    {
        private const int PoolSize = 5;
        private const float PoolVolume = 0.65f;
        private const float DefaultMaxPan = 0.6f;
        private const float BeaconMaxPan = 0.72f;
        private const float TrackerBeepMaxPan = 0.65f;
        private const float BeaconMinVolumeFloor = 0.28f;

        private const float BaseFrequency = 1200f;
        private const float PingDuration = 0.07f;
        private const float HumDuration = 0.15f;
        private const float GlobalTickDebounce = 0.020f;
        private const float SweepPingInterval = 0.10f;
        private const float MarkClickInterval = 0.035f;
        private const float OdradekTrapPingInterval = 0.09f;
        private const float CapacitorTickInterval = 0.22f;
        private const float TrackerLockInterval = 0.85f;
        private const int SweepPingBuckets = 8;
        private const int CapacitorBuckets = 8;

        private enum AudioCurve { Linear, EaseOut, Sine }

        private static GameObject _host;
        private static AudioSource[] _pool;
        private static int _poolIndex;

        private static float _nextFrequentTickTime;
        private static float _nextFanHumTime;
        private static float _nextSweepPingTime;
        private static float _nextMarkClickTime;
        private static float _nextOdradekTrapTime;
        private static float _nextDensityTickTime;
        private static float _nextCapacitorTickTime;
        private static float _nextTrackerLockTime;
        private static float _nextTrackerBeepTime;

        private static AudioClip[] _sweepPings;
        private static AudioClip[] _capacitorTicks;
        private static AudioClip _fanHum;
        private static AudioClip _markWall;
        private static AudioClip _markLoot;
        private static AudioClip _markPlant;
        private static AudioClip _markEnemy;
        private static AudioClip _markWater;
        private static AudioClip _markTrap;
        private static AudioClip _overlayOpen;
        private static AudioClip _overlayClose;
        private static AudioClip _densityUp;
        private static AudioClip _densityDown;
        private static AudioClip _sweepStart;
        private static AudioClip _sweepComplete;
        private static AudioClip _clearClip;
        private static AudioClip _pulseReady;
        private static AudioClip _pulseMisfire;
        private static AudioClip _lowBattery;
        private static AudioClip _odradekLowWarn;
        private static AudioClip _emergencyBeacon;
        private static AudioClip _trackerLock;
        private static AudioClip _trackerBeep;

        public static void Ensure()
        {
            if (_host != null && _pool != null && _pool.Length == PoolSize && _pool[0] != null)
                return;

            _host = new GameObject("CU_LiDAR_Blackout_LidarAudio");
            Object.DontDestroyOnLoad(_host);
            _host.hideFlags = HideFlags.HideAndDontSave;

            _pool = new AudioSource[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                AudioSource src = _host.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                src.volume = PoolVolume;
                src.priority = 128;
                _pool[i] = src;
            }

            _poolIndex = 0;
            if (_sweepPings == null)
                BuildClipCache();
        }

        /// <summary>
        /// Maps a world X coordinate relative to the active camera into soft stereo pan
        /// within [-maxPan, +maxPan] (default +/-0.6f).
        /// </summary>
        public static float ComputeWorldPan(Vector2 worldPos, float maxPan = DefaultMaxPan)
        {
            if (!TryGetListenerOrigin(out Vector2 camPos, out float orthoHalfWidth))
                return 0f;

            float normX = Mathf.Clamp((worldPos.x - camPos.x) / Mathf.Max(6f, orthoHalfWidth), -1f, 1f);
            return normX * Mathf.Clamp01(maxPan);
        }

        /// <summary>
        /// Maps the current cursor screen X position into soft stereo pan within [-maxPan, +maxPan].
        /// </summary>
        public static float ComputeCursorPan(float maxPan = DefaultMaxPan)
        {
            if (Screen.width <= 0)
                return 0f;

            float normX = Mathf.Clamp((Input.mousePosition.x / Screen.width) * 2f - 1f, -1f, 1f);
            return normX * Mathf.Clamp01(maxPan);
        }

        /// <summary>
        /// Computes gentle linear distance attenuation in [minFloor, 1f] relative to the active camera.
        /// </summary>
        public static float ComputeDistanceAttenuation(Vector2 worldPos, float maxDist, float minFloor)
        {
            float floor = Mathf.Clamp01(minFloor);
            if (maxDist <= 0.001f || !TryGetListenerOrigin(out Vector2 camPos, out _))
                return 1f;

            float dist = Vector2.Distance(worldPos, camPos);
            float t = Mathf.Clamp01(dist / maxDist);
            return Mathf.Lerp(1f, floor, t);
        }

        /// <summary>Plays a short rising ping during a 360-degree sweep.</summary>
        public static void PlaySweepPing(float progress, int raysThisFrame)
        {
            Ensure();
            if (raysThisFrame <= 0 || _sweepPings == null)
                return;

            float now = Time.unscaledTime;
            if (now < _nextSweepPingTime)
                return;
            _nextSweepPingTime = now + SweepPingInterval;

            int bucket = Mathf.Clamp(Mathf.FloorToInt(progress * SweepPingBuckets), 0, SweepPingBuckets - 1);
            float volume = 0.25f * (0.5f + Mathf.Clamp01(progress) * 0.5f);
            PlayPooled(_sweepPings[bucket], volume, 0f, Random.Range(0.98f, 1.02f));
        }

        /// <summary>Continuous soft hum while LMB fan scanning is active, softly panned toward cursor.</summary>
        public static void UpdateFanHum(bool fanActive)
        {
            Ensure();
            if (!fanActive)
            {
                _nextFanHumTime = 0f;
                return;
            }

            float now = Time.unscaledTime;
            if (_fanHum != null && now >= _nextFanHumTime)
            {
                _nextFanHumTime = now + HumDuration * 0.8f;
                PlayPooled(_fanHum, 0.12f, ComputeCursorPan(), 1f);
            }
        }

        /// <summary>Rate-limited click when a new mark is placed (backwards-compatible cursor-panned overload).</summary>
        public static void PlayMarkClick(LidarMarkKind kind)
        {
            Ensure();
            float now = Time.unscaledTime;
            if (now < _nextMarkClickTime || now < _nextFrequentTickTime)
                return;

            _nextMarkClickTime = now + MarkClickInterval;
            _nextFrequentTickTime = now + GlobalTickDebounce;

            AudioClip clip = ResolveMarkClip(kind);
            float volume = kind == LidarMarkKind.Trap ? 0.22f : 0.16f;
            PlayPooled(clip, volume, ComputeCursorPan(), Random.Range(0.98f, 1.02f));
        }

        /// <summary>
        /// Spatialized, debounced mark click. When <paramref name="isOdradek"/> is true, all normal
        /// surfaces remain completely silent and only traps emit a subtle metallic ping.
        /// </summary>
        public static void PlayMarkClick(LidarMarkKind kind, Vector2 worldPos, bool isOdradek = false)
        {
            Ensure();
            float now = Time.unscaledTime;

            if (isOdradek)
            {
                if (kind != LidarMarkKind.Trap && kind != LidarMarkKind.Enemy)
                    return;
                if (now < _nextOdradekTrapTime || now < _nextFrequentTickTime)
                    return;

                _nextOdradekTrapTime = now + OdradekTrapPingInterval;
                _nextFrequentTickTime = now + GlobalTickDebounce;

                AudioClip odradekClip = kind == LidarMarkKind.Enemy ? _markEnemy : _markTrap;
                float trapVol = 0.10f * ComputeDistanceAttenuation(worldPos, 35f, 0.70f);
                PlayPooled(odradekClip, trapVol, ComputeWorldPan(worldPos), Random.Range(0.98f, 1.02f));
                return;
            }

            if (now < _nextMarkClickTime || now < _nextFrequentTickTime)
                return;

            _nextMarkClickTime = now + MarkClickInterval;
            _nextFrequentTickTime = now + GlobalTickDebounce;

            AudioClip clip = ResolveMarkClip(kind);
            float baseVolume = kind == LidarMarkKind.Trap ? 0.22f : 0.16f;
            float volume = baseVolume * ComputeDistanceAttenuation(worldPos, 35f, 0.45f);
            PlayPooled(clip, volume, ComputeWorldPan(worldPos), Random.Range(0.98f, 1.02f));
        }

        /// <summary>Quiet rising capacitor charge-up ticks while the 360 pulse is on cooldown.</summary>
        public static void TickCapacitorCharge(float cooldownProgress)
        {
            Ensure();
            float now = Time.unscaledTime;
            if (_capacitorTicks == null || now < _nextCapacitorTickTime)
                return;

            _nextCapacitorTickTime = now + CapacitorTickInterval;
            float clamped = Mathf.Clamp01(cooldownProgress);
            int bucket = Mathf.Clamp(Mathf.FloorToInt(clamped * CapacitorBuckets), 0, CapacitorBuckets - 1);
            PlayPooled(_capacitorTicks[bucket], 0.08f, 0f, Random.Range(0.98f, 1.02f));
        }

        /// <summary>Crisp relay click and confirmation ping when the 360 pulse capacitor finishes charging.</summary>
        public static void PlayPulseReady()
        {
            Ensure();
            PlayPooled(_pulseReady, 0.28f, 0f, 1f);
        }

        /// <summary>Dry hollow mechanical click when the 360 pulse cannot fire (missing chip or on cooldown).</summary>
        public static void PlayPulseMisfire()
        {
            Ensure();
            PlayPooled(_pulseMisfire, 0.28f, 0f, Random.Range(0.99f, 1.01f));
        }

        /// <summary>Short double dead-battery click when charge is insufficient.</summary>
        public static void PlayLowBattery()
        {
            Ensure();
            PlayPooled(_lowBattery, 0.26f, 0f, 1f);
        }

        /// <summary>Crisp short double beep-beep when the worn Odradek drops below 20% charge.</summary>
        public static void PlayOdradekLowWarn()
        {
            Ensure();
            PlayPooled(_odradekLowWarn, 0.28f, 0f, 1f);
        }

        /// <summary>Soft distant sonar ping emitted by a dropped scanner beacon (centered fallback).</summary>
        public static void PlayEmergencyBeacon()
        {
            Ensure();
            PlayPooled(_emergencyBeacon, BeaconMinVolumeFloor, 0f, 1f);
        }

        /// <summary>
        /// Directional sonar ping emitted by a dropped scanner at <paramref name="worldPos"/>.
        /// Keeps an audible floor (&gt;= 0.28) regardless of distance so a lost scanner can always be located.
        /// </summary>
        public static void PlayEmergencyBeacon(Vector2 worldPos)
        {
            Ensure();
            float atten = ComputeDistanceAttenuation(worldPos, 32f, 0.56f);
            float volume = Mathf.Max(BeaconMinVolumeFloor, 0.50f * atten);
            float pan = ComputeWorldPan(worldPos, BeaconMaxPan);
            PlayPooled(_emergencyBeacon, volume, pan, 1f);
        }

        /// <summary>Subtle rate-limited ISAC-style double blip when the Threat Tracker detects threats.</summary>
        public static void PlayTrackerLock()
        {
            Ensure();
            float now = Time.unscaledTime;
            if (_trackerLock == null || now < _nextTrackerLockTime)
                return;

            _nextTrackerLockTime = now + TrackerLockInterval;
            PlayPooled(_trackerLock, 0.14f, 0f, 1f);
        }

        /// <summary>
        /// Proximity-scaled threat tracker ping panned toward <paramref name="threatPos"/>.
        /// Pitch and volume scale smoothly with <paramref name="proximity01"/> in [0, 1].
        /// </summary>
        public static void PlayTrackerBeep(Vector2 threatPos, float proximity01)
        {
            Ensure();
            float now = Time.unscaledTime;
            if (_trackerBeep == null || now < _nextTrackerBeepTime)
                return;

            _nextTrackerBeepTime = now + GlobalTickDebounce;
            float clamped = Mathf.Clamp01(proximity01);
            float pitch = 0.95f + clamped * 0.35f;
            float volume = 0.14f + clamped * 0.16f;
            float pan = ComputeWorldPan(threatPos, TrackerBeepMaxPan);
            PlayPooled(_trackerBeep, volume, pan, pitch);
        }

        public static void PlayOverlayToggle(bool opening)
        {
            Ensure();
            AudioClip clip = opening ? _overlayOpen : _overlayClose;
            PlayPooled(clip, 0.2f, 0f, Random.Range(0.99f, 1.01f));
        }

        public static void PlayDensityTick(bool denser)
        {
            Ensure();
            float now = Time.unscaledTime;
            if (now < _nextDensityTickTime || now < _nextFrequentTickTime)
                return;

            _nextDensityTickTime = now + GlobalTickDebounce;
            _nextFrequentTickTime = now + GlobalTickDebounce;

            AudioClip clip = denser ? _densityUp : _densityDown;
            PlayPooled(clip, 0.15f, ComputeCursorPan(), Random.Range(0.98f, 1.02f));
        }

        public static void PlaySweepStart()
        {
            Ensure();
            PlayPooled(_sweepStart, 0.35f, 0f, 1f);
        }

        public static void PlaySweepComplete()
        {
            Ensure();
            PlayPooled(_sweepComplete, 0.3f, 0f, 1f);
        }

        public static void PlayClear()
        {
            Ensure();
            PlayPooled(_clearClip, 0.25f, 0f, Random.Range(0.99f, 1.01f));
        }

        private static void PlayPooled(AudioClip clip, float volume, float panStereo, float pitch)
        {
            if (clip == null || _pool == null || _pool.Length == 0 || volume <= 0f)
                return;

            AudioSource src = _pool[_poolIndex];
            _poolIndex = (_poolIndex + 1) % _pool.Length;
            if (src == null)
                return;

            src.panStereo = Mathf.Clamp(panStereo, -1f, 1f);
            src.pitch = Mathf.Clamp(pitch, 0.25f, 3f);
            src.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private static bool TryGetListenerOrigin(out Vector2 camPos, out float orthoHalfWidth)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                camPos = cam.transform.position;
                float halfHeight = cam.orthographic ? cam.orthographicSize : 6f;
                float aspect = cam.aspect > 0.01f ? cam.aspect : (16f / 9f);
                orthoHalfWidth = Mathf.Max(6f, halfHeight * aspect);
                return true;
            }

            if (PlayerCamera.main != null)
            {
                camPos = PlayerCamera.main.transform.position;
                orthoHalfWidth = 10f;
                return true;
            }

            camPos = Vector2.zero;
            orthoHalfWidth = 10f;
            return false;
        }

        private static AudioClip ResolveMarkClip(LidarMarkKind kind)
        {
            return kind switch
            {
                LidarMarkKind.Trap => _markTrap,
                LidarMarkKind.Enemy => _markEnemy,
                LidarMarkKind.Loot => _markLoot,
                LidarMarkKind.Plant => _markPlant,
                LidarMarkKind.Water => _markWater,
                _ => _markWall
            };
        }

        private static void BuildClipCache()
        {
            BuildBucketClips();
            BuildMarkClips();
            BuildSystemClips();
        }

        private static void BuildBucketClips()
        {
            _sweepPings = new AudioClip[SweepPingBuckets];
            for (int i = 0; i < SweepPingBuckets; i++)
            {
                float progress = (float)i / (SweepPingBuckets - 1);
                float freq = BaseFrequency * (1f + progress * 0.8f);
                _sweepPings[i] = CreateToneClip($"LidarPing_{i}", freq, PingDuration, AudioCurve.EaseOut);
            }

            _capacitorTicks = new AudioClip[CapacitorBuckets];
            for (int i = 0; i < CapacitorBuckets; i++)
            {
                float progress = (float)i / (CapacitorBuckets - 1);
                float freq = Mathf.Lerp(520f, 1520f, progress);
                _capacitorTicks[i] = CreateToneClip($"LidarCapTick_{i}", freq, 0.045f, AudioCurve.Sine);
            }
        }

        private static void BuildMarkClips()
        {
            _fanHum = CreateToneClip("LidarFanHum", BaseFrequency * 0.6f, HumDuration, AudioCurve.Sine);
            _markWall = CreateToneClip("LidarMarkWall", BaseFrequency * 1.0f, 0.035f, AudioCurve.EaseOut);
            _markLoot = CreateToneClip("LidarMarkLoot", BaseFrequency * 1.2f, 0.035f, AudioCurve.EaseOut);
            _markPlant = CreateToneClip("LidarMarkPlant", BaseFrequency * 0.9f, 0.035f, AudioCurve.EaseOut);
            _markEnemy = CreateToneClip("LidarMarkEnemy", BaseFrequency * 1.5f, 0.04f, AudioCurve.EaseOut);
            _markWater = CreateSweepClip("LidarMarkWater", BaseFrequency * 0.75f, BaseFrequency * 0.55f, 0.045f);
            _markTrap = CreateMetallicRingClip("LidarMarkTrap", 2400f, 1900f, 0.075f);
        }

        private static void BuildSystemClips()
        {
            _overlayOpen = CreateSweepClip("LidarOverlayOpen", BaseFrequency * 0.8f, BaseFrequency * 1.3f, 0.14f);
            _overlayClose = CreateSweepClip("LidarOverlayClose", BaseFrequency * 1.3f, BaseFrequency * 0.8f, 0.14f);
            _densityUp = CreateToneClip("LidarDensityUp", BaseFrequency * 1.4f, 0.03f, AudioCurve.EaseOut);
            _densityDown = CreateToneClip("LidarDensityDown", BaseFrequency * 0.7f, 0.03f, AudioCurve.EaseOut);

            _sweepStart = CreateSweepClip("LidarSweepStart", BaseFrequency * 0.5f, BaseFrequency * 2.0f, 0.28f);
            _sweepComplete = CreateSweepClip("LidarSweepComplete", BaseFrequency * 2.0f, BaseFrequency * 0.5f, 0.36f);
            _clearClip = CreateSweepClip("LidarClear", BaseFrequency * 1.5f, BaseFrequency * 0.3f, 0.22f);

            _pulseReady = CreatePulseReadyClip();
            _pulseMisfire = CreatePulseMisfireClip();
            _lowBattery = CreateDoubleBlipClip("LidarLowBattery", 420f, 290f, 0.032f, 0.048f);
            _odradekLowWarn = CreateDoubleBlipClip("LidarOdradekLowWarn", 1320f, 1320f, 0.042f, 0.055f);
            _emergencyBeacon = CreateSweepClip("LidarEmergencyBeacon", 1040f, 970f, 0.24f);
            _trackerLock = CreateDoubleBlipClip("LidarTrackerLock", 1680f, 2140f, 0.028f, 0.036f);
            _trackerBeep = CreateToneClip("LidarTrackerBeep", 1480f, 0.052f, AudioCurve.EaseOut);
        }

        private static int SampleRate => AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 44100;

        private static AudioClip CreateToneClip(string name, float frequency, float duration, AudioCurve curve)
        {
            int sampleRate = SampleRate;
            int samples = Mathf.Max(64, Mathf.CeilToInt(sampleRate * duration));
            var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            var data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float timeSec = (float)i / sampleRate;
                float envelope = curve switch
                {
                    AudioCurve.EaseOut => 1f - u * u,
                    AudioCurve.Sine => Mathf.Sin(u * Mathf.PI),
                    _ => 1f - u
                };
                float phase = 2f * Mathf.PI * frequency * timeSec;
                data[i] = Mathf.Sin(phase) * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateSweepClip(string name, float startFreq, float endFreq, float duration)
        {
            int sampleRate = SampleRate;
            int samples = Mathf.Max(64, Mathf.CeilToInt(sampleRate * duration));
            var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            var data = new float[samples];

            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, u);
                float envelope = 1f - u * u;
                phase += 2f * Mathf.PI * freq / sampleRate;
                data[i] = Mathf.Sin(phase) * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateMetallicRingClip(string name, float startFreq, float endFreq, float duration)
        {
            int sampleRate = SampleRate;
            int samples = Mathf.Max(64, Mathf.CeilToInt(sampleRate * duration));
            var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            var data = new float[samples];

            float phase1 = 0f;
            float phase2 = 0f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, u);
                float envelope = Mathf.Pow(1f - u, 1.8f);
                phase1 += 2f * Mathf.PI * freq / sampleRate;
                phase2 += 2f * Mathf.PI * (freq * 1.498f) / sampleRate;
                data[i] = (0.7f * Mathf.Sin(phase1) + 0.3f * Mathf.Sin(phase2)) * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreatePulseReadyClip()
        {
            int sampleRate = SampleRate;
            const float duration = 0.14f;
            int samples = Mathf.Max(64, Mathf.CeilToInt(sampleRate * duration));
            var clip = AudioClip.Create("LidarPulseReady", samples, 1, sampleRate, false);
            var data = new float[samples];

            float clickEnd = 0.014f;
            float pingStart = 0.028f;
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                if (t < clickEnd)
                {
                    float u = t / clickEnd;
                    float env = 1f - u;
                    data[i] = Mathf.Sin(2f * Mathf.PI * 620f * t) * env * 0.85f;
                }
                else if (t >= pingStart)
                {
                    float u = (t - pingStart) / (duration - pingStart);
                    float env = (1f - u * u) * Mathf.Clamp01(u * 14f);
                    phase += 2f * Mathf.PI * Mathf.Lerp(1950f, 2250f, u) / sampleRate;
                    data[i] = Mathf.Sin(phase) * env;
                }
            }

            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreatePulseMisfireClip()
        {
            int sampleRate = SampleRate;
            const float duration = 0.052f;
            int samples = Mathf.Max(64, Mathf.CeilToInt(sampleRate * duration));
            var clip = AudioClip.Create("LidarPulseMisfire", samples, 1, sampleRate, false);
            var data = new float[samples];

            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float freq = Mathf.Lerp(340f, 165f, u);
                float env = Mathf.Pow(1f - u, 2.2f);
                phase += 2f * Mathf.PI * freq / sampleRate;
                float hollow = Mathf.Sin(phase) * 0.72f + Mathf.Sin(phase * 2.35f) * 0.28f;
                data[i] = hollow * env;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateDoubleBlipClip(
            string name, float freqA, float freqB, float blipDuration, float gapDuration)
        {
            int sampleRate = SampleRate;
            float totalDuration = blipDuration * 2f + gapDuration;
            int samples = Mathf.Max(64, Mathf.CeilToInt(sampleRate * totalDuration));
            var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            var data = new float[samples];

            float secondStart = blipDuration + gapDuration;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                if (t < blipDuration)
                {
                    float u = t / blipDuration;
                    float env = Mathf.Sin(u * Mathf.PI);
                    data[i] = Mathf.Sin(2f * Mathf.PI * freqA * t) * env;
                }
                else if (t >= secondStart)
                {
                    float u = (t - secondStart) / blipDuration;
                    float env = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI);
                    data[i] = Mathf.Sin(2f * Mathf.PI * freqB * (t - secondStart)) * env;
                }
            }

            clip.SetData(data, 0);
            return clip;
        }
    }
}
