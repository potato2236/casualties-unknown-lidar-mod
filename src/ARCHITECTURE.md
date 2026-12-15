# C# project architecture (`src/`)

A mod for the Unity game *CasualtiesUnknown* based on BepInEx 5 (`netstandard2.1`) and Harmony.

## File map

```text
src/
├── ARCHITECTURE.md                              # Entry structural map and subsystem links
├── Directory.Build.props                        # Resolution of paths to BepInEx and game Managed assemblies
├── MyCoolMod69.csproj                           # Main mod project (MyCoolMod69.dll) with URP 2D references
├── Plugin.cs                                    # BepInEx entry point: config, run setting, Harmony, runtime helpers
└── Features/
    └── LidarScanner/
        ├── README.md                            # Feature usage, controls, progression, recipes and tuning
        ├── LidarSettings.cs                     # Runtime tuning values, item IDs, colors, fan angle adjustment (2..100 deg)
        ├── LidarConfig.cs                       # BepInEx config bindings and live overlay persistence
        ├── LidarCapabilities.cs                 # Scanner hardware tiers (Basic/Upgraded/Odradek) and installed chip resolution
        ├── LidarGameMode.cs                     # Blackout Mode run setting, blindness, starting scanner, F7 debug vision
        ├── LidarMenuUI.cs                       # Top-right Blackout Mode checkbox on the Run Settings menu
        ├── LidarModePatches.cs                  # Harmony patches for PreRunScript, WorldGeneration, shaders, Light2D.OnEnable
        ├── LidarBlackout.cs                     # URP 2D blackout (total in Blackout Mode), 0-frame Light2D block, vignette fix
        ├── LidarItemRegistry.cs                 # 6 custom items (3 scanner tiers + 3 chips), prefab holder, procedural icons, locale
        ├── LidarRecipes.cs                      # 5 crafting recipes for Upgraded Scanner, Odradek, and module chips
        ├── LidarPower.cs                        # Sealed built-in battery lock, HandCrankMinigame, kinetic wind, dropped beacon
        ├── LidarWaveQueue.cs                    # Distance-delayed wave propagation queue and divergence jitter
        ├── LidarDots.cs                         # Combined mesh renderer: static pop-in marks + transient water/dust/tracker dots
        ├── LidarBeams.cs                        # Scanner-Sombre additive laser beams and expanding wave rings
        ├── LidarScannerService.cs               # Raycasts, pseudo-volume, dust, bg pings, ricochets, terrain analysis, pulse rock budget
        ├── LidarSweep.cs                        # Chip-gated 360-degree wall-penetrating pulse wave and capacitor cooldown audio
        ├── LidarTracker.cs                      # Odradek-exclusive smart active-hazard & falling-threat tracker
        ├── LidarProprioception.cs               # Body limb pain constellation, sky-hole silhouette fade, footstep echoes
        ├── LidarAudio.cs                        # 5-source 3D stereo SFX pool, silent Odradek, proximity tracker beeps
        ├── LidarOverlay.cs                      # In-game IMGUI config panel (F8) and wheel/status hints
        ├── LidarItemBehaviour.cs                # Handheld scanner input (wheel, MMB pulse, F clear, dropped emergency beacon)
        ├── LidarOdradekBehaviour.cs             # Back-mounted Odradek kinetic wind, hands-free cursor scan, tracker, dropped beacon
        ├── LidarRuntime.cs                      # Persistent sweep ticker, F7 debug key, blackout maintainer, scene reset
        └── LidarPatches.cs                      # Item, Recipe, Locale, Resources, Utils.Create, BatteryItem, and Body.UseItem patches
```

## Subsystem links

- `Plugin.Awake()` binds `LidarConfig`, registers the `"blackoutmode"` run setting via `LidarGameMode`, initializes `LidarRuntime` (`LidarOverlay`) and `LidarAudio`, and applies all `[HarmonyPatch]` classes from `src/Features/LidarScanner/` (`LidarPatches.cs` and `LidarModePatches.cs`).
