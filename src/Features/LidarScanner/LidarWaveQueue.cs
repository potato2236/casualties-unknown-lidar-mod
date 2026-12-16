using System.Collections.Generic;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Pending arrival queue for wave-speed LiDAR propagation. Marks are locked in world-space
    /// at raycast time with a tiny distance-scaled divergence jitter, then released into
    /// <see cref="LidarDots"/> once the simulated wave front reaches their distance.
    /// </summary>
    public static class LidarWaveQueue
    {
        private const int MaxPending = 6000;
        private const float DistanceJitterScale = 0.0035f;
        private const float PopMaxDistance = 30f;

        private struct PendingMark
        {
            public Vector2 Position;
            public Color Color;
            public LidarMarkKind Kind;
            public LidarMarkKind AudioKind;
            public float Distance;
            public float ReleaseTime;
            public float SizeMult;
            public float Lifetime;
            public bool IsTransient;
            public bool IsWater;
            public bool PlayAudio;
            public bool IsOdradek;
        }

        private static readonly List<PendingMark> Pending = new List<PendingMark>(512);

        /// <summary>Number of marks currently in flight waiting for wave arrival.</summary>
        public static int PendingCount => Pending.Count;

        /// <summary>Schedules a scanned mark for wave-delayed appearance.</summary>
        public static void Enqueue(
            Vector2 position,
            Color color,
            LidarMarkKind kind,
            float distance,
            float sizeMult = 1f,
            bool isTransient = false,
            float lifetime = 0f,
            bool isWater = false,
            LidarMarkKind audioKind = LidarMarkKind.Wall,
            bool playAudio = true,
            bool isOdradek = false)
        {
            float clampedDist = Mathf.Max(0f, distance);
            if (clampedDist > 0.01f)
                position += UnityEngine.Random.insideUnitCircle * (clampedDist * DistanceJitterScale);

            float waveSpeed = Mathf.Max(5f, LidarSettings.WaveSpeed);
            float delay = clampedDist / waveSpeed;

            var entry = new PendingMark
            {
                Position = position,
                Color = color,
                Kind = kind,
                AudioKind = audioKind,
                Distance = clampedDist,
                ReleaseTime = Time.time + delay,
                SizeMult = sizeMult,
                Lifetime = lifetime,
                IsTransient = isTransient,
                IsWater = isWater,
                PlayAudio = playAudio,
                IsOdradek = isOdradek
            };

            if (Pending.Count >= MaxPending)
            {
                // Overwrite oldest slot in O(1) to keep memory and tick time bounded.
                Pending[0] = entry;
                return;
            }

            Pending.Add(entry);
        }

        /// <summary>Releases all due marks into <see cref="LidarDots"/>.</summary>
        public static void Tick()
        {
            if (Pending.Count == 0)
                return;

            float now = Time.time;
            float maxPop = Mathf.Max(0.05f, LidarSettings.DotPopDuration);

            for (int i = Pending.Count - 1; i >= 0; i--)
            {
                PendingMark mark = Pending[i];
                if (now < mark.ReleaseTime)
                    continue;

                // Swap-remove for O(1) deletion.
                int last = Pending.Count - 1;
                if (i != last)
                    Pending[i] = Pending[last];
                Pending.RemoveAt(last);

                Release(mark, maxPop);
            }
        }

        /// <summary>Drops every in-flight mark immediately.</summary>
        public static void Clear()
        {
            Pending.Clear();
        }

        private static void Release(PendingMark mark, float maxPop)
        {
            if (mark.IsTransient)
            {
                float life = mark.Lifetime > 0f ? mark.Lifetime : 1.0f;
                LidarDots.AddTransient(
                    mark.Position,
                    mark.Color,
                    mark.Kind,
                    life,
                    mark.SizeMult,
                    mark.IsWater,
                    playAudio: false);
            }
            else
            {
                float popDuration = Mathf.Lerp(0.05f, maxPop, Mathf.Clamp01(mark.Distance / PopMaxDistance));
                LidarDots.Add(
                    mark.Position,
                    mark.Color,
                    mark.Kind,
                    mark.SizeMult,
                    popDuration,
                    mark.AudioKind,
                    playAudio: false);
            }

            if (mark.PlayAudio)
            {
                LidarMarkKind clickKind = mark.IsWater ? LidarMarkKind.Water : mark.AudioKind;
                LidarAudio.PlayMarkClick(clickKind, mark.Position, mark.IsOdradek);
            }
        }
    }
}
