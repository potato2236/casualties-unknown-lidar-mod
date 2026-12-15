---
trigger: model_decision
description: "Routing for the game knowledge base under docs/game-internals/, compact CLI type inspection, and reflection/Harmony visibility rules"
---

# Game Knowledge Base Routing (CasualtiesUnknown)

Before reading large doc dumps or decompiling manually, follow this compact lookup order:

1. Read `docs/game-internals/OVERVIEW-LLM.md` (if present) for engine version, 2D/3D physics, URP/rendering pipeline, and physics layers.
2. Query individual types first via `.\palim.cmd inspect <TypeName>` / `./palim inspect <TypeName>` or `.\palim.cmd decompile <TypeName>` / `./palim decompile <TypeName>`.
3. Use the category routing table under `docs/game-internals/` when surveying subsystems:

| Подсистема / Раздел | Справочник (`docs/game-internals/`) | Типов |
|---|---|---:|
| `core/part-01.md` | `docs/game-internals/core/part-01.md` | 40 |
| `core/part-02.md` | `docs/game-internals/core/part-02.md` | 40 |
| `core/part-03.md` | `docs/game-internals/core/part-03.md` | 40 |
| `core/part-04.md` | `docs/game-internals/core/part-04.md` | 40 |
| `core/part-05.md` | `docs/game-internals/core/part-05.md` | 40 |
| `core/part-06.md` | `docs/game-internals/core/part-06.md` | 40 |
| `core/part-07.md` | `docs/game-internals/core/part-07.md` | 40 |
| `core/part-08.md` | `docs/game-internals/core/part-08.md` | 40 |
| `core/part-09.md` | `docs/game-internals/core/part-09.md` | 25 |

- Machine type catalog (no hyperlinks): `docs/game-internals/INDEX-LLM.md`.
- Human overview and global singleton table: `docs/game-internals/README.md`.
- **Access Modifiers & `static`:** Check `[public]` vs `[non-public, reflection/Harmony only]` and `static` tags in `docs/game-internals/`. Never access non-public members (`private`, `protected`, `internal`) directly or via `nameof(...)` in C# — use string names in `[HarmonyPatch(typeof(Target), "MethodName")]`, `HarmonyLib.AccessTools`, or reflection.
- **Immediate Recovery on `CS1061` / `CS0117`:** Do not guess member signatures from incomplete summaries — verify the exact signature and visibility immediately via `palim decompile <TypeName>` / `ilspycmd` on `Assembly-CSharp.dll` (or DevMCP `unity_get_type_info` with `includePrivate: true`).
