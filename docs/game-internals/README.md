# База знаний CasualtiesUnknown (`docs/game-internals/`)

Справочная документация по внутреннему устройству, типам, полям и методам игры *CasualtiesUnknown* для разработки модов на базе **BepInEx 5** и **Harmony**.

Индексировано типов: **345** (разделов: **1**, файлов: **9**). Машинный реестр без гиперссылок для нейросетей вынесен в [INDEX-LLM.md](INDEX-LLM.md), краткая сводка рантайма — в [OVERVIEW-LLM.md](OVERVIEW-LLM.md).

> [!WARNING]
> **Модификаторы доступа, `static` и запрет прямого доступа к non-public членам:**
> - Члены с пометкой `[non-public, reflection/Harmony only]` (`private`, `protected`, `internal`) **нельзя** вызывать напрямую в C# или передавать в `nameof(...)` — это приводит к ошибкам компиляции `CS0117` / `CS1061`. Используйте строковые имена в `[HarmonyPatch(typeof(Type), "MethodName")]`, `HarmonyLib.AccessTools` или рефлексию.
> - Учитывайте флаг `static` (`[public static]` / `[non-public static, ...]`) при выборе способа вызова и наличии `__instance` в Harmony-патчах.
> - При первых ошибках `CS1061` или `CS0117` не гадайте по справочнику — немедленно сверьте реальную сигнатуру через `ilspycmd` (или `unity_get_type_info` с `includePrivate: true`).

## Карта тематических справочников

| Раздел / Файл | Типов | Описание подсистемы |
|---|:---:|---|
| [core/part-01.md](core/part-01.md) | 40 | Справочник подсистемы. |
| [core/part-02.md](core/part-02.md) | 40 | Справочник подсистемы. |
| [core/part-03.md](core/part-03.md) | 40 | Справочник подсистемы. |
| [core/part-04.md](core/part-04.md) | 40 | Справочник подсистемы. |
| [core/part-05.md](core/part-05.md) | 40 | Справочник подсистемы. |
| [core/part-06.md](core/part-06.md) | 40 | Справочник подсистемы. |
| [core/part-07.md](core/part-07.md) | 40 | Справочник подсистемы. |
| [core/part-08.md](core/part-08.md) | 40 | Справочник подсистемы. |
| [core/part-09.md](core/part-09.md) | 25 | Справочник подсистемы. |

---

## Глобальные синглтоны и точки доступа

| Класс | Поле доступа | Файл C# | Назначение / Описание |
|---|---|---|---|
| [BlueHeart](core/part-01.md#blueheart) | `main` | `BlueHeart.cs` | [public static] Field of type `BlueHeart`. |
| [CoUtils](core/part-02.md#coutils) | `instance` | `CoUtils.cs` | [public static] Property of type `CoUtils`. |
| [ConsoleScript](core/part-02.md#consolescript) | `instance` | `ConsoleScript.cs` | [public static] Field of type `ConsoleScript`. |
| [EndLabScript](core/part-03.md#endlabscript) | `instance` | `EndLabScript.cs` | [public static] Field of type `EndLabScript`. |
| [FluidManager](core/part-04.md#fluidmanager) | `main` | `FluidManager.cs` | [public static] Field of type `FluidManager`. |
| [GlobalDark](core/part-04.md#globaldark) | `main` | `GlobalDark.cs` | [public static] Field of type `GlobalDark`. |
| [LiquidTransfer](core/part-05.md#liquidtransfer) | `instance` | `LiquidTransfer.cs` | [public static] Field of type `LiquidTransfer`. |
| [MenuParallax](core/part-05.md#menuparallax) | `instance` | `MenuParallax.cs` | [public static] Field of type `MenuParallax`. |
| [MinigameBase](core/part-06.md#minigamebase) | `main` | `MinigameBase.cs` | [public static] Field of type `MinigameBase`. |
| [MoodleManager](core/part-06.md#moodlemanager) | `main` | `MoodleManager.cs` | [public static] Field of type `MoodleManager`. |
| [MusicManager](core/part-06.md#musicmanager) | `main` | `MusicManager.cs` | [public static] Field of type `MusicManager`. |
| [Observer](core/part-06.md#observer) | `main` | `Observer.cs` | [public static] Field of type `Observer`. |
| [PauseHandler](core/part-06.md#pausehandler) | `main` | `PauseHandler.cs` | [public static] Field of type `PauseHandler`. |
| [PlayerCamera](core/part-06.md#playercamera) | `main` | `PlayerCamera.cs` | [public static] Field of type `PlayerCamera`. |
| [PreRunScript](core/part-06.md#prerunscript) | `instance` | `PreRunScript.cs` | [public static] Field of type `PreRunScript`. |
| [RPCManager](core/part-06.md#rpcmanager) | `instance` | `RPCManager.cs` | [public static] Field of type `RPCManager`. |
| [ScannerScript](core/part-07.md#scannerscript) | `main` | `ScannerScript.cs` | [public static] Field of type `ScannerScript`. |
| [SettingsMenu](core/part-07.md#settingsmenu) | `instance` | `SettingsMenu.cs` | [public static] Field of type `SettingsMenu`. |
| [SteamManager](core/part-08.md#steammanager) | `instance` | `SteamManager.cs` | [public static] Field of type `SteamManager`. |
| [TutorialHandler](core/part-08.md#tutorialhandler) | `main` | `TutorialHandler.cs` | [public static] Field of type `TutorialHandler`. |

---

## Каталог типов для нейросетей

Полный машинный реестр всех 345 типов без гиперссылочной разметки: [INDEX-LLM.md](INDEX-LLM.md).
