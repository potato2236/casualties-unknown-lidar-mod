using System;
using System.Collections.Generic;
using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Registers all 6 custom LiDAR items (3 scanner tiers + 3 upgrade chips) in
    /// <see cref="Item.GlobalItems"/>, builds cached runtime prefabs with procedural 32x32 icons,
    /// and exposes locale lookups for <c>Locale.GetItem</c> patching.
    /// </summary>
    public static class LidarItemRegistry
    {
        private const string HandheldBasePrefabId = "bandage";
        private const string OdradekBasePrefabId = "bigpack";
        private const int IconSize = 32;

        private static GameObject _prefabHolder;

        private static readonly Dictionary<string, GameObject> Prefabs =
            new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, Sprite> Icons =
            new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, string> LocaleTable =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [LidarSettings.ItemId] = LidarSettings.ItemName,
                [LidarSettings.ItemId + "dsc"] =
                    "Monochrome handheld LiDAR scanner with a built-in hand-crank battery. Hold LMB to sweep a laser fan; use on yourself in inventory to wind the crank.",

                [LidarSettings.UpgradedItemId] = LidarSettings.UpgradedItemName,
                [LidarSettings.UpgradedItemId + "dsc"] =
                    "Color-classifying LiDAR scanner with an expanded 150-unit internal cell and a chip bay for terrain and pulse modules.",

                [LidarSettings.OdradekItemId] = LidarSettings.OdradekItemName,
                [LidarSettings.OdradekItemId + "dsc"] =
                    "Back-mounted kinetic LiDAR rig and full backpack. Charges from movement, scans hands-free, and activates any LiDAR chips carried inside (including Threat Tracker).",

                [LidarSettings.ChipTerrainId] = LidarSettings.ChipTerrainName,
                [LidarSettings.ChipTerrainId + "dsc"] =
                    "LiDAR module chip. Enables slope and hazard terrain analysis when installed in an Upgraded Scanner or carried in an Odradek Rig.",

                [LidarSettings.ChipPulseId] = LidarSettings.ChipPulseName,
                [LidarSettings.ChipPulseId + "dsc"] =
                    "LiDAR module chip. Unlocks 360-degree rock-penetrating wave pulses when installed in an Upgraded Scanner or carried in an Odradek Rig.",

                [LidarSettings.ChipTrackerId] = LidarSettings.ChipTrackerName,
                [LidarSettings.ChipTrackerId + "dsc"] =
                    "Odradek-exclusive LiDAR module chip. Continuously tracks nearby hostile threats while carried inside a worn Odradek LiDAR Rig."
            };

        public static bool IsCustomItemId(string id) => LidarCapabilities.IsCustomItemId(id);

        /// <summary>Backwards-compatible alias for <see cref="IsCustomItemId"/>.</summary>
        public static bool IsLidarId(string id) => LidarCapabilities.IsCustomItemId(id);

        /// <summary>Resolves custom item names and descriptions for <c>Locale.GetItem</c>.</summary>
        public static bool TryGetLocale(string key, out string text)
        {
            if (string.IsNullOrEmpty(key))
            {
                text = null;
                return false;
            }

            return LocaleTable.TryGetValue(key, out text);
        }

        /// <summary>Registers all 6 custom LiDAR items in <see cref="Item.GlobalItems"/>.</summary>
        public static void RegisterItemInfo()
        {
            if (Item.GlobalItems == null)
                return;

            RegisterScannerInfo(LidarSettings.ItemId, LidarSettings.ItemName, 1.1f, 0);
            RegisterScannerInfo(LidarSettings.UpgradedItemId, LidarSettings.UpgradedItemName, 1.2f, 0);
            RegisterOdradekInfo();
            RegisterChipInfo(LidarSettings.ChipTerrainId, LidarSettings.ChipTerrainName, 25);
            RegisterChipInfo(LidarSettings.ChipPulseId, LidarSettings.ChipPulseName, 30);
            RegisterChipInfo(LidarSettings.ChipTrackerId, LidarSettings.ChipTrackerName, 35);
        }

        /// <summary>Returns the cached template prefab for a custom item ID (used by Resources/Save/Recipe hooks).</summary>
        public static GameObject GetPrefab(string id)
        {
            string canonical = CanonicalizeId(id);
            if (canonical == null)
                return null;

            if (Prefabs.TryGetValue(canonical, out var cached) && cached != null)
                return cached;

            GameObject created = BuildTemplatePrefab(canonical);
            if (created != null)
                Prefabs[canonical] = created;

            return created;
        }

        /// <summary>Returns the cached procedural 32x32 icon sprite for a custom item ID.</summary>
        public static Sprite GetIcon(string id)
        {
            string canonical = CanonicalizeId(id);
            if (canonical == null)
                return null;

            if (Icons.TryGetValue(canonical, out var cached) && cached != null)
                return cached;

            Sprite created = BuildIconSprite(canonical);
            if (created != null)
                Icons[canonical] = created;

            return created;
        }

        /// <summary>Spawns the Basic LiDAR scanner at the given world position and rotation.</summary>
        public static GameObject Spawn(Vector2 position, float rotation)
        {
            return Spawn(LidarSettings.ItemId, position, rotation);
        }

        /// <summary>Instantiates any custom LiDAR item at the given world position and rotation.</summary>
        public static GameObject Spawn(string id, Vector2 position, float rotation)
        {
            string canonical = CanonicalizeId(id);
            if (canonical == null)
                return null;

            RegisterItemInfo();

            GameObject prefab = GetPrefab(canonical);
            if (prefab == null)
                return null;

            GameObject go = UnityEngine.Object.Instantiate(prefab, position, Quaternion.Euler(0f, 0f, rotation));
            go.name = canonical;
            go.hideFlags = HideFlags.None;
            go.SetActive(true);

            Item item = go.GetComponent<Item>();
            if (item != null)
            {
                item.id = canonical;
                item.condition = 1f;
                if (LidarCapabilities.IsScannerId(canonical))
                    LidarPower.EnsureBuiltInBattery(item);
            }

            return go;
        }

        // ------------------------------------------------------------------
        // ItemInfo registration
        // ------------------------------------------------------------------

        private static void RegisterScannerInfo(string id, string fullName, float weight, int value)
        {
            if (Item.GlobalItems.ContainsKey(id))
                return;

            TryGetLocale(id + "dsc", out string desc);
            var info = new ItemInfo
            {
                fullName = fullName,
                description = desc ?? fullName,
                category = "utility",
                slotRotation = 0f,
                usable = true,
                usableWithLMB = true,
                autoAttack = true,
                usableOnLimb = false,
                destroyAtZeroCondition = false,
                weight = weight,
                value = value,
                secret = false,
                untradeable = true,
                tags = "",
                rec = new Recognition(0),
                useAction = (body, item) => LidarScannerService.ScanFan(body, item)
            };
            info.SetTags();
            Item.GlobalItems.Add(id, info);
        }

        private static void RegisterOdradekInfo()
        {
            if (Item.GlobalItems.ContainsKey(LidarSettings.OdradekItemId))
                return;

            TryGetLocale(LidarSettings.OdradekItemId + "dsc", out string desc);
            var info = new ItemInfo
            {
                fullName = LidarSettings.OdradekItemName,
                description = desc ?? LidarSettings.OdradekItemName,
                category = "container",
                slotRotation = 0f,
                usable = false,
                usableOnLimb = false,
                destroyAtZeroCondition = false,
                decayMinutes = 0f,
                decayInfo = 0,
                wearable = true,
                desiredWearLimb = "UpTorso",
                wearSlotId = "back",
                weight = 1.4f,
                wearableIsolation = 0.07f,
                wearableVisualOffset = 5,
                value = 0,
                secret = false,
                untradeable = true,
                tags = "",
                rec = new Recognition(0)
            };
            info.SetTags();
            Item.GlobalItems.Add(LidarSettings.OdradekItemId, info);
        }

        private static void RegisterChipInfo(string id, string fullName, int value)
        {
            if (Item.GlobalItems.ContainsKey(id))
                return;

            TryGetLocale(id + "dsc", out string desc);
            var info = new ItemInfo
            {
                fullName = fullName,
                description = desc ?? fullName,
                category = "utility",
                slotRotation = 0f,
                usable = false,
                usableOnLimb = false,
                destroyAtZeroCondition = false,
                weight = 0.1f,
                value = value,
                secret = false,
                untradeable = true,
                tags = LidarSettings.ChipTag,
                rec = new Recognition(0)
            };
            info.SetTags();
            Item.GlobalItems.Add(id, info);
        }

        // ------------------------------------------------------------------
        // Template prefab construction
        // ------------------------------------------------------------------

        private static GameObject BuildTemplatePrefab(string id)
        {
            string baseId = id == LidarSettings.OdradekItemId ? OdradekBasePrefabId : HandheldBasePrefabId;
            var basePrefab = Resources.Load(baseId) as GameObject;
            if (basePrefab == null)
            {
                Debug.LogError("[CU_LiDAR_Blackout] Could not load base item prefab '" + baseId + "' for '" + id + "'.");
                return null;
            }

            GameObject holder = EnsurePrefabHolder();
            GameObject template = UnityEngine.Object.Instantiate(basePrefab, holder.transform);
            template.name = id;
            template.hideFlags = HideFlags.None;
            template.SetActive(true);

            Item item = template.GetComponent<Item>();
            if (item == null)
            {
                Debug.LogError("[CU_LiDAR_Blackout] Base prefab '" + baseId + "' has no Item component.");
                UnityEngine.Object.Destroy(template);
                return null;
            }

            item.id = id;
            item.condition = 1f;

            SpriteRenderer sr = template.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = GetIcon(id);
                sr.color = Color.white;
            }

            ConfigureTemplateComponents(template, id);
            return template;
        }

        private static GameObject EnsurePrefabHolder()
        {
            if (_prefabHolder != null)
                return _prefabHolder;

            _prefabHolder = new GameObject("CU_LiDAR_Blackout_PrefabHolder");
            _prefabHolder.SetActive(false);
            _prefabHolder.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(_prefabHolder);
            return _prefabHolder;
        }

        private static void ConfigureTemplateComponents(GameObject template, string id)
        {
            if (id == LidarSettings.ItemId)
            {
                ConfigureBattery(template, 100f);
                template.AddComponent<LidarItemBehaviour>();
            }
            else if (id == LidarSettings.UpgradedItemId)
            {
                ConfigureBattery(template, 150f);
                Container bay = template.GetComponent<Container>() ?? template.AddComponent<Container>();
                bay.maxWeight = 1.5f;
                bay.maxWeightPerItem = 0.5f;
                bay.encumberanceMult = 1f;
                bay.itemsVisible = false;
                bay.tagRestriction = new[] { LidarSettings.ChipTag };
                template.AddComponent<LidarItemBehaviour>();
            }
            else if (id == LidarSettings.OdradekItemId)
            {
                ConfigureBattery(template, 150f);
                Container pack = template.GetComponent<Container>();
                if (pack != null)
                    pack.tagRestriction = Array.Empty<string>();
                template.AddComponent<LidarOdradekBehaviour>();
            }
        }

        private static void ConfigureBattery(GameObject template, float maxCharge)
        {
            BatteryItem battery = template.GetComponent<BatteryItem>() ?? template.AddComponent<BatteryItem>();
            battery.preset = BatteryItem.BatteryPreset.Medium;
            battery.notSpawnWithBattery = true;
            battery.batteryType = "mediumbattery";
            battery.maxCharge = maxCharge;
            battery.maxAllowedCharge = maxCharge;
        }

        private static string CanonicalizeId(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            if (string.Equals(id, LidarSettings.ItemId, StringComparison.OrdinalIgnoreCase))
                return LidarSettings.ItemId;
            if (string.Equals(id, LidarSettings.UpgradedItemId, StringComparison.OrdinalIgnoreCase))
                return LidarSettings.UpgradedItemId;
            if (string.Equals(id, LidarSettings.OdradekItemId, StringComparison.OrdinalIgnoreCase))
                return LidarSettings.OdradekItemId;
            if (string.Equals(id, LidarSettings.ChipTerrainId, StringComparison.OrdinalIgnoreCase))
                return LidarSettings.ChipTerrainId;
            if (string.Equals(id, LidarSettings.ChipPulseId, StringComparison.OrdinalIgnoreCase))
                return LidarSettings.ChipPulseId;
            if (string.Equals(id, LidarSettings.ChipTrackerId, StringComparison.OrdinalIgnoreCase))
                return LidarSettings.ChipTrackerId;
            return null;
        }

        // ------------------------------------------------------------------
        // Procedural pixel-art icons (32x32, 1 world unit at 32 PPU)
        // ------------------------------------------------------------------

        private static Sprite BuildIconSprite(string id)
        {
            var pixels = new Color32[IconSize * IconSize];
            if (id == LidarSettings.ItemId)
                DrawBasicScannerIcon(pixels);
            else if (id == LidarSettings.UpgradedItemId)
                DrawUpgradedScannerIcon(pixels);
            else if (id == LidarSettings.OdradekItemId)
                DrawOdradekIcon(pixels);
            else if (id == LidarSettings.ChipTerrainId)
                DrawChipIcon(pixels, new Color32(28, 178, 224, 255), new Color32(76, 232, 128, 255), 0);
            else if (id == LidarSettings.ChipPulseId)
                DrawChipIcon(pixels, new Color32(45, 228, 255, 255), new Color32(190, 248, 255, 255), 1);
            else
                DrawChipIcon(pixels, new Color32(235, 58, 42, 255), new Color32(255, 162, 46, 255), 2);

            var texture = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false)
            {
                name = "LidarIcon_" + id,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, IconSize, IconSize),
                new Vector2(0.5f, 0.5f),
                IconSize,
                0,
                SpriteMeshType.FullRect);
            sprite.name = "LidarIcon_" + id;
            return sprite;
        }

        private static void DrawBasicScannerIcon(Color32[] pixels)
        {
            Color32 dark = new Color32(23, 28, 36, 255);
            Color32 mid = new Color32(61, 71, 84, 255);
            Color32 light = new Color32(133, 153, 173, 255);
            Color32 cyan = new Color32(59, 237, 255, 255);
            Color32 deep = new Color32(10, 84, 115, 255);
            Color32 screen = new Color32(133, 255, 168, 255);
            Color32 orange = new Color32(255, 140, 20, 255);
            Color32 white = new Color32(230, 250, 255, 255);

            // Antenna and status light.
            Fill(pixels, 5, 2, 5, 7, dark);
            Fill(pixels, 4, 1, 6, 1, cyan);
            Fill(pixels, 4, 7, 6, 7, light);

            // Main body.
            Fill(pixels, 2, 8, 27, 19, dark);
            Fill(pixels, 3, 9, 26, 18, mid);
            Fill(pixels, 3, 9, 26, 10, light);
            Fill(pixels, 24, 9, 26, 9, orange);

            // Display.
            Fill(pixels, 7, 11, 14, 17, dark);
            Fill(pixels, 8, 12, 13, 16, deep);
            Fill(pixels, 9, 13, 12, 15, screen);
            Fill(pixels, 9, 14, 12, 14, cyan);

            // Cooling vents.
            Fill(pixels, 17, 12, 23, 12, light);
            Fill(pixels, 17, 14, 23, 14, light);
            Fill(pixels, 17, 16, 23, 16, light);

            // Emitter lens.
            Fill(pixels, 27, 10, 30, 17, dark);
            Fill(pixels, 28, 11, 30, 16, deep);
            Fill(pixels, 29, 13, 30, 14, cyan);
            Fill(pixels, 31, 13, 31, 14, white);

            // Grip and trigger guard.
            Fill(pixels, 7, 19, 14, 28, dark);
            Fill(pixels, 8, 20, 13, 27, mid);
            Fill(pixels, 8, 21, 13, 21, dark);
            Fill(pixels, 8, 23, 13, 23, dark);
            Fill(pixels, 8, 25, 13, 25, dark);
            Fill(pixels, 6, 28, 15, 28, light);
            Fill(pixels, 15, 19, 17, 19, dark);
            Fill(pixels, 17, 19, 17, 24, dark);
            Fill(pixels, 15, 24, 17, 24, dark);
        }

        private static void DrawUpgradedScannerIcon(Color32[] pixels)
        {
            Color32 dark = new Color32(14, 30, 36, 255);
            Color32 teal = new Color32(28, 76, 86, 255);
            Color32 lightTeal = new Color32(72, 152, 162, 255);
            Color32 amber = new Color32(255, 176, 36, 255);
            Color32 amberDark = new Color32(148, 86, 14, 255);
            Color32 cyan = new Color32(74, 246, 255, 255);
            Color32 white = new Color32(236, 252, 255, 255);

            // Dual antenna array.
            Fill(pixels, 4, 2, 4, 7, dark);
            Fill(pixels, 8, 3, 8, 7, dark);
            Fill(pixels, 3, 1, 5, 1, amber);
            Fill(pixels, 7, 2, 9, 2, cyan);

            // Reinforced dark-teal chassis.
            Fill(pixels, 2, 7, 27, 20, dark);
            Fill(pixels, 3, 8, 26, 19, teal);
            Fill(pixels, 3, 8, 26, 9, lightTeal);

            // Wide color spectrum display.
            Fill(pixels, 5, 11, 14, 17, dark);
            Fill(pixels, 6, 12, 13, 16, new Color32(12, 54, 74, 255));
            Fill(pixels, 7, 13, 8, 15, cyan);
            Fill(pixels, 9, 13, 10, 15, new Color32(72, 242, 124, 255));
            Fill(pixels, 11, 13, 12, 15, amber);

            // Amber chip bay with 3 slot indicators.
            Fill(pixels, 16, 11, 24, 17, dark);
            Fill(pixels, 17, 12, 23, 16, amberDark);
            Fill(pixels, 18, 13, 19, 15, amber);
            Fill(pixels, 21, 13, 22, 15, amber);

            // Focused emitter shroud.
            Fill(pixels, 27, 9, 30, 18, dark);
            Fill(pixels, 28, 10, 30, 17, lightTeal);
            Fill(pixels, 29, 12, 30, 15, cyan);
            Fill(pixels, 31, 12, 31, 15, white);

            // Heavy grip with amber battery base.
            Fill(pixels, 7, 20, 14, 29, dark);
            Fill(pixels, 8, 21, 13, 27, teal);
            Fill(pixels, 8, 22, 13, 22, dark);
            Fill(pixels, 8, 24, 13, 24, dark);
            Fill(pixels, 7, 28, 14, 29, amber);
            Fill(pixels, 15, 20, 18, 20, dark);
            Fill(pixels, 18, 20, 18, 25, dark);
            Fill(pixels, 15, 25, 18, 25, dark);
        }

        private static void DrawOdradekIcon(Color32[] pixels)
        {
            Color32 dark = new Color32(20, 24, 30, 255);
            Color32 frame = new Color32(58, 68, 78, 255);
            Color32 olive = new Color32(66, 86, 74, 255);
            Color32 packLight = new Color32(104, 130, 114, 255);
            Color32 amber = new Color32(255, 170, 34, 255);
            Color32 cyan = new Color32(66, 238, 255, 255);
            Color32 white = new Color32(236, 250, 255, 255);

            // Shoulder-mounted Odradek articulated arm + sensor petal array (top-right).
            Fill(pixels, 19, 8, 22, 12, dark);
            Fill(pixels, 20, 9, 21, 11, frame);
            Fill(pixels, 21, 5, 25, 8, dark);
            Fill(pixels, 22, 6, 24, 7, amber);
            Fill(pixels, 25, 2, 29, 6, dark);
            Fill(pixels, 26, 3, 28, 5, cyan);
            Fill(pixels, 27, 4, 27, 4, white);
            Fill(pixels, 26, 1, 28, 1, frame);
            Fill(pixels, 30, 3, 30, 5, frame);

            // Main backpack chassis.
            Fill(pixels, 5, 8, 22, 29, dark);
            Fill(pixels, 6, 9, 21, 28, olive);
            Fill(pixels, 7, 10, 20, 12, packLight);

            // Side straps and harness clips.
            Fill(pixels, 3, 12, 5, 25, dark);
            Fill(pixels, 4, 13, 4, 24, frame);
            Fill(pixels, 22, 13, 24, 25, dark);
            Fill(pixels, 23, 14, 23, 24, frame);

            // Kinetic dynamo core window in center.
            Fill(pixels, 9, 14, 18, 21, dark);
            Fill(pixels, 10, 15, 17, 20, frame);
            Fill(pixels, 11, 16, 16, 19, new Color32(18, 66, 84, 255));
            Fill(pixels, 12, 17, 15, 18, cyan);
            Fill(pixels, 13, 16, 14, 19, white);

            // Lower cargo pouch and amber charge bars.
            Fill(pixels, 8, 23, 19, 27, dark);
            Fill(pixels, 9, 24, 18, 26, frame);
            Fill(pixels, 10, 25, 12, 25, amber);
            Fill(pixels, 14, 25, 17, 25, cyan);
        }

        private static void DrawChipIcon(Color32[] pixels, Color32 primary, Color32 accent, int pattern)
        {
            Color32 dark = new Color32(18, 22, 28, 255);
            Color32 board = new Color32(34, 44, 52, 255);
            Color32 gold = new Color32(230, 184, 62, 255);

            // Gold edge pins (top, bottom, left, right).
            for (int i = 9; i <= 22; i += 3)
            {
                Fill(pixels, i, 4, i + 1, 6, gold);
                Fill(pixels, i, 25, i + 1, 27, gold);
                Fill(pixels, 4, i, 6, i + 1, gold);
                Fill(pixels, 25, i, 27, i + 1, gold);
            }

            // IC package body.
            Fill(pixels, 7, 7, 24, 24, dark);
            Fill(pixels, 8, 8, 23, 23, board);
            Fill(pixels, 9, 9, 22, 22, dark);

            // Distinct emblem per chip type.
            if (pattern == 0)
            {
                // Terrain chip: stepped slope contour bars.
                Fill(pixels, 10, 18, 21, 20, primary);
                Fill(pixels, 12, 15, 21, 17, accent);
                Fill(pixels, 15, 12, 21, 14, primary);
                Fill(pixels, 18, 10, 21, 11, accent);
            }
            else if (pattern == 1)
            {
                // Pulse chip: concentric sonar wave rings.
                Fill(pixels, 11, 11, 20, 20, primary);
                Fill(pixels, 12, 12, 19, 19, dark);
                Fill(pixels, 13, 13, 18, 18, accent);
                Fill(pixels, 14, 14, 17, 17, dark);
                Fill(pixels, 15, 15, 16, 16, accent);
            }
            else
            {
                // Tracker chip: radar crosshairs + threat blip.
                Fill(pixels, 15, 10, 16, 21, primary);
                Fill(pixels, 10, 15, 21, 16, primary);
                Fill(pixels, 12, 12, 19, 19, dark);
                Fill(pixels, 15, 12, 16, 19, primary);
                Fill(pixels, 12, 15, 19, 16, primary);
                Fill(pixels, 17, 11, 19, 13, accent);
            }
        }

        private static void Fill(Color32[] pixels, int x0, int y0, int x1, int y1, Color32 color)
        {
            x0 = Mathf.Clamp(x0, 0, IconSize - 1);
            x1 = Mathf.Clamp(x1, 0, IconSize - 1);
            y0 = Mathf.Clamp(y0, 0, IconSize - 1);
            y1 = Mathf.Clamp(y1, 0, IconSize - 1);

            for (int y = y0; y <= y1; y++)
            {
                int row = (IconSize - 1 - y) * IconSize;
                for (int x = x0; x <= x1; x++)
                    pixels[row + x] = color;
            }
        }
    }
}
