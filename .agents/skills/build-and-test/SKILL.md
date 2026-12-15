---
name: build-and-test
description: Builds the C# mod, deploys the DLL to BepInEx/plugins, runs attach-first DevMCP runtime tests with screenshot metrics and log audits, and documents exact DevMCP tool schemas.
---

# Build & Runtime Testing (CasualtiesUnknown)

## 1. Shell Invocation (PowerShell vs Git Bash)

- **Windows PowerShell 5.1:** Use `.\palim.cmd <subcommand> ...`. Do **not** use `&&`; chain commands with `;` and check `$LASTEXITCODE`:
  ```powershell
  .\palim.cmd build --kill-existing; if ($LASTEXITCODE -eq 0) { .\palim.cmd test --launch --kill-existing --keep-open --smoke --check-log }
  ```
- **Git Bash / POSIX shell:** Use `./palim <subcommand> ...`. Never invoke `.\palim.cmd`, `cmd /c`, or `2>nul` inside Git Bash (it breaks silently or creates a literal `nul` file).
- **Windows `cmd.exe` `<T>` caveat:** Pass generic C# expressions containing `<T>` (e.g. `FindObjectsOfType<Camera>()`) inside a Python `--script` file instead of `--eval` to avoid shell `<`/`>` redirection.

## 2. Build, Deploy & Config Hygiene

`build` syncs `src/Directory.Build.Local.props`, compiles `src/MyCoolMod69.csproj`, and deploys `MyCoolMod69.dll` into `BepInEx/plugins/MyCoolMod69/`:

```powershell
.\palim.cmd build
# Stop running game if it locks the DLL:
.\palim.cmd build --kill-existing
# Reset stale sandbox BepInEx/config/*.cfg files when C# Config.Bind defaults changed:
.\palim.cmd build --kill-existing --clean-config
```

- **Stale BepInEx config drift:** Existing `BepInEx/config/*.cfg` values silently override updated C# `Config.Bind(...)` defaults. Use `--clean-config` (or delete the stale mod `.cfg`) whenever defaults change or tests see old settings.
- **Compiler errors `CS1061` / `CS0117`:** Do not guess signatures from partial docs — inspect the exact game type immediately via `.\palim.cmd inspect <TypeName>` / `.\palim.cmd decompile <TypeName>` (or `ilspycmd` on `Managed/Assembly-CSharp.dll`, or DevMCP `unity_get_type_info` with `includePrivate: true`).
- *(Machine-local paths live in `.palim.local.yaml`; on a new machine run `palim-unity link --game-dir "<path>"`.)*

## 3. Attach-First Runtime Testing Workflow

Avoid cold-launching Unity for every probe. Follow the **attach-first loop**:

1. **Launch once and keep open** (auto-syncs `dev_mcp.port` in `BepInEx/config/com.palim.devmcp.cfg`):
   ```powershell
   .\palim.cmd test --launch --kill-existing --keep-open --smoke --check-log
   ```
2. **Attach for iterative probes & test scripts** (no `--launch`; fast-fails in `<5s` if DevMCP is closed, and validates `--script` syntax + `run_test(client)` signature before launch):
   ```powershell
   .\palim.cmd test --script tests/test_smoke_example.py --check-log
   .\palim.cmd test --script tests/my_feature_test.py --screenshot tests/shot.png --check-log
   .\palim.cmd test --script tests/my_feature_test.py --screenshot tests/crop.png --crop 100,50,640,360 --check-log
   ```
3. **Relaunch only after rebuilding the C# DLL:**
   ```powershell
   .\palim.cmd build --kill-existing; if ($LASTEXITCODE -eq 0) { .\palim.cmd test --launch --kill-existing --keep-open --script tests/my_feature_test.py --check-log }
   ```

> **Important:** `--smoke` verifies **DevMCP connectivity only**, NOT mod mechanics. Real verification requires `--script` assertions + `--check-log` (audits both `BepInEx/LogOutput.log` and Unity `Player.log` for errors and `*Exception`). Passing `--screenshot` automatically upgrades the default `640x360` spectator window to `1280x720` unless `--window-size` is explicitly overridden.

## 4. Objective Visual Verification (`screenshot_metrics`)

For camera, rendering, lighting, shader, vignette, or UI changes, combine deterministic Python pixel metrics with PNG inspection:

```python
from pathlib import Path
from core.testing.screenshot_metrics import analyze_png, diff_png, crop_png

before = Path("tests/before.png")
after = Path("tests/after.png")
client.take_screenshot(save_local_path=before)
# ... trigger visual state change ...
client.take_screenshot(save_local_path=after)

metrics = analyze_png(after)        # width, height, mean_luminance, mean_rgb, color_cast_delta, non_black_ratio
delta = diff_png(before, after)     # changed_pixel_ratio, mean_abs_diff, luminance_delta, identical
assert not delta["identical"], "Frame did not change visually"
assert delta["changed_pixel_ratio"] > 0.05
```

- Always open the saved PNG to inspect actual rendering (clipping, alignment, tints, overlays).
- If the PNG was not inspected or the model lacks vision, never claim the visuals are fine — explicitly report `"not visually verified"`.

## 5. DevMCP Tool-Schema Cheat Sheet (`palim-devmcp`)

Get the IDE stdio bridge snippet (`mcp_config.json`, auto-reconnects across game restarts):
```powershell
.\palim.cmd mcp --print-config
```

