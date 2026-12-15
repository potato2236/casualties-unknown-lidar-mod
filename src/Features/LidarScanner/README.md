# LiDAR Scanner & Blackout Mode (`src/Features/LidarScanner/`)

## Blackout Mode
Enable **Blackout Mode** via the top-right checkbox on the Run Settings screen:
- Character spawns blind (`eyeGone` + `bothEyesGone`) without the vanilla obscuring eye-damage vignette or blur.
- Total pitch-black darkness: every `Light2D` source (including traps and newly spawned glow objects) is suppressed immediately on frame 0.
- Replaces starting `emergencylight` / `lantern` with the **Basic LiDAR Scanner** (`lidar`), and always grants it even when starting supplies are set to `None`.
- Press **F7** at any time to toggle debug vision (pauses blackout and temporarily restores eyes).

## Controls
- **LMB (hold)**: Fan scan toward cursor (handheld tiers; Odradek scans hands-free toward cursor automatically).
- **Mouse Wheel**: Adjust fan cone angle (`2°..100°`) with fixed ray count — narrowing concentrates resolution at a point.
- **MMB (`Mouse2`)**: Trigger 360° rock-penetrating pulse wave (requires **Pulse Scan Chip**).
- **Use scanner on self in inventory**: Launch vanilla **Hand-Crank Minigame** to wind the built-in battery (Basic & Upgraded tiers).
- **F**: Clear all dots and beams.
- **F8**: Open/close live configuration overlay.
- **F7**: Toggle debug blackout & eyes.

## Progression & Recipes
| Item ID | Name | Recipe | INT (100%) |
|---|---|---|---|
| `lidar` | Basic LiDAR Scanner | Starting gear in Blackout Mode (monochrome, acoustic trap micro-hint, hand-crank) | — |
| `lidar_upgraded` | Upgraded LiDAR Scanner | `lidar` + `circuitboard` (>=90%) + `bundleofwires` + `plasticchunk` + 2x `scrappanel` | 10 |
| `lidar_chip_terrain` | Terrain Analysis Chip | `circuitboard` (>=90%) + `bundleofwires` + `flexiglass` | 10 |
| `lidar_chip_pulse` | Pulse Scan Chip | `circuitboard` (>=90%) + 2x `bundleofwires` + 2x `smallbattery` | 10 |
| `lidar_odradek` | Odradek LiDAR Rig | `lidar_upgraded` + `bigpack` + `scraptube` + `scrapcube` + 2x `bundleofwires` + 2x `nails` | 12 |
| `lidar_chip_tracker` | Threat Tracker Chip (Odradek only) | `circuitboard` (>=90%) + `bundleofwires` + `lightbulb` | 11 |

All scanners are indestructible, have sealed non-removable batteries, and emit a low-power emergency beacon when dropped on the ground even at 0% charge.
