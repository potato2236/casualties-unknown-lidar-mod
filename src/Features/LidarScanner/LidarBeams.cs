using System.Collections.Generic;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Short-lived laser beams drawn from the emitter to every scanned hit point (Scanner Sombre
    /// style). Beams live in one mesh, fade out over <see cref="LidarSettings.BeamLifetime"/> and
    /// are compacted as soon as they expire.
    /// </summary>
    public static class LidarBeams
    {
        private const int Capacity = 8192;

        private static readonly Vector2[] Origins = new Vector2[Capacity];
        private static readonly Vector2[] Ends = new Vector2[Capacity];
        private static readonly Color32[] Tints = new Color32[Capacity];
        private static readonly float[] SpawnTimes = new float[Capacity];

        private static readonly List<Vector3> Vertices = new List<Vector3>(Capacity * 4);
        private static readonly List<Color32> Colors = new List<Color32>(Capacity * 4);
        private static readonly List<int> Triangles = new List<int>(Capacity * 6);

        private static GameObject _root;
        private static Mesh _mesh;
        private static int _count;

        /// <summary>Number of beams that are still visible.</summary>
        public static int Count => _count;

        /// <summary>Adds a beam that reaches its expire time after <see cref="LidarSettings.BeamLifetime"/>.</summary>
        public static void Add(Vector2 origin, Vector2 end, Color color)
        {
            Vector2 delta = end - origin;
            if (delta.sqrMagnitude < 0.000001f)
                return;

            EnsureInitialized();

            if (_count >= Capacity)
            {
                Compact(Time.time);
                if (_count >= Capacity)
                    DropOldest();
            }

            Origins[_count] = origin;
            Ends[_count] = end;
            Tints[_count] = color;
            SpawnTimes[_count] = Time.time;
            _count++;
        }

        /// <summary>
        /// Adds a short-lived circular ring of thin beam segments (used by the 360-degree pulse
        /// wave front and the dropped emergency beacon).
        /// </summary>
        public static void AddRing(Vector2 center, float radius, Color color, int segments = 40)
        {
            if (radius <= 0.05f)
                return;

            int count = Mathf.Clamp(segments, 8, 128);
            float step = Mathf.PI * 2f / count;
            Vector2 prev = center + new Vector2(radius, 0f);
            for (int i = 1; i <= count; i++)
            {
                float angle = i * step;
                Vector2 next = center + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
                Add(prev, next, color);
                prev = next;
            }
        }

        public static void Clear()
        {
            _count = 0;
            if (_mesh != null)
                _mesh.Clear();
        }

        private static void EnsureInitialized()
        {
            if (_root != null)
                return;

            _root = new GameObject("CU_LiDAR_Blackout_LidarBeams");
            Object.DontDestroyOnLoad(_root);
            _root.hideFlags = HideFlags.HideAndDontSave;

            _mesh = new Mesh { name = "LidarBeamsMesh" };
            var filter = _root.AddComponent<MeshFilter>();
            filter.sharedMesh = _mesh;

            var renderer = _root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateMaterial();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = 31999;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            _root.AddComponent<LidarBeamsDriver>();
        }

        private static Material CreateMaterial()
        {
            Shader shader = Shader.Find("Legacy Shaders/Particles/Additive");
            if (shader == null)
                shader = Shader.Find("Particles/Additive");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Unlit/Transparent");

            var material = new Material(shader) { name = "LidarBeamMaterial" };
            material.mainTexture = Texture2D.whiteTexture;
            if (material.HasProperty("_TintColor"))
                material.SetColor("_TintColor", Color.white);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", Color.white);
            if (material.HasProperty("_ZWrite"))
                material.SetInt("_ZWrite", 0);
            material.renderQueue = 2999;
            return material;
        }

        /// <summary>Drops expired beams (in place) before new ones are stored.</summary>
        private static void Compact(float now)
        {
            float lifetime = Mathf.Max(0.05f, LidarSettings.BeamLifetime);
            int write = 0;
            for (int i = 0; i < _count; i++)
            {
                if (now - SpawnTimes[i] >= lifetime)
                    continue;
                if (write != i)
                {
                    Origins[write] = Origins[i];
                    Ends[write] = Ends[i];
                    Tints[write] = Tints[i];
                    SpawnTimes[write] = SpawnTimes[i];
                }
                write++;
            }
            _count = write;
        }

        private static void DropOldest()
        {
            for (int i = 1; i < _count; i++)
            {
                Origins[i - 1] = Origins[i];
                Ends[i - 1] = Ends[i];
                Tints[i - 1] = Tints[i];
                SpawnTimes[i - 1] = SpawnTimes[i];
            }
            _count--;
        }

        /// <summary>Rebuilds the beam mesh once per rendered frame while any beam is alive.</summary>
        internal static void Tick()
        {
            if (_mesh == null || _count == 0)
                return;

            float now = Time.time;
            float lifetime = Mathf.Max(0.05f, LidarSettings.BeamLifetime);
            float halfWidth = Mathf.Max(0.005f, LidarSettings.BeamWidth) * 0.5f;
            float intensity = Mathf.Clamp01(LidarSettings.BeamIntensity);
            float maxDistance = Mathf.Max(0.1f, LidarSettings.BeamMaxDistance);

            Vertices.Clear();
            Colors.Clear();
            Triangles.Clear();

            int write = 0;
            int vertex = 0;
            for (int i = 0; i < _count; i++)
            {
                float age = now - SpawnTimes[i];
                if (age >= lifetime)
                    continue;

                Vector2 origin = Origins[i];
                Vector2 end = Ends[i];
                if (write != i)
                {
                    Origins[write] = origin;
                    Ends[write] = end;
                    Tints[write] = Tints[i];
                    SpawnTimes[write] = SpawnTimes[i];
                }
                write++;

                float ageAlpha = 1f - age / lifetime;
                ageAlpha *= ageAlpha;

                Vector2 delta = end - origin;
                float length = delta.magnitude;
                if (length < 0.0001f)
                    continue;

                Vector2 dir = delta / length;
                float drawLength = Mathf.Min(length, maxDistance);
                Vector2 drawEnd = origin + dir * drawLength;

                // Fade along beam length: bright at emitter, smoothly fading to 0 by BeamMaxDistance.
                float endDistanceFactor = 1f - Mathf.Clamp01(drawLength / maxDistance);
                endDistanceFactor *= endDistanceFactor;

                Color32 baseTint = Tints[i];
                Color32 startTint = baseTint;
                startTint.a = (byte)(baseTint.a * ageAlpha * intensity);

                Color32 endTint = baseTint;
                endTint.a = (byte)(baseTint.a * ageAlpha * intensity * endDistanceFactor);

                Vector2 normal = new Vector2(-dir.y, dir.x);

                float startHalf = halfWidth;
                float endHalf = halfWidth * 0.35f;

                Vertices.Add(new Vector3(origin.x - normal.x * startHalf, origin.y - normal.y * startHalf, 0f));
                Vertices.Add(new Vector3(origin.x + normal.x * startHalf, origin.y + normal.y * startHalf, 0f));
                Vertices.Add(new Vector3(drawEnd.x + normal.x * endHalf, drawEnd.y + normal.y * endHalf, 0f));
                Vertices.Add(new Vector3(drawEnd.x - normal.x * endHalf, drawEnd.y - normal.y * endHalf, 0f));

                Colors.Add(startTint);
                Colors.Add(startTint);
                Colors.Add(endTint);
                Colors.Add(endTint);

                Triangles.Add(vertex);
                Triangles.Add(vertex + 1);
                Triangles.Add(vertex + 2);
                Triangles.Add(vertex);
                Triangles.Add(vertex + 2);
                Triangles.Add(vertex + 3);
                vertex += 4;
            }

            _count = write;

            _mesh.Clear();
            if (Vertices.Count == 0)
                return;

            _mesh.SetVertices(Vertices);
            _mesh.SetColors(Colors);
            _mesh.SetTriangles(Triangles, 0);
            _mesh.RecalculateBounds();
        }
    }

    /// <summary>Rebuilds the beam mesh at most once per rendered frame.</summary>
    internal sealed class LidarBeamsDriver : MonoBehaviour
    {
        private void LateUpdate()
        {
            LidarBeams.Tick();
        }
    }
}