**`execute_script` / `unity_evaluate_expression` contract (reflection chain evaluator, NOT Roslyn):**
- **Works:** member/method chains (`return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;`), property/field assignment (`UnityEngine.Time.timeScale = 1.0f`), vars from member calls (`var go = UnityEngine.GameObject.Find("Player"); return go.name;`), generic static calls (`UnityEngine.Object.FindObjectsOfType<UnityEngine.Camera>()`).
- **Fails:** `new ...` constructors, operators (`+`, `&&`, `||`, `?:`, `==`, `!=`), `if`/`for`/`foreach`, lambdas/LINQ, bare literal vars (`var x = 10;`).

**Exact tool parameter names (do not guess):**
- `execute_script`: `code` (required), `timeout` (ms, default 5000, max 30000) — or quick CLI: `.\palim.cmd eval "<expr>"`
- `unity_evaluate_expression`: `expression` (required)
- `get_logs`: `count` (1..1000), `filter`, `level` (`"all"|"error"|"warning"`); `unity_clear_logs`: `{}`
- `unity_get_game_info` / `unity_get_scene_info` / `unity_get_time_info`: `{}`
- `get_scene_tree`: `depth` (1..5, default 2), `filter`, `activeOnly`
- `inspect_obj`: `path` or `instanceId`, `componentType`, `componentIndex`, `includePrivate`
- `unity_find_game_object`: `path` or `instanceId`, `includeChildren`
- `unity_list_components`: `path` or `instanceId`
- `unity_inspect_component`: `componentType` (required), `path` or `instanceId` (aliases: `gameObjectPath`/`gameObjectId`), `componentIndex`, `includePrivate`
- `unity_set_property`: `propertyName` (required), `value` (required string), `path` or `instanceId`, `componentType`, `componentIndex`
- `unity_invoke_method`: `methodName` (required), `arguments` (string[]), `path` or `instanceId`, `componentType`, `componentIndex`
- `unity_toggle_behaviour`: `componentType` (required), `enabled` (required bool), `path` or `instanceId`, `componentIndex`
- `unity_find_objects_of_type`: `typeName` (required), `includeInactive`, `nameFilter`, `nearPosition` (`"x,y,z"` or `"x,y"`), `radius`, `layer` (name or 0..31), `limit` (1..500, default 50)
- `unity_inspect_lighting`: `includeInactive`, `limit` (returns built-in `Light`, URP `Light2D`, `Volume`, `SortingLayer`, `RenderSettings`)
- `unity_get_physics_layers`: `includeEmpty`, `includeMatrix` (returns layers 0..31 + 2D/3D collision matrix)
- `unity_find_resources`: `typeName` (default `"GameObject"`), `nameFilter`, `includeSceneObjects` (default `false`), `limit` (discovers prefabs/assets in memory without decompiled sources)
- `unity_send_input`: `action` (required: `"key_press"|"key_down"|"key_up"|"mouse_click"|"mouse_down"|"mouse_up"|"mouse_move"|"mouse_scroll"|"clear"|"status"`), `key`, `button` (0..6), `x`, `y`, `scrollX`, `scrollY`, `holdFrames` (1..600), `timeoutSeconds` (safety auto-release TTL)
- `unity_load_scene`: `sceneName` (string) or `buildIndex` (int), `additive` (bool) — **NOT** `sceneIndex`
- `take_screenshot`: `saveToFile` (optional path inside game root); returns base64 PNG
- `unity_list_assemblies`: `filter`, `includeSystem`; `unity_list_types`: `assemblyName` (required), `namespace`, `nameFilter`, `typeKind`, `baseType`, `limit`
- `unity_get_type_info`: `typeName` (required), `includePrivate`, `includeInherited`
- `unity_set_time_scale`: `timeScale` (required); `unity_cursor_control`: `visible`, `lockState` (`"None"|"Locked"|"Confined"`)
- `unity_set_transform`: `path` or `instanceId`, `position`, `localPosition`, `rotation`, `localRotation`, `scale` (`"x,y,z"`)
- `unity_inspect_material`: `path` or `instanceId`, `materialIndex`
- `unity_instantiate_object` (`path`/`instanceId` or `sourceGameObjectPath`/`sourceGameObjectId`, `position`, `newName`), `unity_create_primitive` (`type`, `name`, `position`, `scale`), `unity_destroy_object` (`path`/`instanceId`, `componentType`)
- `unity_add_game_knowledge` / `unity_get_game_knowledge` / `unity_get_game_summary`
- `unity_set_pseudocode_path` / `unity_search_pseudocode` / `unity_read_pseudocode_file`

## 6. Anti-Confirmation-Bias & Verification Rules

- On any failed assertion, classify `test bug` vs `mod/contract defect` before editing assertions; never loosen thresholds to get a green run.
- Never replace user-input tests with a single synthetic C# method call (e.g. calling `Jump()` once) and claim gameplay/input works; require multi-frame runtime verification and clean `--check-log` (`LogOutput.log` + `Player.log`).
- Any `ERR:` in diagnostic output or unverified assertion fails verification.

## 7. Indexing & Knowledge Base Refresh

```powershell
.\palim.cmd index
.\palim.cmd sync --no-ai
.\palim.cmd render
.\palim.cmd inspect <TypeName>
.\palim.cmd decompile <TypeName>
```
