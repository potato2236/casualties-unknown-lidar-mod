---
name: first-run
description: Onboards a mod project for CasualtiesUnknown, syncs the Turn-1 brief, checks environment health via doctor, connects DevMCP, and sets up deterministic test-scene hooks.
---

# First Run & Environment Check (CasualtiesUnknown)

Load this skill during initial onboarding, when the user asks how to get started, or when verifying that the workspace and test harness work.

## Capability Boundaries (Communicate Honestly)

- **Supported Stack:** **Unity Mono + BepInEx 5** only. If `doctor` exits with code `2` (`UNSUPPORTED`), clearly inform the user that the game cannot be modded with the current Palim: Unity stack.
- **Live C# Evaluator (`execute_script` / `unity_evaluate_expression`):** Reflection chain evaluator (`Type.Member.Method()`), **NOT a Roslyn compiler**. Constructors (`new ...`), operators (`+`, `&&`, `||`, `?:`, `==`), loops, lambdas/LINQ, and bare literal variables (`var x = 10;`) are unsupported. Put real logic in `src/` and compile via `build`.
- **No C# Hot-Reload:** Harmony patches do not hot-reload at runtime; C# edits require rebuilding with `build --kill-existing` and relaunching the game.

## Onboarding Checklist

1. **Turn-1 Brief Sync (`PALIM_BRIEF.md`):**
   - Read `PALIM_BRIEF.md` first.
   - As soon as the user states mod requirements or acceptance criteria, sync a concise structured acceptance checklist into `PALIM_BRIEF.md` on Turn 1 so requirements survive chat resets and context compactions.
2. **Verify Environment Health:**
   - PowerShell: `.\palim.cmd doctor`
   - Git Bash: `./palim doctor`
   - Fix missing local setup steps yourself when safe (`link`, `index`, `deploy-devmcp`) or guide the user (e.g., installing BepInEx 5).
3. **Connect Live Debug MCP:**
   - If `Palim.DevMcp` tools are not registered in the IDE yet, run `.\palim.cmd mcp --print-config` (or `./palim mcp --print-config`) and provide the `mcp_config.json` snippet.
4. **Use Compact Game Internals First:**
   - Read `docs/game-internals/OVERVIEW-LLM.md` first (2D/3D physics, Unity/URP version, layers).
   - Use `palim inspect <TypeName>` and `palim decompile <TypeName>` for targeted type lookups before opening large `docs/game-internals/` part dumps.
5. **Run First Build & Smoke Check, Then Persist Test Hooks:**
   ```powershell
   .\palim.cmd build --kill-existing
   .\palim.cmd test --launch --kill-existing --script tests/test_smoke_example.py --check-log
   ```
   - Once you discover deterministic scene-entry and readiness expressions via DevMCP (`unity_get_scene_info`, `get_scene_tree`), persist them in `palim.profile.yaml` under `testing.start_scene_csharp` and `testing.ready_check_csharp` so test scripts do not duplicate scene-loading boilerplate.
6. **Start Feature Implementation:**
   - Check `src/ARCHITECTURE.md` and `docs/game-internals/INDEX-LLM.md`, then implement the first feature under `src/Features/<FeatureName>/`.
