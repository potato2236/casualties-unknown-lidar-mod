# Part 02 (`core/part-02.md`)

> Справочник подсистемы игры.
>
> **Примечание по доступу:** члены с пометкой `[non-public, reflection/Harmony only]` недоступны для прямых вызовов и `nameof(...)` в C# — используйте строковые имена в `[HarmonyPatch]` или `AccessTools` / рефлексию.

## Содержание

CampfireAnimation • CargoDrillPod • CargoMinigame • CaveTickSpawner • CaveTicks • CeilingTurret • ChilledLimb • ChunkScript • Climbable • ClimbableGrabInfo • CoUtils • CoUtils+TimedOpState • CoilScript • ColdModifier • ColdPuffScript • Command • Command+Action • ConsoleScript • ConsoleScript+RepeatCommandArgs • ConsoleSettings • Container • ContainerUnloader • CorpseScript • CosmeticDoor • CraftingCourse • CraftingCourse+SceneEntity • CraftingQuality • CrystalBehaviour • CrystalBlinding • CrystalBurning • CrystalDeathAnimation • CrystalDripping • CrystalEMP • CrystalEffect • CrystalElectric • CrystalEnemy • CrystalFragile • CrystalGravity • CrystalHealing • CrystalIrradiated

---

### `CampfireAnimation` (`CampfireAnimation.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 7, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `fireSprites` (`Sprite[]`, `CampfireAnimation.fireSprites`) — Field of type `Sprite[]`.
  - [non-public, reflection/Harmony only] `index` (`float`, `CampfireAnimation.index`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `light` (`UnityEngine.Rendering.Universal.Light2D`, `CampfireAnimation.light`) — Field of type `Light2D`.
  - [non-public, reflection/Harmony only] `parentRend` (`SpriteRenderer`, `CampfireAnimation.parentRend`) — Field of type `SpriteRenderer`.
  - [public] `relativePos` (`Vector3`, `CampfireAnimation.relativePos`) — Field of type `Vector3`.
  - [non-public, reflection/Harmony only] `rend` (`SpriteRenderer`, `CampfireAnimation.rend`) — Field of type `SpriteRenderer`.
  - [public] `upwardsParentOffset` (`float`, `CampfireAnimation.upwardsParentOffset`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CampfireAnimation.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CampfireAnimation.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CampfireAnimation.Update()` -> `void` — Returns `void`.

### `CargoDrillPod` (`CargoDrillPod.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 2, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `CargoDrillPod.bld`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `CargoDrillPod.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `cam` (`PlayerCamera { get; }`, `CargoDrillPod.cam`) — Property of type `PlayerCamera`.
  - [non-public, reflection/Harmony only] `didReady` (`bool`, `CargoDrillPod.didReady`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `started` (`bool`, `CargoDrillPod.started`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `CargoDrillPod.#ctor()` -> `void` — Returns `void`.
  - [public] `CargoDrillPod.OnUse()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CargoDrillPod.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CargoDrillPod.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CargoDrillPod.get_body()` -> `Body` — Returns `Body`.
  - [non-public, reflection/Harmony only] `CargoDrillPod.get_cam()` -> `PlayerCamera` — Returns `PlayerCamera`.
- **Связи:** `Body`, `BuildingEntity`, `Locale`, `PlayerCamera`, `Sound`, `Talker`, `Utils`

### `CargoMinigame` (`CargoMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 10, properties: 0, methods: 9.
- **Поля:**
  - [non-public, reflection/Harmony only] `cargo` (`RectTransform`, `CargoMinigame.cargo`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `clamps` (`List<RectTransform>`, `CargoMinigame.clamps`) — Field of type `List<RectTransform>`.
  - [non-public, reflection/Harmony only] `clampsDone` (`int`, `CargoMinigame.clampsDone`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `held` (`RectTransform`, `CargoMinigame.held`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `heldOffset` (`Vector2`, `CargoMinigame.heldOffset`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `hoses` (`List<RectTransform>`, `CargoMinigame.hoses`) — Field of type `List<RectTransform>`.
  - [non-public, reflection/Harmony only] `index` (`int`, `CargoMinigame.index`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `CargoMinigame.limb`) — Field of type `Limb`.
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `CargoMinigame.source`) — Field of type `AudioSource`.
  - [public] `stage` (`int`, `CargoMinigame.stage`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `CargoMinigame.#ctor(Limb)` -> `void` — Returns `void` (Limb limb).
  - [public] `CargoMinigame.CanExit()` -> `bool` — Returns `bool`.
  - [public] `CargoMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `CargoMinigame.HandRotOffset()` -> `float` — Returns `float`.
  - [public] `CargoMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `CargoMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `CargoMinigame.PhysicsUpdate(float)` -> `void` — Returns `void` (float deltaTime).
  - [public] `CargoMinigame.Start()` -> `void` — Returns `void`.
  - [public] `CargoMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `Body`, `Limb`, `Minigame`, `MinigameBase`, `Sound`

### `CaveTickSpawner` (`CaveTickSpawner.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `started` (`bool`, `CaveTickSpawner.started`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `CaveTickSpawner.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CaveTickSpawner.OnTriggerEnter2D(Collider2D)` -> `void` — Returns `void` (Collider2D other).
  - [non-public, reflection/Harmony only] `CaveTickSpawner.SpawnSpiders()` -> `IEnumerator` — Returns `IEnumerator`.
  - [non-public, reflection/Harmony only] `CaveTickSpawner.Update()` -> `void` — Returns `void`.
- **Связи:** `Sound`, `WorldGeneration`

### `CaveTicks` (`CaveTicks.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 1.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `CaveTicks.#ctor()` -> `void` — Returns `void`.

### `CeilingTurret` (`CeilingTurret.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 15, properties: 1, methods: 7.
- **Поля:**
  - [public] `alwaysSee` (`bool`, `CeilingTurret.alwaysSee`) — Field of type `bool`.
  - [public] `barrelAnimCurve` (`AnimationCurve`, `CeilingTurret.barrelAnimCurve`) — Field of type `AnimationCurve`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `CeilingTurret.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `CeilingTurret.build`) — Field of type `BuildingEntity`.
  - [public] `damageMultiplier` (`float`, `CeilingTurret.damageMultiplier`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `desiredAngle` (`float`, `CeilingTurret.desiredAngle`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `gunAngle` (`float`, `CeilingTurret.gunAngle`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `gunVelocity` (`float`, `CeilingTurret.gunVelocity`) — Field of type `float`.
  - [public] `lights` (`SpriteRenderer`, `CeilingTurret.lights`) — Field of type `SpriteRenderer`.
  - [public] `lowerGun` (`Transform`, `CeilingTurret.lowerGun`) — Field of type `Transform`.
  - [non-public static, reflection/Harmony only] `minBodyVelocty` (`float`, `CeilingTurret.minBodyVelocty`) — Field of type `float`.
  - [public] `openLight` (`UnityEngine.Rendering.Universal.Light2D`, `CeilingTurret.openLight`) — Field of type `Light2D`.
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `CeilingTurret.source`) — Field of type `AudioSource`.
  - [non-public, reflection/Harmony only] `timeSawMovement` (`float`, `CeilingTurret.timeSawMovement`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `timeSinceShot` (`float`, `CeilingTurret.timeSinceShot`) — Field of type `float`.
  - [public] `upperGun` (`Transform`, `CeilingTurret.upperGun`) — Field of type `Transform`.
- **Harmony-точки:**
  - [public] `CeilingTurret.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CeilingTurret.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CeilingTurret.OnBecameInvisible()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CeilingTurret.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CeilingTurret.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CeilingTurret.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CeilingTurret.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `BuildingEntity`, `FireInfo`, `PlayerCamera`, `Sound`, `TurretScript`

### `ChilledLimb` (`ChilledLimb.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `lim` (`Limb`, `ChilledLimb.lim`) — Field of type `Limb`.
  - [public] `maxTime` (`float`, `ChilledLimb.maxTime`) — Field of type `float`.
  - [public] `timeLeft` (`float`, `ChilledLimb.timeLeft`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ChilledLimb.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ChilledLimb.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ChilledLimb.Update()` -> `void` — Returns `void`.
- **Связи:** `Limb`

### `ChunkScript` (`ChunkScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 7.
- **Поля:**
  - [public] `containedEntities` (`List<ISimEntity>`, `ChunkScript.containedEntities`) — Field of type `List<ISimEntity>`.
  - [non-public, reflection/Harmony only] `hasRandomized` (`bool`, `ChunkScript.hasRandomized`) — Field of type `bool`.
  - [public] `pos` (`Vector2Int`, `ChunkScript.pos`) — Field of type `Vector2Int`.
  - [public] `renderer` (`UnityEngine.Tilemaps.TilemapRenderer`, `ChunkScript.renderer`) — Field of type `TilemapRenderer`.
- **Harmony-точки:**
  - [public] `ChunkScript.#ctor()` -> `void` — Returns `void`.
  - [public] `ChunkScript.AddEntity(ISimEntity)` -> `void` — Returns `void` (ISimEntity entity).
  - [non-public, reflection/Harmony only] `ChunkScript.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ChunkScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ChunkScript.RandomizeTiles()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `ChunkScript.RemoveEntity(ISimEntity)` -> `void` — Returns `void` (ISimEntity entity).
  - [non-public, reflection/Harmony only] `ChunkScript.Update()` -> `void` — Returns `void`.
- **Связи:** `ISimEntity`

### `Climbable` (`Climbable.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 10, properties: 0, methods: 7.
- **Поля:**
  - [public static] `allClimbables` (`List<Climbable>`, `Climbable.allClimbables`) — Field of type `List<Climbable>`.
  - [public] `autoSet` (`bool`, `Climbable.autoSet`) — Field of type `bool`.
  - [public] `bounds` (`Bounds`, `Climbable.bounds`) — Field of type `Bounds`.
  - [public] `climbSounds` (`AudioClip[]`, `Climbable.climbSounds`) — Field of type `AudioClip[]`.
  - [public] `downwardsVelocity` (`float`, `Climbable.downwardsVelocity`) — Field of type `float`.
  - [public] `lastStartedClimbing` (`float`, `Climbable.lastStartedClimbing`) — Field of type `float`.
  - [public] `localPoints` (`bool`, `Climbable.localPoints`) — Field of type `bool`.
  - [public] `points` (`List<Vector2>`, `Climbable.points`) — Field of type `List<Vector2>`.
  - [non-public, reflection/Harmony only] `segmentLengths` (`List<float>`, `Climbable.segmentLengths`) — Field of type `List<float>`.
  - [public] `totalLength` (`float`, `Climbable.totalLength`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `Climbable.#ctor()` -> `void` — Returns `void`.
  - [public] `Climbable.CalculateTotalLength()` -> `void` — Returns `void`.
  - [public static] `Climbable.GetClosestClimbable(Vector2)` -> `Climbable` — Returns `Climbable` (Vector2 playerPos).
  - [public] `Climbable.GetGrabInfo(Vector2)` -> `ClimbableGrabInfo` — Returns `ClimbableGrabInfo` (Vector2 worldPos).
  - [public] `Climbable.GetPositionAtDistance(float)` -> `Vector2` — Returns `Vector2` (float dist).
  - [public] `Climbable.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Climbable.Start()` -> `void` — Returns `void`.
- **Связи:** `ClimbableGrabInfo`

### `ClimbableGrabInfo` (`ClimbableGrabInfo.cs`) [public]
- **Роль:** Struct; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public] `distanceToPlayer` (`float`, `ClimbableGrabInfo.distanceToPlayer`) — Field of type `float`.
  - [public] `pathDistance` (`float`, `ClimbableGrabInfo.pathDistance`) — Field of type `float`.
  - [public] `position` (`Vector2`, `ClimbableGrabInfo.position`) — Field of type `Vector2`.
- **Harmony-точки:** нет.

### `CoUtils` (`CoUtils.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 1, methods: 14.
- **Поля:**
  - [non-public static, reflection/Harmony only] `_inst` (`CoUtils`, `CoUtils._inst`) — Field of type `CoUtils`.
  - [non-public, reflection/Harmony only] `activeOps` (`Dictionary<string,CoUtils.TimedOpState>`, `CoUtils.activeOps`) — Field of type `Dictionary<string,CoUtils.TimedOpState>`.
  - [public static] `instance` (`CoUtils { get; }`, `CoUtils.instance`) — Property of type `CoUtils`.
- **Harmony-точки:**
  - [public] `CoUtils.#ctor()` -> `void` — Returns `void`.
  - [public] `CoUtils.AddDuration(string,float)` -> `bool` — Returns `bool` (string id, float delta).
  - [non-public, reflection/Harmony only] `CoUtils.Awake()` -> `void` — Returns `void`.
  - [public] `CoUtils.CancelAll()` -> `void` — Returns `void`.
  - [public] `CoUtils.DoTimedOp(string,Action,float)` -> `void` — Returns `void` (string id, Action operation, float duration).
  - [public] `CoUtils.DurationOf(string)` -> `float` — Returns `float` (string id).
  - [public] `CoUtils.HighestDurationOf(string)` -> `float` — Returns `float` (string id).
  - [non-public, reflection/Harmony only] `CoUtils.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CoUtils.OnSceneChanged(UnityEngine.SceneManagement.Scene,UnityEngine.SceneManagement.Scene)` -> `void` — Возвращает `void` (UnityEngine.SceneManagement.Scene oldScene, UnityEngine.SceneManagement.Scene newScene).
  - [public] `CoUtils.ReduceDuration(string,float)` -> `bool` — Returns `bool` (string id, float amount).
  - [public] `CoUtils.SetDuration(string,float)` -> `bool` — Returns `bool` (string id, float duration).
  - [public] `CoUtils.Stop(string)` -> `bool` — Returns `bool` (string id).
  - [non-public, reflection/Harmony only] `CoUtils.TimedOperationCoroutine(string,Action,CoUtils.TimedOpState)` -> `IEnumerator` — Returns `IEnumerator` (string id, Action operation, CoUtils.TimedOpState state).
  - [public static] `CoUtils.get_instance()` -> `CoUtils` — Returns `CoUtils`.
- **Связи:** `CoUtils+TimedOpState`, `Command+Action`

### `CoUtils+TimedOpState` (`CoUtils.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `maxHad` (`float`, `CoUtils+TimedOpState.maxHad`) — Field of type `float`.
  - [public] `remaining` (`float`, `CoUtils+TimedOpState.remaining`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CoUtils+TimedOpState.#ctor()` -> `void` — Returns `void`.

### `CoilScript` (`CoilScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 5.
- **Поля:**
  - [public] `cooldown` (`float`, `CoilScript.cooldown`) — Field of type `float`.
  - [public] `light` (`UnityEngine.Rendering.Universal.Light2D`, `CoilScript.light`) — Field of type `Light2D`.
  - [public] `part` (`ParticleSystem`, `CoilScript.part`) — Field of type `ParticleSystem`.
- **Harmony-точки:**
  - [public] `CoilScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CoilScript.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CoilScript.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `CoilScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public] `CoilScript.Shock(Limb)` -> `void` — Returns `void` (Limb limb).
- **Связи:** `Body`, `Limb`, `PlayerCamera`, `Shaker`, `Sound`

### `ColdModifier` (`ColdModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `ColdModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `ColdModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `ColdModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `ColdPuffScript` (`ColdPuffScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 4.
- **Поля:**
  - [public] `blown` (`bool`, `ColdPuffScript.blown`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `ColdPuffScript.build`) — Field of type `BuildingEntity`.
  - [public] `openSprite` (`Sprite`, `ColdPuffScript.openSprite`) — Field of type `Sprite`.
- **Harmony-точки:**
  - [public] `ColdPuffScript.#ctor()` -> `void` — Returns `void`.
  - [public] `ColdPuffScript.Blow()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ColdPuffScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ColdPuffScript.Update()` -> `void` — Returns `void`.
- **Связи:** `BuildingEntity`, `Locale`, `PlayerCamera`, `Sound`, `Talker`, `Utils`

### `Command` (`Command.cs`) [public]
- **Роль:** Class (: `object`); fields: 6, properties: 0, methods: 2.
- **Поля:**
  - [public] `action` (`Command.Action`, `Command.action`) — Field of type `Command.Action`.
  - [public] `argAutofill` (`Dictionary<int,List<string>>`, `Command.argAutofill`) — Field of type `Dictionary<int,List<string>>`.
  - [public] `argDescription` (`ValueTuple<string,string>[]`, `Command.argDescription`) — Field of type `ValueTuple<string,string>[]`.
  - [public] `custom` (`bool`, `Command.custom`) — Field of type `bool`.
  - [public] `description` (`string`, `Command.description`) — Field of type `string`.
  - [public] `name` (`string`, `Command.name`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `Command.#ctor(string,string,Command.Action,Dictionary<int,List<string>>,ValueTuple<string,string>[])` -> `void` — Returns `void` (string name, string description, Command.Action action, Dictionary<int,List<string>> argAutofill, ValueTuple<string,string>[] argDescription).
  - [public] `Command.GetShortDescription(bool)` -> `string` — Returns `string` (bool full).

### `Command+Action` (`Command.cs`) [public]
- **Роль:** Delegate (: `MulticastDelegate`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `Command+Action.#ctor(object,IntPtr)` -> `void` — Returns `void` (object object, IntPtr method).
  - [public] `Command+Action.BeginInvoke(string[],AsyncCallback,object)` -> `IAsyncResult` — Returns `IAsyncResult` (string[] args, AsyncCallback callback, object object).
  - [public] `Command+Action.EndInvoke(IAsyncResult)` -> `void` — Returns `void` (IAsyncResult result).
  - [public] `Command+Action.Invoke(string[])` -> `void` — Returns `void` (string[] args).

### `ConsoleScript` (`ConsoleScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 24, properties: 1, methods: 47.
- **Поля:**
  - [public static] `Commands` (`List<Command>`, `ConsoleScript.Commands`) — Field of type `List<Command>`.
  - [public] `active` (`bool`, `ConsoleScript.active`) — Field of type `bool`.
  - [public static] `configPath` (`string { get; }`, `ConsoleScript.configPath`) — Property of type `string`.
  - [public] `consoleCanvas` (`GameObject`, `ConsoleScript.consoleCanvas`) — Field of type `GameObject`.
  - [public] `consoleRect` (`RectTransform`, `ConsoleScript.consoleRect`) — Field of type `RectTransform`.
  - [public] `customBinds` (`Dictionary<KeyCode,string>`, `ConsoleScript.customBinds`) — Field of type `Dictionary<KeyCode,string>`.
  - [public] `descriptionBack` (`GameObject`, `ConsoleScript.descriptionBack`) — Field of type `GameObject`.
  - [public] `descriptionText` (`TMPro.TextMeshProUGUI`, `ConsoleScript.descriptionText`) — Field of type `TextMeshProUGUI`.
  - [non-public, reflection/Harmony only] `echo` (`bool`, `ConsoleScript.echo`) — Field of type `bool`.
  - [public] `executedCommands` (`List<string>`, `ConsoleScript.executedCommands`) — Field of type `List<string>`.
  - [public] `freecamPos` (`Vector2`, `ConsoleScript.freecamPos`) — Field of type `Vector2`.
  - [public] `fullBright` (`bool`, `ConsoleScript.fullBright`) — Field of type `bool`.
  - [public] `input` (`TMPro.TMP_InputField`, `ConsoleScript.input`) — Field of type `TMP_InputField`.
  - [public static] `instance` (`ConsoleScript`, `ConsoleScript.instance`) — Field of type `ConsoleScript`.
  - [non-public, reflection/Harmony only] `lastErr` (`string`, `ConsoleScript.lastErr`) — Field of type `string`.
  - [public static] `logErrors` (`bool`, `ConsoleScript.logErrors`) — Field of type `bool`.
  - [public] `logRect` (`RectTransform`, `ConsoleScript.logRect`) — Field of type `RectTransform`.
  - [public] `logText` (`TMPro.TextMeshProUGUI`, `ConsoleScript.logText`) — Field of type `TextMeshProUGUI`.
  - [public] `logs` (`List<string>`, `ConsoleScript.logs`) — Field of type `List<string>`.
  - [public] `noClip` (`bool`, `ConsoleScript.noClip`) — Field of type `bool`.
  - [public] `noClipPos` (`Vector2`, `ConsoleScript.noClipPos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `playerDetailsRegistered` (`bool`, `ConsoleScript.playerDetailsRegistered`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `registeredSpawnEntities` (`bool`, `ConsoleScript.registeredSpawnEntities`) — Field of type `bool`.
  - [public] `selectedCommandIndex` (`int`, `ConsoleScript.selectedCommandIndex`) — Field of type `int`.
  - [public] `settings` (`ConsoleSettings`, `ConsoleScript.settings`) — Field of type `ConsoleSettings`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `ConsoleScript.#cctor()` -> `void` — Returns `void`.
  - [public] `ConsoleScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.AddCommandToLogAndClearInput()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.AddCustomCommand(string[])` -> `void` — Returns `void` (string[] args).
  - [public] `ConsoleScript.Alert(string)` -> `void` — Returns `void` (string message).
  - [non-public, reflection/Harmony only] `ConsoleScript.ApplicationLogCallback(string,string,LogType)` -> `void` — Returns `void` (string condition, string stackTrace, LogType type).
  - [non-public, reflection/Harmony only] `ConsoleScript.ApplySettings()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.CheckArgumentCount(string[],int)` -> `void` — Returns `void` (string[] args, int desired).
  - [non-public, reflection/Harmony only] `ConsoleScript.CheckForCheats()` -> `void` — Returns `void`.
  - [public static] `ConsoleScript.CheckForConsole()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.CheckForWorld()` -> `void` — Returns `void`.
  - [public] `ConsoleScript.ExecuteCommand(string)` -> `void` — Returns `void` (string command).
  - [public static] `ConsoleScript.FindObjectsWithName(string)` -> `List<GameObject>` — Returns `List<GameObject>` (string namePart).
  - [public] `ConsoleScript.GoToCommandHistory(int)` -> `void` — Returns `void` (int change).
  - [public] `ConsoleScript.HandleBinds()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.HandleConsoleActiveState()` -> `void` — Returns `void`.
  - [public] `ConsoleScript.HandleDescriptionText(string[])` -> `void` — Returns `void` (string[] args).
  - [non-public, reflection/Harmony only] `ConsoleScript.LogToConsole(string)` -> `void` — Returns `void` (string text).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParseBool(string)` -> `bool` — Returns `bool` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParseColor(string)` -> `Color` — Returns `Color` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParseFloat(string)` -> `float` — Returns `float` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParseInt(string)` -> `int` — Returns `int` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParseKeycode(string)` -> `KeyCode` — Returns `KeyCode` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParsePosition(string)` -> `Vector2` — Returns `Vector2` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ParseRangeF(string)` -> `RangeF` — Returns `RangeF` (string s).
  - [non-public, reflection/Harmony only] `ConsoleScript.ReadConsoleSettings()` -> `ConsoleSettings` — Returns `ConsoleSettings`.
  - [public] `ConsoleScript.RegisterAllCommands()` -> `void` — Returns `void`.
  - [public] `ConsoleScript.RegisterPlayerDetails()` -> `void` — Returns `void`.
  - [public] `ConsoleScript.RegisterSpawnEntities()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.RepeatCommand(ConsoleScript.RepeatCommandArgs)` -> `IEnumerator` — Returns `IEnumerator` (ConsoleScript.RepeatCommandArgs args).
  - [non-public, reflection/Harmony only] `ConsoleScript.RunCommandString(string)` -> `void` — Returns `void` (string commandstr).
  - [public] `ConsoleScript.SceneChanged(UnityEngine.SceneManagement.Scene,UnityEngine.SceneManagement.Scene)` -> `void` — Возвращает `void` (UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.Scene scene2).
  - [public static] `ConsoleScript.Search(string)` -> `List<Command>` — Returns `List<Command>` (string input).
  - [public static] `ConsoleScript.SearchArgumentAutofill(string,List<string>)` -> `List<string>` — Returns `List<string>` (string input, List<string> fills).
  - [public static] `ConsoleScript.SearchArgumentAutofillFirst(string,List<string>)` -> `string` — Returns `string` (string input, List<string> fills).
  - [public static] `ConsoleScript.SearchExact(string)` -> `Command` — Returns `Command` (string input).
  - [public static] `ConsoleScript.SearchFirst(string)` -> `Command` — Returns `Command` (string input).
  - [public] `ConsoleScript.SetCaretToEnd()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.Start()` -> `void` — Returns `void`.
  - [public] `ConsoleScript.ToggleActiveState()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.TryExecuteCommand(string[],bool)` -> `void` — Returns `void` (string[] args, bool addToLog).
  - [public] `ConsoleScript.TryFinishCommandPart(string[])` -> `void` — Returns `void` (string[] args).
  - [public] `ConsoleScript.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.UpdateLogScreen()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ConsoleScript.WriteConsoleSettings()` -> `void` — Returns `void`.
  - [public static] `ConsoleScript.get_configPath()` -> `string` — Returns `string`.
- **Связи:** `Command`, `Command+Action`, `ConsoleSettings`, `KeyBinds`, `PlayerCamera`, `RangeF`, `WorldGeneration`

### `ConsoleScript+RepeatCommandArgs` (`ConsoleScript.cs`) [non-public, reflection/Harmony only]
- **Роль:** Struct; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public] `commands` (`string`, `ConsoleScript+RepeatCommandArgs.commands`) — Field of type `string`.
  - [public] `repeatTime` (`float`, `ConsoleScript+RepeatCommandArgs.repeatTime`) — Field of type `float`.
  - [public] `times` (`int`, `ConsoleScript+RepeatCommandArgs.times`) — Field of type `int`.
- **Harmony-точки:** нет.

### `ConsoleSettings` (`ConsoleSettings.cs`) [public]
- **Роль:** Class (: `object`); fields: 7, properties: 1, methods: 2.
- **Поля:**
  - [public] `backgroundColor` (`Color`, `ConsoleSettings.backgroundColor`) — Field of type `Color`.
  - [public] `consoleHeight` (`float`, `ConsoleSettings.consoleHeight`) — Field of type `float`.
  - [public] `customBinds` (`Dictionary<string,string>`, `ConsoleSettings.customBinds`) — Field of type `Dictionary<string,string>`.
  - [public] `customCommands` (`List<string>`, `ConsoleSettings.customCommands`) — Field of type `List<string>`.
  - [public static] `defaultSettings` (`ConsoleSettings { get; }`, `ConsoleSettings.defaultSettings`) — Property of type `ConsoleSettings`.
  - [public] `hexBackgroundColor` (`string`, `ConsoleSettings.hexBackgroundColor`) — Field of type `string`.
  - [public] `hexTextColor` (`string`, `ConsoleSettings.hexTextColor`) — Field of type `string`.
  - [public] `textColor` (`Color`, `ConsoleSettings.textColor`) — Field of type `Color`.
- **Harmony-точки:**
  - [public] `ConsoleSettings.#ctor()` -> `void` — Returns `void`.
  - [public static] `ConsoleSettings.get_defaultSettings()` -> `ConsoleSettings` — Returns `ConsoleSettings`.

### `Container` (`Container.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 8, properties: 1, methods: 13.
- **Поля:**
  - [non-public, reflection/Harmony only] `didAwake` (`bool`, `Container.didAwake`) — Field of type `bool`.
  - [public] `encumberanceMult` (`float`, `Container.encumberanceMult`) — Field of type `float`.
  - [public] `itemCount` (`int { get; }`, `Container.itemCount`) — Property of type `int`.
  - [public] `itemsVisible` (`bool`, `Container.itemsVisible`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `mItem` (`Item`, `Container.mItem`) — Field of type `Item`.
  - [public] `maxWeight` (`float`, `Container.maxWeight`) — Field of type `float`.
  - [public] `maxWeightPerItem` (`float`, `Container.maxWeightPerItem`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `playedBreakSound` (`bool`, `Container.playedBreakSound`) — Field of type `bool`.
  - [public] `tagRestriction` (`string[]`, `Container.tagRestriction`) — Field of type `string[]`.
- **Harmony-точки:**
  - [public] `Container.#ctor()` -> `void` — Returns `void`.
  - [public] `Container.AboveHoldingWeight()` -> `bool` — Returns `bool`.
  - [non-public, reflection/Harmony only] `Container.Awake()` -> `void` — Returns `void`.
  - [public] `Container.CanHoldItem(Item)` -> `bool` — Returns `bool` (Item item).
  - [public] `Container.ContainerBroke()` -> `void` — Returns `void`.
  - [public] `Container.GetActualItemCount()` -> `int` — Returns `int`.
  - [public] `Container.GetEncumberance()` -> `float` — Returns `float`.
  - [public] `Container.GetHoldingWeight()` -> `float` — Returns `float`.
  - [public] `Container.LoadItem(Item)` -> `void` — Returns `void` (Item item).
  - [public] `Container.UnloadAllItems()` -> `void` — Returns `void`.
  - [public] `Container.UnloadItem(Item,Body)` -> `void` — Returns `void` (Item item, Body body).
  - [public static] `Container.UpdateItemLight(GameObject,bool)` -> `void` — Returns `void` (GameObject obj, bool inContainer).
  - [public] `Container.get_itemCount()` -> `int` — Returns `int`.
- **Связи:** `Body`, `Item`, `ItemInfo`, `Locale`, `PlayerCamera`, `Sound`, `Wearable`

### `ContainerUnloader` (`ContainerUnloader.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 2.
- **Поля:**
  - [public] `index` (`int`, `ContainerUnloader.index`) — Field of type `int`.
  - [public] `item` (`Item`, `ContainerUnloader.item`) — Field of type `Item`.
  - [public] `loader` (`bool`, `ContainerUnloader.loader`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `ContainerUnloader.#ctor()` -> `void` — Returns `void`.
  - [public] `ContainerUnloader.Clicked()` -> `void` — Returns `void`.
- **Связи:** `Item`

### `CorpseScript` (`CorpseScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 5.
- **Поля:**
  - [public] `animalCorpse` (`bool`, `CorpseScript.animalCorpse`) — Field of type `bool`.
  - [public] `categories` (`string[]`, `CorpseScript.categories`) — Field of type `string[]`.
  - [non-public, reflection/Harmony only] `didComment` (`bool`, `CorpseScript.didComment`) — Field of type `bool`.
  - [public] `startSprites` (`Sprite[]`, `CorpseScript.startSprites`) — Field of type `Sprite[]`.
- **Harmony-точки:**
  - [public] `CorpseScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CorpseScript.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CorpseScript.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CorpseScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CorpseScript.Start()` -> `void` — Returns `void`.
- **Связи:** `Body`, `BuildingEntity`, `Item`, `Locale`, `PlayerCamera`, `Sound`, `Talker`

### `CosmeticDoor` (`CosmeticDoor.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 5, properties: 0, methods: 4.
- **Поля:**
  - [public] `forceDisable` (`bool`, `CosmeticDoor.forceDisable`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `inner` (`Transform`, `CosmeticDoor.inner`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `open` (`bool`, `CosmeticDoor.open`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `progress` (`float`, `CosmeticDoor.progress`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `side` (`float`, `CosmeticDoor.side`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CosmeticDoor.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CosmeticDoor.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `CosmeticDoor.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CosmeticDoor.Start()` -> `void` — Returns `void`.
- **Связи:** `Sound`, `Utils`

### `CraftingCourse` (`CraftingCourse.cs`) [public]
- **Роль:** Class (: `TutorialCourse`); fields: 3, properties: 0, methods: 7.
- **Поля:**
  - [non-public, reflection/Harmony only] `currentlySpawned` (`List<GameObject>`, `CraftingCourse.currentlySpawned`) — Field of type `List<GameObject>`.
  - [non-public, reflection/Harmony only] `scene` (`List<CraftingCourse.SceneEntity>`, `CraftingCourse.scene`) — Field of type `List<CraftingCourse.SceneEntity>`.
  - [non-public, reflection/Harmony only] `sceneBeingBuilt` (`bool`, `CraftingCourse.sceneBeingBuilt`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `CraftingCourse.#ctor()` -> `void` — Returns `void`.
  - [public] `CraftingCourse.BuildScene()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `CraftingCourse.EraseScene()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `CraftingCourse.LocaleName()` -> `string` — Returns `string`.
  - [public] `CraftingCourse.RestartScene()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `CraftingCourse.Sequence()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `CraftingCourse.TryRestartScene()` -> `void` — Returns `void`.
- **Связи:** `TutorialCourse`

### `CraftingCourse+SceneEntity` (`CraftingCourse.cs`) [non-public, reflection/Harmony only]
- **Роль:** Struct; fields: 5, properties: 0, methods: 4.
- **Поля:**
  - [public] `entityLiquid` (`string`, `CraftingCourse+SceneEntity.entityLiquid`) — Field of type `string`.
  - [public] `id` (`string`, `CraftingCourse+SceneEntity.id`) — Field of type `string`.
  - [public] `isEntity` (`bool`, `CraftingCourse+SceneEntity.isEntity`) — Field of type `bool`.
  - [public] `liquidTileId` (`sbyte`, `CraftingCourse+SceneEntity.liquidTileId`) — Field of type `sbyte`.
  - [public] `pos` (`Vector2`, `CraftingCourse+SceneEntity.pos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `CraftingCourse+SceneEntity.#ctor(bool,string,Vector2)` -> `void` — Returns `void` (bool isEntity, string id, Vector2 pos).
  - [public] `CraftingCourse+SceneEntity.#ctor(sbyte,Vector2)` -> `void` — Returns `void` (sbyte liquidTileId, Vector2 pos).
  - [public] `CraftingCourse+SceneEntity.#ctor(string,Vector2)` -> `void` — Returns `void` (string id, Vector2 pos).
  - [public] `CraftingCourse+SceneEntity.#ctor(string,Vector2,string)` -> `void` — Returns `void` (string id, Vector2 pos, string liquid).

### `CraftingQuality` (`CraftingQuality.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 1, methods: 4.
- **Поля:**
  - [public] `LocaleName` (`string { get; }`, `CraftingQuality.LocaleName`) — Property of type `string`.
  - [public] `amount` (`float`, `CraftingQuality.amount`) — Field of type `float`.
  - [public] `id` (`string`, `CraftingQuality.id`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `CraftingQuality.#ctor(string)` -> `void` — Returns `void` (string id).
  - [public] `CraftingQuality.#ctor(string,float)` -> `void` — Returns `void` (string id, float amount).
  - [public] `CraftingQuality.get_LocaleName()` -> `string` — Returns `string`.
  - [public static] `CraftingQuality.op_Implicit(string)` -> `CraftingQuality` — Returns `CraftingQuality` (string str).
- **Связи:** `Locale`

### `CrystalBehaviour` (`CrystalBehaviour.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 8, properties: 0, methods: 13.
- **Поля:**
  - [public] `build` (`BuildingEntity`, `CrystalBehaviour.build`) — Field of type `BuildingEntity`.
  - [public] `crystalSize` (`float`, `CrystalBehaviour.crystalSize`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `effects` (`List<CrystalEffect>`, `CrystalBehaviour.effects`) — Field of type `List<CrystalEffect>`.
  - [non-public, reflection/Harmony only] `hasBeenExamined` (`bool`, `CrystalBehaviour.hasBeenExamined`) — Field of type `bool`.
  - [public] `light` (`UnityEngine.Rendering.Universal.Light2D`, `CrystalBehaviour.light`) — Field of type `Light2D`.
  - [public static] `possibleEffects` (`List<ValueTuple<Func<CrystalEffect>,int>>`, `CrystalBehaviour.possibleEffects`) — Field of type `List<ValueTuple<Func<CrystalEffect>,int>>`.
  - [public] `spawnHeightOffset` (`float`, `CrystalBehaviour.spawnHeightOffset`) — Field of type `float`.
  - [public] `sprite` (`SpriteRenderer`, `CrystalBehaviour.sprite`) — Field of type `SpriteRenderer`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `CrystalBehaviour.#cctor()` -> `void` — Returns `void`.
  - [public] `CrystalBehaviour.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalBehaviour.AddEffectAudio(string,float)` -> `void` — Returns `void` (string clip, float distance).
  - [non-public, reflection/Harmony only] `CrystalBehaviour.Awake()` -> `void` — Returns `void`.
  - [public] `CrystalBehaviour.BuildingHit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalBehaviour.CheckCurrentChunk(ChunkScript)` -> `void` — Returns `void` (ChunkScript chunk).
  - [public] `CrystalBehaviour.ChunkUpdate()` -> `void` — Returns `void`.
  - [public] `CrystalBehaviour.GenerationFinished()` -> `void` — Returns `void`.
  - [public static] `CrystalBehaviour.GetRandomEffect()` -> `CrystalEffect` — Returns `CrystalEffect`.
  - [public] `CrystalBehaviour.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [public] `CrystalBehaviour.OnUse()` -> `void` — Returns `void`.
  - [public] `CrystalBehaviour.SetColor(Color)` -> `void` — Returns `void` (Color clr).
  - [public] `CrystalBehaviour.SetUpEffects()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `BuildingEntity`, `ChunkScript`, `CrystalEffect`, `ISimEntity`, `Locale`, `Utils`, `WorldGeneration`

### `CrystalBlinding` (`CrystalBlinding.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `CrystalBlinding.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalBlinding.Start()` -> `void` — Returns `void`.
- **Связи:** `CrystalBehaviour`, `CrystalEffect`

### `CrystalBurning` (`CrystalBurning.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 1, properties: 0, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `cooldown` (`float`, `CrystalBurning.cooldown`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CrystalBurning.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalBurning.Burn(Body)` -> `void` — Returns `void` (Body body).
  - [public] `CrystalBurning.Hit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalBurning.Start()` -> `void` — Returns `void`.
  - [public] `CrystalBurning.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalBurning.Update()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `Body`, `BuildingEntity`, `CrystalBehaviour`, `CrystalEffect`, `PlayerCamera`, `Shaker`, `Sound`, `Utils`

### `CrystalDeathAnimation` (`CrystalDeathAnimation.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 2.
- **Поля:**
  - [non-public, reflection/Harmony only] `time` (`float`, `CrystalDeathAnimation.time`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CrystalDeathAnimation.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalDeathAnimation.Update()` -> `void` — Returns `void`.
- **Связи:** `Utils`

### `CrystalDripping` (`CrystalDripping.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 2, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `liquid` (`byte`, `CrystalDripping.liquid`) — Field of type `byte`.
  - [non-public, reflection/Harmony only] `spawnTime` (`float`, `CrystalDripping.spawnTime`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CrystalDripping.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalDripping.Start()` -> `void` — Returns `void`.
  - [public] `CrystalDripping.Update()` -> `void` — Returns `void`.
- **Связи:** `CrystalEffect`, `FluidManager`

### `CrystalEMP` (`CrystalEMP.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 2, properties: 0, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `CrystalEMP.activated`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `part` (`GameObject`, `CrystalEMP.part`) — Field of type `GameObject`.
- **Harmony-точки:**
  - [public] `CrystalEMP.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalEMP.Hit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalEMP.Start()` -> `void` — Returns `void`.
  - [public] `CrystalEMP.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalEMP.TryEMP()` -> `void` — Returns `void`.
  - [public] `CrystalEMP.Update()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `BatteryItem`, `Body`, `CrystalBehaviour`, `CrystalEffect`, `Item`, `PlayerCamera`, `Shaker`, `Sound`, `Utils`

### `CrystalEffect` (`CrystalEffect.cs`) [public]
- **Роль:** Class (: `object`); fields: 1, properties: 0, methods: 5.
- **Поля:**
  - [public] `crystal` (`CrystalBehaviour`, `CrystalEffect.crystal`) — Field of type `CrystalBehaviour`.
- **Harmony-точки:**
  - [non-public, reflection/Harmony only] `CrystalEffect.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalEffect.Hit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalEffect.Start()` -> `void` — Returns `void`.
  - [public] `CrystalEffect.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalEffect.Update()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `CrystalBehaviour`

### `CrystalElectric` (`CrystalElectric.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 1, properties: 0, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `cooldown` (`float`, `CrystalElectric.cooldown`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CrystalElectric.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalElectric.Hit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalElectric.Shock(Body)` -> `void` — Returns `void` (Body body).
  - [public] `CrystalElectric.Start()` -> `void` — Returns `void`.
  - [public] `CrystalElectric.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalElectric.Update()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `Body`, `CrystalBehaviour`, `CrystalEffect`, `PlayerCamera`, `Shaker`, `Sound`, `Utils`

### `CrystalEnemy` (`CrystalEnemy.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 10, properties: 2, methods: 12.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `CrystalEnemy.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `CrystalEnemy.build`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `close` (`bool { get; }`, `CrystalEnemy.close`) — Property of type `bool`.
  - [non-public, reflection/Harmony only] `didAttackWarning` (`bool`, `CrystalEnemy.didAttackWarning`) — Field of type `bool`.
  - [public static] `enemyCount` (`int`, `CrystalEnemy.enemyCount`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `light` (`UnityEngine.Rendering.Universal.Light2D`, `CrystalEnemy.light`) — Field of type `Light2D`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `CrystalEnemy.rb`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `rend` (`LineRenderer`, `CrystalEnemy.rend`) — Field of type `LineRenderer`.
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `CrystalEnemy.source`) — Field of type `AudioSource`.
  - [non-public, reflection/Harmony only] `sprite` (`SpriteRenderer`, `CrystalEnemy.sprite`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `stuck` (`bool`, `CrystalEnemy.stuck`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `timeBeforeAttack` (`float`, `CrystalEnemy.timeBeforeAttack`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CrystalEnemy.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalEnemy.AnimalDeath()` -> `void` — Returns `void`.
  - [public] `CrystalEnemy.AnimalHit()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalEnemy.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalEnemy.FixedUpdate()` -> `void` — Returns `void`.
  - [public] `CrystalEnemy.Lunge()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalEnemy.OnDestroy()` -> `void` — Returns `void`.
  - [public] `CrystalEnemy.SetColor(Color)` -> `void` — Returns `void` (Color clr).
  - [non-public, reflection/Harmony only] `CrystalEnemy.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalEnemy.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalEnemy.get_body()` -> `Body` — Returns `Body`.
  - [non-public, reflection/Harmony only] `CrystalEnemy.get_close()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `BuildingEntity`, `Limb`, `PlayerCamera`, `Sound`, `SteamManager`, `Utils`

### `CrystalFragile` (`CrystalFragile.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `CrystalFragile.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalFragile.Start()` -> `void` — Returns `void`.
  - [public] `CrystalFragile.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
- **Связи:** `BuildingEntity`, `CrystalEffect`, `Sound`

### `CrystalGravity` (`CrystalGravity.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 3, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `forceMult` (`float`, `CrystalGravity.forceMult`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `ring` (`SpriteRenderer`, `CrystalGravity.ring`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `ringTime` (`float`, `CrystalGravity.ringTime`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `CrystalGravity.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalGravity.Start()` -> `void` — Returns `void`.
  - [public] `CrystalGravity.Update()` -> `void` — Returns `void`.
- **Связи:** `CrystalBehaviour`, `CrystalEffect`, `Utils`

### `CrystalHealing` (`CrystalHealing.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 2, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `CrystalHealing.activated`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `origPos` (`Vector2`, `CrystalHealing.origPos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `CrystalHealing.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalHealing.Start()` -> `void` — Returns `void`.
  - [public] `CrystalHealing.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalHealing.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `CrystalBehaviour`, `CrystalEffect`, `Locale`, `PlayerCamera`, `Sound`, `Talker`, `Utils`

### `CrystalIrradiated` (`CrystalIrradiated.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `CrystalIrradiated.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalIrradiated.Start()` -> `void` — Returns `void`.
- **Связи:** `CrystalBehaviour`, `CrystalEffect`
