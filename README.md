# Casualties: Unknown — LiDAR Scanner & Blackout Mode

A BepInEx 5 mod for **Casualties: Unknown** that adds a pitch-black **Blackout Mode** and a full 3-tier **LiDAR Scanner** progression system (from a hand-cranked monochrome scanner to a hands-free kinetic Odradek backpack rig with modular upgrade chips).

## Installation

1. Make sure **BepInEx 5** is installed in your *Casualties: Unknown* game folder.
2. Download **`MyCoolMod69.dll`** from the [Latest Release](https://github.com/potato2236/casualties-unknown-lidar-mod/releases/latest).
3. Place `MyCoolMod69.dll` into:
   ```text
   <CasualtiesUnknown>/BepInEx/plugins/MyCoolMod69.dll
   ```
4. Launch the game, open **Run Settings**, and enable the **Blackout Mode** checkbox in the top-right corner.

## Features

- **Blackout Mode**
  - Character spawns blind without the vanilla obscuring eye-damage vignette or blur.
  - Pitch-black environment: all 2D light sources (including traps and newly spawned glow objects) are suppressed immediately.
  - Replaces starting `emergencylight` / `lantern` with the **Basic LiDAR Scanner**, and always grants one even when Starting Supplies are set to `None`.
- **LiDAR Physics & Sound**
  - Travelling wave front, pseudo-volume rock depth strata, Dark Echo ricochets off metallic/slippery surfaces, cave backwall & airborne dust pings, and procedural acoustic feedback.
- **Proprioception & Footstep Echoes**
  - Subtle body-limb constellation while blind, colored by per-limb pain (with tremor on high pain) and fading naturally against open sky holes, plus tiny footstep micro-echoes on walking and landing.
- **Indestructible Gear & Emergency Beacon**
  - All scanners are indestructible, use sealed internal batteries, and emit a low-power ground beacon when dropped even at 0% charge.
- **In-Game Config Overlay (`F8`)**
  - Tune scan range, fan rays, wave speed, ricochets, battery drain, and keybinds live, and save directly to `BepInEx/config/com.palim.mycoolmod69.cfg`.

## Controls

| Input | Action |
|---|---|
| **LMB (hold)** | Fan scan toward cursor (handheld tiers; Odradek scans hands-free automatically) |
| **Mouse Wheel** | Adjust fan cone angle (`2°`–`100°`) with fixed ray count — narrow to focus detail |
| **MMB (`Mouse2`)** | Trigger 360° rock-penetrating pulse wave (requires **Pulse Scan Chip**) |
| **Use scanner on self** | Open vanilla **Hand-Crank Minigame** to wind the internal battery (Basic & Upgraded) |
| **`F`** | Clear all LiDAR dots and beams |
| **`F8`** | Toggle live configuration overlay |
| **`F7`** | Toggle debug vision (temporarily pauses Blackout & restores eyes) |

## Progression & Crafting

| Item | Description | Recipe | INT (100%) |
|---|---|---|---|
| **Basic LiDAR Scanner** (`lidar`) | Monochrome handheld scanner, acoustic trap micro-hint, hand-crank battery | Starting gear in Blackout Mode | — |
| **Upgraded LiDAR Scanner** (`lidar_upgraded`) | Color-classifying scanner, 150-unit cell, chip bay for Terrain & Pulse chips | `lidar` + `circuitboard` (≥90%) + `bundleofwires` + `plasticchunk` + 2× `scrappanel` | 10 |
| **Terrain Analysis Chip** (`lidar_chip_terrain`) | Enables slope and hazard terrain analysis | `circuitboard` (≥90%) + `bundleofwires` + `flexiglass` | 10 |
| **Pulse Scan Chip** (`lidar_chip_pulse`) | Unlocks 360° rock-penetrating wave pulses (`MMB`) | `circuitboard` (≥90%) + 2× `bundleofwires` + 2× `smallbattery` | 10 |
| **Odradek LiDAR Rig** (`lidar_odradek`) | Back-mounted kinetic rig + full backpack; charges from movement, scans hands-free, runs chips carried inside | `lidar_upgraded` + `bigpack` + `scraptube` + `scrapcube` + 2× `bundleofwires` + 2× `nails` | 12 |
| **Threat Tracker Chip** (`lidar_chip_tracker`) | Odradek-exclusive chip; continuously tracks nearby hostile threats | `circuitboard` (≥90%) + `bundleofwires` + `lightbulb` | 11 |

## Building from Source

Requires .NET SDK (`netstandard2.1`) and a local copy of *Casualties: Unknown* with BepInEx 5 installed:

```powershell
dotnet build src/MyCoolMod69.csproj -c Release -p:PalimGameDir="<path-to-game-folder>"
```

The compiled plugin will be placed at `src/bin/Release/MyCoolMod69.dll`.

## License

[MIT](LICENSE)
