---
trigger: glob
globs: "src/**/*.cs, src/**/*.csproj"
description: "C# coding standards, BepInEx 5, Harmony patch rules, safe I/O, type verification, and runtime/visual verification gates for CasualtiesUnknown"
---

# C# Architecture & Modding Standards (`src/`)

- **Project Map & Target Framework (`netstandard2.1`):** Read `src/ARCHITECTURE.md` before editing `src/`; update it only when files are added, removed, renamed, or subsystem boundaries change (`1 file = 1 line`). `.csproj` references `UnityEngine*.dll` and `Unity.*.dll` (URP `Light2D`, `Volume`, `TextMeshPro`, etc.) directly from `*_Data/Managed` — use strongly typed APIs instead of fragile reflection whenever the assembly is present (for `net35`, stay within `.NET 3.5` APIs).
- **Modularity (1 feature = 1 folder):** Keep `Plugin.cs` strictly as the entry point (`Awake`, config binding, service registration, Harmony bootstrap). Place each feature in `src/Features/<FeatureName>/` with a local `README.md`.
- **Thin Static Harmony Patches:** `[HarmonyPatch]` classes only intercept game calls and delegate to services; add a brief `/// <summary>` above each patch. **All Harmony handler methods (`Prefix`, `Postfix`, `Transpiler`, `Finalizer`) MUST be `static`** (non-static patch methods fail to apply or crash at runtime).
- **No Unverified `CompareTag()` Calls:** Never call `CompareTag("...")` with unverified or guessed tag strings — Unity throws a `UnityException` at runtime for undefined tags. Verify tags in live scene inspection first, or prefer component checks, physics layers, or `gameObject.name`.
- **Type Verification (`palim inspect` / `palim decompile` / `ilspycmd`):** On the first `CS1061` or `CS0117` compiler error, stop guessing from summaries and inspect the real type in `Assembly-CSharp.dll` via `palim decompile <TypeName>` / `ilspycmd` or DevMCP `unity_get_type_info` (`includePrivate: true`).
- **Assembly Inspection Boundary:** Inspect and hook only the game's own assemblies (`Assembly-CSharp.dll` and Unity runtime DLLs); never decompile or copy closed third-party mods from `BepInEx/plugins/`.
- **Configuration & Decomposition:** Expose tunables via `Config.Bind(...)` and keep methods `<= 30-40` lines.
- **Unity / BepInEx 5 Lifecycle:** Attach persistent `MonoBehaviour` components to `BepInEx.Bootstrap.Chainloader.ManagerObject` (or `DontDestroyOnLoad` with `HideFlags.HideAndDontSave`); keep `HideManagerGameObject = true` in `BepInEx/config/BepInEx.cfg`.
- **Safe File I/O:** Build paths with `BepInEx.Paths`, `Path.Combine`, and `Directory.CreateDirectory`; enforce path traversal checks via `Path.GetFullPath` + `StartsWith(basePath)`.
- **Visual Gate & Deterministic Pixel Metrics:** Whenever `src/` edits affect camera, rendering, shaders, vignette, lighting, UI overlays, or tile/chunk visibility, capture a frame via `take_screenshot` or `--screenshot <path>.png`, assert objective metrics with `core.testing.screenshot_metrics` (`analyze_png` / `diff_png`), and open the PNG to verify actual rendered output. If the PNG was not inspected or the model lacks vision, never claim the screenshot looks right — report `"not visually verified"`.
- **Strict Runtime Verification Gate:** Never declare visual or gameplay fixes complete without running `palim test` + `--check-log` (verifying both `BepInEx/LogOutput.log` and Unity `Player.log`) + screenshot/metric or multi-frame runtime verification. Never rely solely on a single synthetic method call (such as invoking `Jump()` once) as proof of working gameplay or input.
- **Anti-Confirmation-Bias Test Discipline:**
  - On any failed assertion, classify the root cause first (`test bug` vs `mod/contract defect`); never weaken thresholds or rewrite assertions to match broken output just to force a green run.
  - Never substitute user-input verification (keyboard/mouse/wheel events) with direct internal C# method calls without explicitly noting that user input itself remains unverified.
  - Any `ERR:` diagnostic output or unverified assertion fails the check.
