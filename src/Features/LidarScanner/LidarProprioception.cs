using System;
using System.Collections.Generic;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Renders a subtle body limb proprioception constellation while in blackout/blindness,
    /// colored by per-limb pain with tremor on high pain, fading out smoothly when silhouetted
    /// against open sky holes, and emitting tiny footstep micro-echoes on landing and walking.
    /// </summary>
    public static class LidarProprioception
    {
        private const string RootName = "CU_LiDAR_Blackout_LidarProprioception";
        private const int MaxLimbQuads = 32;
        private const float StepEchoDistance = 1.05f;
        private const float StepEchoLifetime = 0.55f;
        private const float StepEchoSizeMult = 0.42f;
        private const float SkyHoleFadeSpeed = 6f;
        private const float HoleRescanInterval = 2f;

        private static readonly Color CalmLimbColor = new Color(0.45f, 0.78f, 0.96f, 0.38f);
        private static readonly Color MidPainColor = new Color(1.00f, 0.56f, 0.12f, 0.52f);
        private static readonly Color HighPainColor = new Color(1.00f, 0.14f, 0.10f, 0.65f);
        private static readonly Color FootstepEchoColor = new Color(0.55f, 0.80f, 0.95f, 0.38f);

        private struct SkyHoleEntry
        {
            public Transform Transform;
            public SpriteRenderer SpriteRenderer;
            public SpriteMask SpriteMask;
        }

        private static readonly List<Vector3> Vertices = new List<Vector3>(MaxLimbQuads * 4);
        private static readonly List<Color32> Colors = new List<Color32>(MaxLimbQuads * 4);
        private static readonly List<Vector2> Uvs = new List<Vector2>(MaxLimbQuads * 4);
        private static readonly List<int> Triangles = new List<int>(MaxLimbQuads * 6);
        private static readonly List<SkyHoleEntry> CachedSkyHoles = new List<SkyHoleEntry>(64);

        private static GameObject _root;
        private static Mesh _mesh;
        private static int _lastTickFrame = -1;

        private static float _silhouetteFade = 1f;
        private static WorldGeneration _cachedWorld;
        private static int _cachedBiome = int.MinValue;
        private static bool _cachedGenerating = true;
        private static float _nextHoleScanTime;

        private static Body _trackedBody;
        private static bool _wasGrounded;
        private static float _lastFootX;
        private static float _walkDistance;

        /// <summary>Number of limb constellation dots rendered on the latest frame.</summary>
        public static int ActiveDotCount { get; private set; }

        /// <summary>Current silhouette visibility multiplier (1 in dark caves, 0 over sky holes).</summary>
        public static float SilhouetteFade => _silhouetteFade;

        /// <summary>True when the player is currently standing in front of an open sky hole.</summary>
        public static bool IsInSkyHole { get; private set; }

        /// <summary>Diagnostic counter of footstep micro-echo bursts spawned.</summary>
        public static int FootstepEchoCount { get; private set; }

        /// <summary>
        /// Ensures the persistent proprioception mesh renderer and its LateUpdate driver exist.
        /// </summary>
        public static void Ensure()
        {
            if (_root != null)
                return;

            _root = new GameObject(RootName);
            UnityEngine.Object.DontDestroyOnLoad(_root);
            _root.hideFlags = HideFlags.HideAndDontSave;

            _mesh = new Mesh { name = "LidarProprioceptionMesh" };
            var filter = _root.AddComponent<MeshFilter>();
            filter.sharedMesh = _mesh;

            var renderer = _root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateMaterial();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = 32001;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            _root.AddComponent<LidarProprioceptionDriver>();
        }

        /// <summary>
        /// Updates the body limb constellation mesh, sky-hole silhouette fade, and footstep echoes.
        /// Safe to call from both <see cref="LidarProprioceptionDriver"/> and external ticks.
        /// </summary>
        public static void Tick()
        {
            if (_lastTickFrame == Time.frameCount)
                return;
            _lastTickFrame = Time.frameCount;

            Ensure();

            Body body = PlayerCamera.main != null ? PlayerCamera.main.body : null;
            WorldGeneration world = WorldGeneration.world;
            bool blackoutActive = LidarBlackout.Enabled ||
                                  (LidarGameMode.IsBlackoutRunActive && !LidarGameMode.DebugVisionOverride);

            if (!blackoutActive || body == null || (world != null && world.generatingWorld))
            {
                ClearMesh();
                ResetFootstepTracking();
                IsInSkyHole = false;
                return;
            }

            UpdateSkyHoleFade(world, body);
            UpdateFootstepEchoes(body);
            RebuildConstellationMesh(body);
        }

        private static void ClearMesh()
        {
            if (ActiveDotCount > 0 && _mesh != null)
                _mesh.Clear();
            ActiveDotCount = 0;
        }

        private static void ResetFootstepTracking()
        {
            _trackedBody = null;
            _wasGrounded = false;
            _walkDistance = 0f;
        }

        private static void UpdateSkyHoleFade(WorldGeneration world, Body body)
        {
            RefreshSkyHoleCacheIfNeeded(world);

            Vector2 samplePos = GetTorsoPosition(body);
            IsInSkyHole = IsPositionOverSkyHole(world, samplePos);

            float target = IsInSkyHole ? 0f : 1f;
            float factor = 1f - Mathf.Exp(-SkyHoleFadeSpeed * Mathf.Max(0f, Time.deltaTime));
            _silhouetteFade = Mathf.Lerp(_silhouetteFade, target, factor);
            if (Mathf.Abs(_silhouetteFade - target) < 0.005f)
                _silhouetteFade = target;
        }

        private static Vector2 GetTorsoPosition(Body body)
        {
            if (body.limbs != null && body.limbs.Length > 1 && body.limbs[1] != null)
                return body.limbs[1].transform.position;
            return body.transform.position;
        }

        private static void RefreshSkyHoleCacheIfNeeded(WorldGeneration world)
        {
            if (world == null || world.worldGrid == null)
            {
                CachedSkyHoles.Clear();
                _cachedWorld = null;
                _cachedBiome = int.MinValue;
                _cachedGenerating = true;
                return;
            }

            bool worldChanged = !ReferenceEquals(world, _cachedWorld) ||
                                world.biomeDepth != _cachedBiome ||
                                (_cachedGenerating && !world.generatingWorld);

            bool shouldRetryEmpty = world.biomeDepth == 0 &&
                                    !world.generatingWorld &&
                                    CachedSkyHoles.Count == 0 &&
                                    Time.unscaledTime >= _nextHoleScanTime;

            _cachedWorld = world;
            _cachedBiome = world.biomeDepth;
            _cachedGenerating = world.generatingWorld;

            if (!worldChanged && !shouldRetryEmpty)
                return;

            _nextHoleScanTime = Time.unscaledTime + HoleRescanInterval;
            CachedSkyHoles.Clear();

            if (world.biomeDepth != 0 && world.biomeDepth != 10)
                return;

            Transform gridRoot = world.worldGrid.transform;
            int chunkCount = gridRoot.childCount;
            for (int c = 0; c < chunkCount; c++)
            {
                Transform chunk = gridRoot.GetChild(c);
                int childCount = chunk.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    Transform child = chunk.GetChild(i);
                    if (child.name.IndexOf("wallhole", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    CachedSkyHoles.Add(new SkyHoleEntry
                    {
                        Transform = child,
                        SpriteRenderer = child.GetComponentInChildren<SpriteRenderer>(true),
                        SpriteMask = child.GetComponentInChildren<SpriteMask>(true)
                    });
                }
            }
        }

        private static bool IsPositionOverSkyHole(WorldGeneration world, Vector2 worldPos)
        {
            if (world == null || (world.biomeDepth != 0 && world.biomeDepth != 10))
                return false;

            for (int i = 0; i < CachedSkyHoles.Count; i++)
            {
                if (IsInsideSkyHoleEntry(CachedSkyHoles[i], worldPos))
                    return true;
            }

            if (world.biomeDepth == 0 && world.backgrounds != null && world.backgrounds.Count > 0)
                return !IsCoveredByChunkBackground(world.backgrounds, worldPos);

            return false;
        }

        private static bool IsInsideSkyHoleEntry(SkyHoleEntry entry, Vector2 worldPos)
        {
            if (entry.Transform == null || !entry.Transform.gameObject.activeInHierarchy)
                return false;

            if (entry.SpriteRenderer != null && entry.SpriteRenderer.enabled && entry.SpriteRenderer.sprite != null)
                return IsPointInsideSprite(entry.SpriteRenderer.transform, entry.SpriteRenderer.sprite, worldPos);

            if (entry.SpriteMask != null && entry.SpriteMask.enabled && entry.SpriteMask.sprite != null)
                return IsPointInsideSprite(entry.SpriteMask.transform, entry.SpriteMask.sprite, worldPos);

            Vector2 delta = worldPos - (Vector2)entry.Transform.position;
            return delta.sqrMagnitude <= 4.5f * 4.5f;
        }

        private static bool IsPointInsideSprite(Transform tr, Sprite sprite, Vector2 worldPos)
        {
            Vector3 local = tr.InverseTransformPoint(new Vector3(worldPos.x, worldPos.y, tr.position.z));
            Bounds b = sprite.bounds;
            float ex = Mathf.Max(0.01f, b.extents.x);
            float ey = Mathf.Max(0.01f, b.extents.y);
            float nx = (local.x - b.center.x) / ex;
            float ny = (local.y - b.center.y) / ey;
            if (Mathf.Abs(nx) > 1f || Mathf.Abs(ny) > 1f)
                return false;

            Texture2D tex = sprite.texture;
            if (tex != null && tex.isReadable)
            {
                Rect rect = sprite.textureRect;
                float u = (rect.x + (nx * 0.5f + 0.5f) * rect.width) / tex.width;
                float v = (rect.y + (ny * 0.5f + 0.5f) * rect.height) / tex.height;
                return tex.GetPixelBilinear(u, v).a > 0.25f;
            }

            return nx * nx + ny * ny <= 0.78f;
        }

        private static bool IsCoveredByChunkBackground(List<GameObject> backgrounds, Vector2 worldPos)
        {
            for (int i = 0; i < backgrounds.Count; i++)
            {
                GameObject bg = backgrounds[i];
                if (bg == null || !bg.activeInHierarchy)
                    continue;

                SpriteRenderer sr = bg.GetComponent<SpriteRenderer>();
                if (sr == null || !sr.enabled)
                    continue;

                Bounds bounds = sr.bounds;
                if (worldPos.x >= bounds.min.x && worldPos.x <= bounds.max.x &&
                    worldPos.y >= bounds.min.y && worldPos.y <= bounds.max.y)
                {
                    return true;
                }
            }

            return false;
        }

        private static void UpdateFootstepEchoes(Body body)
        {
            float currentX = body.transform.position.x;
            bool grounded = body.grounded;

            if (!ReferenceEquals(body, _trackedBody))
            {
                _trackedBody = body;
                _wasGrounded = grounded;
                _lastFootX = currentX;
                _walkDistance = 0f;
                return;
            }

            float dx = Mathf.Abs(currentX - _lastFootX);
            _lastFootX = currentX;

            if (dx > 5f)
            {
                _walkDistance = 0f;
                _wasGrounded = grounded;
                return;
            }

            bool landed = !_wasGrounded && grounded;
            _wasGrounded = grounded;

            if (landed)
            {
                _walkDistance = 0f;
                SpawnFootstepMicroEcho(body, 3);
                return;
            }

            if (!grounded)
            {
                _walkDistance = 0f;
                return;
            }

            _walkDistance += dx;
            if (_walkDistance >= StepEchoDistance)
            {
                _walkDistance %= StepEchoDistance;
                SpawnFootstepMicroEcho(body, UnityEngine.Random.Range(2, 4));
            }
        }

        private static void SpawnFootstepMicroEcho(Body body, int count)
        {
            Vector2 footBase = FindFootEchoOrigin(body);
            for (int i = 0; i < count; i++)
            {
                Vector2 offset = new Vector2(
                    UnityEngine.Random.Range(-0.24f, 0.24f),
                    UnityEngine.Random.Range(-0.10f, 0.04f));

                LidarDots.AddTransient(
                    footBase + offset,
                    FootstepEchoColor,
                    LidarMarkKind.Background,
                    StepEchoLifetime,
                    StepEchoSizeMult,
                    isWater: false,
                    playAudio: false);
            }

            FootstepEchoCount++;
        }

        private static Vector2 FindFootEchoOrigin(Body body)
        {
            Limb bestFoot = null;
            float lowestY = float.MaxValue;

            if (body.limbs != null)
            {
                ConsiderFootLimb(body.limbs, 11, ref bestFoot, ref lowestY);
                ConsiderFootLimb(body.limbs, 14, ref bestFoot, ref lowestY);
            }

            if (bestFoot == null && body.legLimbs != null)
            {
                for (int i = 0; i < body.legLimbs.Length; i++)
                {
                    Limb limb = body.legLimbs[i];
                    if (limb == null || limb.dismembered)
                        continue;

                    float y = limb.transform.position.y;
                    if (y < lowestY)
                    {
                        lowestY = y;
                        bestFoot = limb;
                    }
                }
            }

            if (bestFoot != null)
                return (Vector2)bestFoot.transform.position + Vector2.down * 0.12f;

            return (Vector2)body.transform.position + Vector2.down * 1.15f;
        }

        private static void ConsiderFootLimb(Limb[] limbs, int index, ref Limb bestFoot, ref float lowestY)
        {
            if (index < 0 || index >= limbs.Length)
                return;

            Limb limb = limbs[index];
            if (limb == null || limb.dismembered)
                return;

            float y = limb.transform.position.y;
            if (y < lowestY)
            {
                lowestY = y;
                bestFoot = limb;
            }
        }

        private static void RebuildConstellationMesh(Body body)
        {
            if (_mesh == null || body.limbs == null || _silhouetteFade <= 0.01f)
            {
                ClearMesh();
                return;
            }

            Vertices.Clear();
            Colors.Clear();
            Uvs.Clear();
            Triangles.Clear();

            float baseHalf = Mathf.Clamp(LidarSettings.DotSize * 0.42f, 0.08f, 0.20f);
            float now = Time.unscaledTime;
            int vertex = 0;
            int count = 0;

            for (int i = 0; i < body.limbs.Length && count < MaxLimbQuads; i++)
            {
                Limb limb = body.limbs[i];
                if (limb == null || limb.dismembered || !limb.gameObject.activeInHierarchy)
                    continue;

                Vector3 pos = limb.transform.position;
                pos.z = 0f;

                float pain = Mathf.Clamp(limb.pain, 0f, 100f);
                Color color = ComputePainColor(pain);

                if (pain > 40f)
                {
                    float severity = Mathf.Clamp01((pain - 40f) / 60f);
                    float phase = i * 1.73f;
                    float tremor = severity * 0.06f;
                    pos.x += Mathf.Sin(now * 23f + phase) * tremor;
                    pos.y += Mathf.Cos(now * 29f + phase * 1.3f) * tremor;

                    float pulse = 1f + Mathf.Sin(now * (6f + severity * 6f) + phase) * (0.22f * severity);
                    color.a = Mathf.Clamp01(color.a * pulse);
                }

                color.a *= _silhouetteFade;
                if (color.a <= 0.005f)
                    continue;

                float sizeMult = (limb.isHead || i == 1 || i == 2) ? 1.12f : 0.92f;
                AppendQuad(pos, baseHalf * sizeMult, (Color32)color, ref vertex);
                count++;
            }

            ActiveDotCount = count;
            _mesh.Clear();
            if (Vertices.Count == 0)
                return;

            _mesh.SetVertices(Vertices);
            _mesh.SetColors(Colors);
            _mesh.SetUVs(0, Uvs);
            _mesh.SetTriangles(Triangles, 0);
            _mesh.RecalculateBounds();
        }

        private static Color ComputePainColor(float pain)
        {
            if (pain <= 5f)
                return CalmLimbColor;

            if (pain <= 50f)
                return Color.Lerp(CalmLimbColor, MidPainColor, (pain - 5f) / 45f);

            return Color.Lerp(MidPainColor, HighPainColor, (pain - 50f) / 50f);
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

        private static Material CreateMaterial()
        {
            var shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Unlit/Transparent");

            var material = new Material(shader) { name = "LidarProprioceptionMaterial" };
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
                name = "LidarProprioceptionDotGlow",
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
    }

    /// <summary>Drives per-frame proprioception constellation updates after character animation.</summary>
    internal sealed class LidarProprioceptionDriver : MonoBehaviour
    {
        private void LateUpdate()
        {
            LidarProprioception.Tick();
        }
    }
}
