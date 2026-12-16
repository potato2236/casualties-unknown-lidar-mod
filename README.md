# Casualties: Unknown — LiDAR Scanner & Blackout Mode

A BepInEx 5 mod for **Casualties: Unknown** that adds a pitch-black **Blackout Mode** and a 3-tier **LiDAR Scanner** system with upgrade chips.

![LiDAR Scanner & Blackout Mode](assets/preview.png)

## Installation

1. Make sure **BepInEx 5** is installed in your *Casualties: Unknown* game folder.
2. Download **`CU_LiDAR_Blackout.dll`** from the [Latest Release](https://github.com/potato2236/casualties-unknown-lidar-mod/releases/latest).
3. Place `CU_LiDAR_Blackout.dll` into:
   ```text
   <CasualtiesUnknown>/BepInEx/plugins/CU_LiDAR_Blackout.dll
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
  - Tune scan range, fan rays, wave speed, ricochets, battery drain, and keybinds live, and save directly to `BepInEx/config/com.potato2236.cu_lidar_blackout.cfg`.

## Controls

| Input | Action |
|---|---|
| **LMB (hold)** | Fan scan toward cursor (handheld tiers; Odradek scans hands-free automatically) |
| **Mouse Wheel** | Adjust fan cone angle (`2°`–`100°`) with fixed ray count — narrow to focus detail (**Upgraded LiDAR Scanner** and above) |
| **MMB (`Mouse2`)** | Trigger 360° rock-penetrating pulse wave (requires **Pulse Scan Chip**) |
| **Use scanner on self** | Open vanilla **Hand-Crank Minigame** to wind the internal battery (Basic & Upgraded) |
| **`F`** | Clear all LiDAR dots and beams |
| **`F8`** | Toggle live configuration overlay |
| **`F7`** | Toggle debug vision (temporarily pauses Blackout & restores eyes) |

## Item IDs (`spawn` command)

You can spawn any mod item directly using the in-game `spawn <id>` command:

- `lidar` — Basic LiDAR Scanner
- `lidar_upgraded` — Upgraded LiDAR Scanner
- `lidar_odradek` — Odradek LiDAR Rig
- `lidar_chip_terrain` — Terrain Analysis Chip
- `lidar_chip_pulse` — Pulse Scan Chip
- `lidar_chip_tracker` — Threat Tracker Chip

## Building from Source

Requires .NET SDK (`netstandard2.1`) and a local copy of *Casualties: Unknown* with BepInEx 5 installed:

```powershell
dotnet build src/CU_LiDAR_Blackout.csproj -c Release -p:PalimGameDir="<path-to-game-folder>"
```

The compiled plugin will be placed at `src/bin/Release/CU_LiDAR_Blackout.dll`.

## License

[MIT](LICENSE)
