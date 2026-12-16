using System.Collections.Generic;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Persistent world-space marks and short-lived transient marks (water ripples, airborne dust,
    /// threat tracker pings). All marks share a single mesh so the scanner never creates a
    /// GameObject per dot and old static marks are overwritten when memory is full.
    /// </summary>
    public static class LidarDots
    {
        private const string RootName = "CU_LiDAR_Blackout_LidarDots";
        private const int VertexLimit = 60000;
        private const int MaxCapacity = VertexLimit / 6;
        private const int MaxTransientDots = 1600;

        private struct TransientDot
        {
            public Vector3 Position;
            public Vector2 Velocity;
            public Color32 BaseColor;
            public LidarMarkKind Kind;
            public float Age;
            public float Lifetime;
            public float SizeMult;
            public float Phase;
            public bool IsWater;
        }

        private static readonly Dictionary<long, int> CellToSlot = new Dictionary<long, int>();
        private static readonly List<TransientDot> TransientDots = new List<TransientDot>(256);
        private static readonly List<Vector3> Vertices = new List<Vector3>(VertexLimit);
        private static readonly List<Color32> Colors = new List<Color32>(VertexLimit);
        private static readonly List<Vector2> Uvs = new List<Vector2>(VertexLimit);
        private static readonly List<int> Triangles = new List<int>(VertexLimit);

        private static GameObject _root;
        private static Mesh _mesh;
        private static int _capacity;
        private static Vector3[] _positions;
        private static Color32[] _slots;
        private static LidarMarkKind[] _kinds;
        private static long[] _cells;
        private static float[] _bornTimes;
        private static float[] _popDurations;
        private static float[] _sizeMults;
        private static int _count;
        private static int _next;
        private static bool _dirty;
        private static bool _hasAnimatingStatic;
        private static float _lastDotSize = -1f;

        /// <summary>Number of marks currently stored (static + transient marks).</summary>
        public static int Count => _count + TransientDots.Count;

        /// <summary>Forces a mesh rebuild on the next LateUpdate (e.g. after DotSize changes).</summary>
        public static void MarkDirty() => _dirty = true;

        /// <summary>Backwards-compatible 3-argument overload for adding a static mark.</summary>
        public static void Add(Vector2 position, Color color, LidarMarkKind kind)
        {
            Add(position, color, kind, 1f, 0.08f, kind, true);
        }

        /// <summary>Adds or updates a static mark in the ring buffer with pop-in animation.</summary>
        public static void Add(
            Vector2 position,
            Color color,
            LidarMarkKind kind,
            float sizeMult = 1f,
            float popDuration = 0.08f,
            LidarMarkKind audioKind = LidarMarkKind.Wall,
            bool playAudio = true)
        {
            EnsureInitialized();

            float cellSize = Mathf.Max(0.02f, LidarSettings.DedupeCell);
            long cell = CellKey(position, cellSize);
            bool isNew = false;
            int slot;

            if (CellToSlot.TryGetValue(cell, out int existing))
            {
                slot = existing;
            }
            else
            {
                isNew = true;
                slot = AllocateSlot(cell);
            }

            _positions[slot] = new Vector3(position.x, position.y, 0f);
            _slots[slot] = color;
            _kinds[slot] = kind;
            _bornTimes[slot] = Time.time;
            _popDurations[slot] = Mathf.Max(0.01f, popDuration);
            _sizeMults[slot] = Mathf.Max(0.1f, sizeMult);
            _hasAnimatingStatic = true;
            _dirty = true;

            if (isNew && playAudio)
                LidarAudio.PlayMarkClick(audioKind);
        }

        /// <summary>
        /// Adds a short-lived transient mark (water ripple, airborne dust speck, or threat tracker
        /// ping) that animates and fades out automatically.
        /// </summary>
        public static void AddTransient(
            Vector2 position,
            Color color,
            LidarMarkKind kind,
            float lifetime,
            float sizeMult = 1f,
            bool isWater = false,
            bool playAudio = false)
        {
            EnsureInitialized();

            if (TransientDots.Count >= MaxTransientDots)
                TransientDots.RemoveAt(0);

            Vector2 velocity = ComputeTransientVelocity(kind, isWater);
            TransientDots.Add(new TransientDot
            {
                Position = new Vector3(position.x, position.y, 0f),
                Velocity = velocity,
                BaseColor = color,
                Kind = kind,
                Age = 0f,
                Lifetime = Mathf.Max(0.05f, lifetime),
                SizeMult = Mathf.Max(0.1f, sizeMult),
                Phase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                IsWater = isWater
            });

            _dirty = true;
            if (playAudio)
                LidarAudio.PlayMarkClick(isWater ? LidarMarkKind.Water : kind);
        }

        /// <summary>
        /// Adds a transient water-surface mark that drifts/washes away and fades out over time,
        /// inspired by Scanner Sombre.
        /// </summary>
        public static void AddWater(Vector2 position, Color color)
        {
            AddTransient(
                position,
                color,
                LidarMarkKind.Water,
                UnityEngine.Random.Range(1.8f, 3.2f),
                1f,
                isWater: true,
                playAudio: true);
        }

        /// <summary>Diagnostic palette counts, e.g. <c>wall=120 loot=4 plant=6 enemy=2 water=0</c>.</summary>
        public static string GetPaletteSummary()
        {
            int wall = 0, loot = 0, plant = 0, enemy = 0, trap = 0;
            for (int i = 0; i < _count; i++)
            {
                int slot = _next - _count + i;
                slot %= _capacity;
                if (slot < 0)
                    slot += _capacity;

                switch (_kinds[slot])
                {
                    case LidarMarkKind.Loot:
                        loot++;
                        break;
                    case LidarMarkKind.Plant:
                        plant++;
                        break;
                    case LidarMarkKind.Enemy:
                        enemy++;
                        break;
                    case LidarMarkKind.Trap:
                        trap++;
                        break;
                    default:
                        wall++;
                        break;
                }
            }

            return $"wall={wall} loot={loot} plant={plant} enemy={enemy} trap={trap} water={TransientDots.Count}";
        }

        public static void Clear()
        {
            _count = 0;
            _next = 0;
            _hasAnimatingStatic = false;
            CellToSlot.Clear();
            TransientDots.Clear();
            LidarWaveQueue.Clear();
            _dirty = true;

            if (_mesh != null)
                _mesh.Clear();
        }

        private static int AllocateSlot(long cell)
        {
            int slot = _next;
            _next = (_next + 1) % _capacity;
            if (_count < _capacity)
            {
                _count++;
            }
            else
            {
                long oldCell = _cells[slot];
                if (CellToSlot.TryGetValue(oldCell, out int mapped) && mapped == slot)
                    CellToSlot.Remove(oldCell);
            }

            _cells[slot] = cell;
            CellToSlot[cell] = slot;
            return slot;
        }

        private static Vector2 ComputeTransientVelocity(LidarMarkKind kind, bool isWater)
        {
            if (isWater)
            {
                return new Vector2(
                    UnityEngine.Random.Range(-0.55f, 0.55f),
                    UnityEngine.Random.Range(-0.40f, -0.08f));
            }

            if (kind == LidarMarkKind.Dust)
            {
                return new Vector2(
                    UnityEngine.Random.Range(-0.12f, 0.12f),
                    UnityEngine.Random.Range(-0.24f, -0.06f));
            }

            return Vector2.zero;
        }

        private static void EnsureInitialized()
        {
            if (_root != null)
                return;

            _capacity = Mathf.Clamp(LidarSettings.MaxDots, 64, MaxCapacity);
            _positions = new Vector3[_capacity];
            _slots = new Color32[_capacity];
            _kinds = new LidarMarkKind[_capacity];
            _cells = new long[_capacity];
            _bornTimes = new float[_capacity];
            _popDurations = new float[_capacity];
            _sizeMults = new float[_capacity];

            _root = new GameObject(RootName);
            Object.DontDestroyOnLoad(_root);

            _mesh = new Mesh { name = "LidarDotsMesh" };
            var filter = _root.AddComponent<MeshFilter>();
            filter.sharedMesh = _mesh;

            var renderer = _root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateMaterial();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = 32000;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            _root.AddComponent<LidarDotsDriver>();
        }

        private static Material CreateMaterial()
        {
            var shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Unlit/Transparent");

            var material = new Material(shader) { name = "LidarDotMaterial" };
            material.mainTexture = CreateDotTexture();
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", Color.white);
            if (material.HasProperty("_RendererColor"))
                material.SetColor("_RendererColor", Color.white);
            if (material.HasProperty("_Flip"))
                material.SetVector("_Flip", new Vector4(1f, 1f, 1f, 1f));
            if (material.HasProperty("_ZWrite"))
                material.SetInt("_ZWrite", 0);
            material.renderQueue = 3000;
            return material;
        }

        private static Texture2D CreateDotTexture()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "LidarDotGlow",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color32[size * size];
            float radius = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - radius) / radius;
                    float dy = (y + 0.5f - radius) / radius;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - distance);
                    alpha *= alpha;
                    if (distance < 0.28f)
                        alpha = 1f;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        internal static void TickTransients(float dt)
        {
            if (TransientDots.Count == 0 || dt <= 0f)
                return;

            for (int i = TransientDots.Count - 1; i >= 0; i--)
            {
                TransientDot dot = TransientDots[i];
                dot.Age += dt;
                if (dot.Age >= dot.Lifetime)
                {
                    TransientDots.RemoveAt(i);
                    continue;
                }

                if (dot.IsWater)
                {
                    float wave = Mathf.Sin(dot.Age * 5f + dot.Phase) * 0.25f;
                    dot.Position.x += (dot.Velocity.x + wave) * dt;
                    dot.Position.y += dot.Velocity.y * dt;
                }
                else if (dot.Kind == LidarMarkKind.Dust)
                {
                    float sway = Mathf.Sin(dot.Age * 2.5f + dot.Phase) * 0.08f;
                    dot.Position.x += (dot.Velocity.x + sway) * dt;
                    dot.Position.y += dot.Velocity.y * dt;
                }

                TransientDots[i] = dot;
            }

            _dirty = true;
        }

        internal static void RebuildIfDirty()
        {
            if (_mesh == null)
                return;

            if (_hasAnimatingStatic || !Mathf.Approximately(_lastDotSize, LidarSettings.DotSize))
                _dirty = true;

            if (!_dirty)
                return;

            _dirty = false;
            _lastDotSize = LidarSettings.DotSize;
            Vertices.Clear();
            Colors.Clear();
            Uvs.Clear();
            Triangles.Clear();

            float baseHalf = Mathf.Max(0.01f, LidarSettings.DotSize) * 0.5f;
            float now = Time.time;
            int vertex = 0;

            _hasAnimatingStatic = AppendStaticQuads(baseHalf, now, ref vertex);
            AppendTransientQuads(baseHalf, ref vertex);

            _mesh.Clear();
            if (Vertices.Count == 0)
                return;

            _mesh.SetVertices(Vertices);
            _mesh.SetColors(Colors);
            _mesh.SetUVs(0, Uvs);
            _mesh.SetTriangles(Triangles, 0);
            _mesh.RecalculateBounds();
        }

        private static bool AppendStaticQuads(float baseHalf, float now, ref int vertex)
        {
            bool stillAnimating = false;

            for (int i = 0; i < _count; i++)
            {
                int slot = _next - _count + i;
                slot %= _capacity;
                if (slot < 0)
                    slot += _capacity;

                float popDur = _popDurations[slot];
                float age = now - _bornTimes[slot];
                float scale = 1f;
                Color32 color = _slots[slot];

                if (age < popDur)
                {
                    stillAnimating = true;
                    float t = Mathf.Clamp01(age / popDur);
                    float ease = 1f - (1f - t) * (1f - t);
                    scale = Mathf.Lerp(0.25f, 1f, ease);
                    color.a = (byte)(color.a * Mathf.Lerp(0.35f, 1f, ease));
                }

                float half = baseHalf * _sizeMults[slot] * scale;
                AppendQuad(_positions[slot], half, color, ref vertex);
            }

            return stillAnimating;
        }

        private static void AppendTransientQuads(float baseHalf, ref int vertex)
        {
            for (int i = 0; i < TransientDots.Count; i++)
            {
                if (vertex + 4 > VertexLimit)
                    break;

                TransientDot dot = TransientDots[i];
                float normAge = Mathf.Clamp01(dot.Age / dot.Lifetime);
                float fade = 1f - normAge;
                fade *= fade;

                float pulse = 1f;
                if (dot.Kind == LidarMarkKind.Tracker)
                    pulse = 1f + 0.28f * Mathf.Sin(dot.Age * 12f + dot.Phase);

                Color32 color = dot.BaseColor;
                color.a = (byte)(color.a * fade);

                float half = baseHalf * dot.SizeMult * pulse;
                AppendQuad(dot.Position, half, color, ref vertex);
            }
        }

        private static void AppendQuad(Vector3 position, float half, Color32 color, ref int vertex)
        {
            Vertices.Add(new Vector3(position.x - half, position.y - half, 0f));
            Vertices.Add(new Vector3(position.x + half, position.y - half, 0f));
            Vertices.Add(new Vector3(position.x + half, position.y + half, 0f));
            Vertices.Add(new Vector3(position.x - half, position.y + half, 0f));

            Colors.Add(color);
            Colors.Add(color);
            Colors.Add(color);
            Colors.Add(color);

            Uvs.Add(new Vector2(0f, 0f));
            Uvs.Add(new Vector2(1f, 0f));
            Uvs.Add(new Vector2(1f, 1f));
            Uvs.Add(new Vector2(0f, 1f));

            Triangles.Add(vertex);
            Triangles.Add(vertex + 1);
            Triangles.Add(vertex + 2);
            Triangles.Add(vertex);
            Triangles.Add(vertex + 2);
            Triangles.Add(vertex + 3);
            vertex += 4;
        }

        private static long CellKey(Vector2 position, float cellSize)
        {
            long x = (long)Mathf.Floor(position.x / cellSize);
            long y = (long)Mathf.Floor(position.y / cellSize);
            return (x << 32) ^ (y & 0xffffffffL);
        }
    }

    /// <summary>Drives wave arrivals, transient dot drift, and per-frame mesh rebuilds.</summary>
    internal sealed class LidarDotsDriver : MonoBehaviour
    {
        private void LateUpdate()
        {
            LidarDots.TickTransients(Time.deltaTime);
            LidarDots.RebuildIfDirty();
        }
    }
}
