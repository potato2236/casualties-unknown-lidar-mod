# Part 04 (`core/part-04.md`)

> Справочник подсистемы игры.
>
> **Примечание по доступу:** члены с пометкой `[non-public, reflection/Harmony only]` недоступны для прямых вызовов и `nameof(...)` в C# — используйте строковые имена в `[HarmonyPatch]` или `AccessTools` / рефлексию.

## Содержание

FirstAidCourse • FloodedModifier • FluidManager • FoggyModifier • FreezingModifier • FreshItemDrop • GeigeFruitScript • GeigerCounterAudio • GeyserScript • GlobalDark • GrabberPlant • GrapplingHook • GroundBlood • GroundGlass • GuardScript • GuardSpawner • GunScript • GunScript+AmmoType • GunScript+FeedType • GunScript+FiringMode • GunScript+RoundInChamber • GunmineScript • HandCrankMinigame • HearDamageSound • Heater • HitFlash • HookPoint • HotModifier • IKHandle • IKSegment • ISimEntity • ImageCycle • InfestedModifier • InvButton • InventorySlot • IonizedModifier • Item • Item+DefibInfo • ItemDrop • ItemInfo

---

### `FirstAidCourse` (`FirstAidCourse.cs`) [public]
- **Роль:** Class (: `TutorialCourse`); fields: 0, properties: 0, methods: 7.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `FirstAidCourse.#ctor()` -> `void` — Returns `void`.
  - [public] `FirstAidCourse.ForceConsciousness()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `FirstAidCourse.LocaleName()` -> `string` — Returns `string`.
  - [public] `FirstAidCourse.PreventStroke()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `FirstAidCourse.RemovePain()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `FirstAidCourse.Repressurize()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `FirstAidCourse.Sequence()` -> `IEnumerator` — Returns `IEnumerator`.
- **Связи:** `TutorialCourse`

### `FloodedModifier` (`FloodedModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `FloodedModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `FloodedModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `FloodedModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `FluidManager` (`FluidManager.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 15, properties: 0, methods: 27.
- **Поля:**
  - [public] `LiquidParticlePrefabs` (`List<GameObject>`, `FluidManager.LiquidParticlePrefabs`) — Field of type `List<GameObject>`.
  - [public static] `WorldFluidToLiquidID` (`Dictionary<int,string>`, `FluidManager.WorldFluidToLiquidID`) — Field of type `Dictionary<int,string>`.
  - [non-public, reflection/Harmony only] `checkTime` (`float`, `FluidManager.checkTime`) — Field of type `float`.
  - [non-public static, reflection/Harmony only] `fillPos` (`List<Vector2Int>`, `FluidManager.fillPos`) — Field of type `List<Vector2Int>`.
  - [non-public static, reflection/Harmony only] `floodFillCount` (`int`, `FluidManager.floodFillCount`) — Field of type `int`.
  - [public] `fluid` (`byte[,]`, `FluidManager.fluid`) — Field of type `byte[,]`.
  - [public] `liquidColors` (`Color[]`, `FluidManager.liquidColors`) — Field of type `Color[]`.
  - [non-public, reflection/Harmony only] `liquidParticles` (`List<ParticleSystem>`, `FluidManager.liquidParticles`) — Field of type `List<ParticleSystem>`.
  - [public] `liquidPushing` (`bool`, `FluidManager.liquidPushing`) — Field of type `bool`.
  - [public static] `main` (`FluidManager`, `FluidManager.main`) — Field of type `FluidManager`.
  - [non-public, reflection/Harmony only] `simIndex` (`int`, `FluidManager.simIndex`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `tileCooldown` (`byte`, `FluidManager.tileCooldown`) — Field of type `byte`.
  - [public] `waterMat` (`Material`, `FluidManager.waterMat`) — Field of type `Material`.
  - [non-public, reflection/Harmony only] `waterMoveCount` (`int`, `FluidManager.waterMoveCount`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `world` (`WorldGeneration`, `FluidManager.world`) — Field of type `WorldGeneration`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `FluidManager.#cctor()` -> `void` — Returns `void`.
  - [public] `FluidManager.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FluidManager.Awake()` -> `void` — Returns `void`.
  - [public] `FluidManager.Clear()` -> `void` — Returns `void`.
  - [public] `FluidManager.DrinkLiquid(Vector2Int,Body)` -> `void` — Returns `void` (Vector2Int pos, Body body).
  - [public] `FluidManager.Empty(Vector2Int)` -> `bool` — Returns `bool` (Vector2Int pos).
  - [public] `FluidManager.Empty(int,int)` -> `bool` — Returns `bool` (int x, int y).
  - [non-public, reflection/Harmony only] `FluidManager.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FluidManager.FloodFillDown(int,int,int)` -> `void` — Returns `void` (int x, int y, int maxCount).
  - [public] `FluidManager.GetLiquid(Vector2)` -> `byte` — Returns `byte` (Vector2 ps).
  - [public] `FluidManager.GetLiquid(int,int)` -> `byte` — Returns `byte` (int x, int y).
  - [public] `FluidManager.HasLiquid(Vector2Int)` -> `bool` — Returns `bool` (Vector2Int pos).
  - [public] `FluidManager.HasWetLiquid(Vector2Int)` -> `bool` — Returns `bool` (Vector2Int pos).
  - [public] `FluidManager.IncrMove(Vector2,Vector2Int)` -> `void` — Returns `void` (Vector2 direction, Vector2Int pos).
  - [public] `FluidManager.LiquidColor(Vector2Int)` -> `Color` — Returns `Color` (Vector2Int pos).
  - [public] `FluidManager.LiquidName(Vector2Int)` -> `ValueTuple<string,string>` — Returns `ValueTuple<string,string>` (Vector2Int pos).
  - [public] `FluidManager.RenderFluids()` -> `void` — Returns `void`.
  - [public] `FluidManager.SetLiquid(Vector2,byte)` -> `void` — Returns `void` (Vector2 ps, byte type).
  - [public] `FluidManager.SetLiquid(int,int,byte)` -> `void` — Returns `void` (int x, int y, byte type).
  - [public] `FluidManager.SimulationRange()` -> `ValueTuple<RangeI,RangeI>` — Returns `ValueTuple<RangeI,RangeI>`.
  - [public] `FluidManager.SimulationRangeIndex()` -> `ValueTuple<RangeI,RangeI>` — Returns `ValueTuple<RangeI,RangeI>`.
  - [public] `FluidManager.SimulationStep()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FluidManager.Start()` -> `void` — Returns `void`.
  - [public] `FluidManager.StartFill(Vector2Int,byte,int)` -> `void` — Returns `void` (Vector2Int pos, byte fill, int max).
  - [public] `FluidManager.Swap(Vector2Int,Vector2Int)` -> `void` — Returns `void` (Vector2Int one, Vector2Int two).
  - [non-public, reflection/Harmony only] `FluidManager.Update()` -> `void` — Returns `void`.
  - [public] `FluidManager.WaterInfo(Vector2Int)` -> `ValueTuple<float,float,int>` — Returns `ValueTuple<float,float,int>` (Vector2Int pos).
- **Связи:** `Body`, `LiquidType+OnDrink`, `Locale`, `PlayerCamera`, `RangeI`, `Sound`, `Talker`, `WorldGeneration`

### `FoggyModifier` (`FoggyModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `FoggyModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `FoggyModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `FoggyModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `FreezingModifier` (`FreezingModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `FreezingModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `FreezingModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `FreezingModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `FreshItemDrop` (`FreshItemDrop.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 5, properties: 0, methods: 6.
- **Поля:**
  - [public] `forceOn` (`bool`, `FreshItemDrop.forceOn`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `outline` (`SpriteRenderer`, `FreshItemDrop.outline`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `part` (`ParticleSystem`, `FreshItemDrop.part`) — Field of type `ParticleSystem`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `FreshItemDrop.rb`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `timeLeft` (`float`, `FreshItemDrop.timeLeft`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `FreshItemDrop.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FreshItemDrop.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FreshItemDrop.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FreshItemDrop.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FreshItemDrop.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FreshItemDrop.Update()` -> `void` — Returns `void`.

### `GeigeFruitScript` (`GeigeFruitScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 2.
- **Поля:**
  - [non-public, reflection/Harmony only] `lastTime` (`float`, `GeigeFruitScript.lastTime`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `GeigeFruitScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GeigeFruitScript.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
- **Связи:** `Sound`

### `GeigerCounterAudio` (`GeigerCounterAudio.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 4.
- **Поля:**
  - [public] `active` (`bool`, `GeigerCounterAudio.active`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `audioSource` (`AudioSource`, `GeigerCounterAudio.audioSource`) — Field of type `AudioSource`.
  - [non-public, reflection/Harmony only] `item` (`Item`, `GeigerCounterAudio.item`) — Field of type `Item`.
  - [public] `radiationClips` (`AudioClip[]`, `GeigerCounterAudio.radiationClips`) — Field of type `AudioClip[]`.
- **Harmony-точки:**
  - [public] `GeigerCounterAudio.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GeigerCounterAudio.GetClipIndex(float)` -> `int` — Returns `int` (float intensity).
  - [non-public, reflection/Harmony only] `GeigerCounterAudio.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GeigerCounterAudio.Update()` -> `void` — Returns `void`.
- **Связи:** `BatteryItem`, `Item`, `PlayerCamera`

### `GeyserScript` (`GeyserScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 7, properties: 0, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `activateTime` (`float`, `GeyserScript.activateTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `GeyserScript.bld`) — Field of type `BuildingEntity`.
  - [public] `isLava` (`bool`, `GeyserScript.isLava`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `lastHp` (`float`, `GeyserScript.lastHp`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `liquidType` (`byte`, `GeyserScript.liquidType`) — Field of type `byte`.
  - [non-public, reflection/Harmony only] `origPos` (`Vector2`, `GeyserScript.origPos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `rumbleTime` (`float`, `GeyserScript.rumbleTime`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `GeyserScript.#ctor()` -> `void` — Returns `void`.
  - [public] `GeyserScript.Activate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GeyserScript.OnTriggerEnter2D(Collider2D)` -> `void` — Returns `void` (Collider2D collision).
  - [non-public, reflection/Harmony only] `GeyserScript.Start()` -> `void` — Returns `void`.
  - [public] `GeyserScript.TryRumble()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GeyserScript.Update()` -> `void` — Returns `void`.
- **Связи:** `BuildingEntity`, `FluidManager`, `PlayerCamera`, `Sound`, `WorldGeneration`

### `GlobalDark` (`GlobalDark.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 14, properties: 4, methods: 19.
- **Поля:**
  - [public] `canvas` (`Canvas`, `GlobalDark.canvas`) — Field of type `Canvas`.
  - [non-public, reflection/Harmony only] `darkProgress` (`float`, `GlobalDark.darkProgress`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `darkening` (`bool`, `GlobalDark.darkening`) — Field of type `bool`.
  - [public] `distortionAmount` (`float { get; }`, `GlobalDark.distortionAmount`) — Property of type `float`.
  - [public] `distortionChars` (`string`, `GlobalDark.distortionChars`) — Field of type `string`.
  - [public] `forceDisable` (`bool { get; }`, `GlobalDark.forceDisable`) — Property of type `bool`.
  - [public] `hoverDescriptionBackground` (`RectTransform`, `GlobalDark.hoverDescriptionBackground`) — Field of type `RectTransform`.
  - [public] `hoverNameBackground` (`RectTransform`, `GlobalDark.hoverNameBackground`) — Field of type `RectTransform`.
  - [public] `image` (`UnityEngine.UI.Image`, `GlobalDark.image`) — Field of type `Image`.
  - [public static] `main` (`GlobalDark`, `GlobalDark.main`) — Field of type `GlobalDark`.
  - [public] `showTooltip` (`bool { get; }`, `GlobalDark.showTooltip`) — Property of type `bool`.
  - [non-public, reflection/Harmony only] `speedMult` (`float`, `GlobalDark.speedMult`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `stayDark` (`bool`, `GlobalDark.stayDark`) — Field of type `bool`.
  - [public] `tooltipDescObj` (`TMPro.TextMeshProUGUI`, `GlobalDark.tooltipDescObj`) — Field of type `TextMeshProUGUI`.
  - [public] `tooltipNameObj` (`TMPro.TextMeshProUGUI`, `GlobalDark.tooltipNameObj`) — Field of type `TextMeshProUGUI`.
  - [public] `tooltipRect` (`RectTransform`, `GlobalDark.tooltipRect`) — Field of type `RectTransform`.
  - [public] `tooltipText` (`ValueTuple<string,string>`, `GlobalDark.tooltipText`) — Field of type `ValueTuple<string,string>`.
  - [public] `uiScale` (`float { get; }`, `GlobalDark.uiScale`) — Property of type `float`.
- **Harmony-точки:**
  - [public] `GlobalDark.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GlobalDark.Awake()` -> `void` — Returns `void`.
  - [public static] `GlobalDark.CheckForDark()` -> `void` — Returns `void`.
  - [public] `GlobalDark.Darken()` -> `void` — Returns `void`.
  - [public] `GlobalDark.DistortStr(string)` -> `string` — Returns `string` (string str).
  - [public static] `GlobalDark.GetDeterministicRandom(int)` -> `float` — Returns `float` (int seed).
  - [public static] `GlobalDark.GetDeterministicRandomChar(string,int)` -> `char` — Returns `char` (string input, int seed).
  - [public] `GlobalDark.HandleTooltip()` -> `void` — Returns `void`.
  - [public static] `GlobalDark.IsCharOutsideAngleBrackets(string,int)` -> `bool` — Returns `bool` (string s, int index).
  - [public] `GlobalDark.IsDarkening()` -> `bool` — Returns `bool`.
  - [public] `GlobalDark.SetDarkAmount(float)` -> `void` — Returns `void` (float amt).
  - [public] `GlobalDark.SetSpeedMultiplier(float)` -> `void` — Returns `void` (float amt).
  - [public] `GlobalDark.SetStayDark(bool)` -> `void` — Returns `void` (bool stay).
  - [public] `GlobalDark.SetTooltip(ValueTuple<string,string>)` -> `void` — Returns `void` (ValueTuple<string,string> newText).
  - [non-public, reflection/Harmony only] `GlobalDark.Update()` -> `void` — Returns `void`.
  - [public] `GlobalDark.get_distortionAmount()` -> `float` — Returns `float`.
  - [public] `GlobalDark.get_forceDisable()` -> `bool` — Returns `bool`.
  - [public] `GlobalDark.get_showTooltip()` -> `bool` — Returns `bool`.
  - [public] `GlobalDark.get_uiScale()` -> `float` — Returns `float`.
- **Связи:** `Body`, `Minigame`, `MinigameBase`, `PlayerCamera`, `RPCManager`, `SettingsMenu`, `SteamManager`, `UIUtil`

### `GrabberPlant` (`GrabberPlant.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 8, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `cols` (`List<CircleCollider2D>`, `GrabberPlant.cols`) — Field of type `List<CircleCollider2D>`.
  - [non-public, reflection/Harmony only] `grabBody` (`Rigidbody2D`, `GrabberPlant.grabBody`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `grabbedTime` (`float`, `GrabberPlant.grabbedTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `ik` (`IKHandle`, `GrabberPlant.ik`) — Field of type `IKHandle`.
  - [non-public, reflection/Harmony only] `moveNoise` (`FastNoiseLite`, `GrabberPlant.moveNoise`) — Field of type `FastNoiseLite`.
  - [non-public, reflection/Harmony only] `randOffset` (`float`, `GrabberPlant.randOffset`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `GrabberPlant.source`) — Field of type `AudioSource`.
  - [public] `tipPos` (`Vector2`, `GrabberPlant.tipPos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `GrabberPlant.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GrabberPlant.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GrabberPlant.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GrabberPlant.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `FastNoiseLite`, `IKHandle`, `PlayerCamera`, `Utils`, `WorldGeneration`

### `GrapplingHook` (`GrapplingHook.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 9, properties: 0, methods: 7.
- **Поля:**
  - [public] `barrel` (`Transform`, `GrapplingHook.barrel`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `fired` (`bool`, `GrapplingHook.fired`) — Field of type `bool`.
  - [public] `firedSprite` (`Sprite`, `GrapplingHook.firedSprite`) — Field of type `Sprite`.
  - [public] `hook` (`Rigidbody2D`, `GrapplingHook.hook`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `hookLatched` (`bool`, `GrapplingHook.hookLatched`) — Field of type `bool`.
  - [public] `hookPrefab` (`GameObject`, `GrapplingHook.hookPrefab`) — Field of type `GameObject`.
  - [non-public, reflection/Harmony only] `lineRenderer` (`LineRenderer`, `GrapplingHook.lineRenderer`) — Field of type `LineRenderer`.
  - [public] `normSprite` (`Sprite`, `GrapplingHook.normSprite`) — Field of type `Sprite`.
  - [non-public, reflection/Harmony only] `pulling` (`bool`, `GrapplingHook.pulling`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `GrapplingHook.#ctor()` -> `void` — Returns `void`.
  - [public static] `GrapplingHook.Facing(Body)` -> `Vector3` — Returns `Vector3` (Body body).
  - [non-public, reflection/Harmony only] `GrapplingHook.FixedUpdate()` -> `void` — Returns `void`.
  - [public] `GrapplingHook.HookHit()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GrapplingHook.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GrapplingHook.Update()` -> `void` — Returns `void`.
  - [public] `GrapplingHook.Use(Body)` -> `void` — Returns `void` (Body body).
- **Связи:** `BatteryItem`, `Body`, `PlayerCamera`, `Shaker`, `Sound`

### `GroundBlood` (`GroundBlood.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `GroundBlood.#ctor()` -> `void` — Returns `void`.
  - [public] `GroundBlood.CheckGround()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GroundBlood.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GroundBlood.Start()` -> `void` — Returns `void`.
- **Связи:** `WorldGeneration`

### `GroundGlass` (`GroundGlass.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `GroundGlass.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GroundGlass.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
- **Связи:** `Body`, `Item`, `Limb`, `Sound`, `WoundView`, `WoundView+LimbCondition`

### `GuardScript` (`GuardScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 44, properties: 2, methods: 13.
- **Поля:**
  - [public static] `MAX_ACTIVE_DISTANCE` (`float`, `GuardScript.MAX_ACTIVE_DISTANCE`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `ammo` (`int`, `GuardScript.ammo`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `animator` (`Animator`, `GuardScript.animator`) — Field of type `Animator`.
  - [public static] `anyGuardKilled` (`bool`, `GuardScript.anyGuardKilled`) — Field of type `bool`.
  - [public] `armSprite` (`SpriteRenderer`, `GuardScript.armSprite`) — Field of type `SpriteRenderer`.
  - [public] `arms` (`Transform`, `GuardScript.arms`) — Field of type `Transform`.
  - [public] `armsNormal` (`Sprite`, `GuardScript.armsNormal`) — Field of type `Sprite`.
  - [public] `armsStun` (`Sprite`, `GuardScript.armsStun`) — Field of type `Sprite`.
  - [public] `barrel` (`Transform`, `GuardScript.barrel`) — Field of type `Transform`.
  - [public] `beltSpawn` (`Transform`, `GuardScript.beltSpawn`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `GuardScript.bld`) — Field of type `BuildingEntity`.
  - [public] `blockMovementUntilMelee` (`bool`, `GuardScript.blockMovementUntilMelee`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `GuardScript.body`) — Property of type `Body`.
  - [public] `bodyMoveSprites` (`Sprite[]`, `GuardScript.bodyMoveSprites`) — Field of type `Sprite[]`.
  - [public] `bodyStaySprite` (`Sprite`, `GuardScript.bodyStaySprite`) — Field of type `Sprite`.
  - [non-public, reflection/Harmony only] `col` (`Collider2D`, `GuardScript.col`) — Field of type `Collider2D`.
  - [non-public, reflection/Harmony only] `desiredPos` (`float`, `GuardScript.desiredPos`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `didDie` (`bool`, `GuardScript.didDie`) — Field of type `bool`.
  - [public] `doingMelee` (`bool`, `GuardScript.doingMelee`) — Field of type `bool`.
  - [public] `gunSpawn` (`Transform`, `GuardScript.gunSpawn`) — Field of type `Transform`.
  - [public] `head` (`Transform`, `GuardScript.head`) — Field of type `Transform`.
  - [public] `hurtByPlayer` (`bool`, `GuardScript.hurtByPlayer`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `hurtOffset` (`Vector2`, `GuardScript.hurtOffset`) — Field of type `Vector2`.
  - [public] `isAiming` (`bool`, `GuardScript.isAiming`) — Field of type `bool`.
  - [public] `laserDot` (`SpriteRenderer`, `GuardScript.laserDot`) — Field of type `SpriteRenderer`.
  - [public] `laserLine` (`SpriteRenderer`, `GuardScript.laserLine`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `meleeCooldown` (`float`, `GuardScript.meleeCooldown`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `meleeCoroutine` (`Coroutine`, `GuardScript.meleeCoroutine`) — Field of type `Coroutine`.
  - [non-public, reflection/Harmony only] `moveBounds` (`RangeF`, `GuardScript.moveBounds`) — Field of type `RangeF`.
  - [non-public, reflection/Harmony only] `moveSpeed` (`float`, `GuardScript.moveSpeed`) — Field of type `float`.
  - [public] `myBody` (`SpriteRenderer`, `GuardScript.myBody`) — Field of type `SpriteRenderer`.
  - [public] `noMelee` (`bool`, `GuardScript.noMelee`) — Field of type `bool`.
  - [public] `noShootRandomize` (`bool`, `GuardScript.noShootRandomize`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `posChangeTime` (`float`, `GuardScript.posChangeTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `reloadtime` (`float`, `GuardScript.reloadtime`) — Field of type `float`.
  - [public] `reticle` (`SpriteRenderer`, `GuardScript.reticle`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `reticlePos` (`Vector2`, `GuardScript.reticlePos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `reticleVel` (`Vector2`, `GuardScript.reticleVel`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `scale` (`int`, `GuardScript.scale`) — Field of type `int`.
  - [public] `shootTime` (`float`, `GuardScript.shootTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `stun` (`float`, `GuardScript.stun`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `stunned` (`bool { get; }`, `GuardScript.stunned`) — Property of type `bool`.
  - [public] `tesla` (`ParticleSystem`, `GuardScript.tesla`) — Field of type `ParticleSystem`.
  - [non-public, reflection/Harmony only] `velocity` (`float`, `GuardScript.velocity`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `visualHurtOffset` (`Vector2`, `GuardScript.visualHurtOffset`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `walkCycleProgress` (`float`, `GuardScript.walkCycleProgress`) — Field of type `float`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `GuardScript.#cctor()` -> `void` — Returns `void`.
  - [public] `GuardScript.#ctor()` -> `void` — Returns `void`.
  - [public] `GuardScript.AnimalHit(float)` -> `void` — Returns `void` (float dmg).
  - [public] `GuardScript.Die()` -> `void` — Returns `void`.
  - [public] `GuardScript.FindMovementBounds(Vector2)` -> `Vector2` — Returns `Vector2` (Vector2 spawnPosition).
  - [public] `GuardScript.Fire()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardScript.MeleeAnim()` -> `IEnumerator` — Returns `IEnumerator`.
  - [non-public, reflection/Harmony only] `GuardScript.MeleeAttack()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `GuardScript.ReticleOverlapsPlayer()` -> `bool` — Returns `bool`.
  - [non-public, reflection/Harmony only] `GuardScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardScript.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardScript.get_body()` -> `Body` — Returns `Body`.
  - [non-public, reflection/Harmony only] `GuardScript.get_stunned()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `BuildingEntity`, `FireInfo`, `PlayerCamera`, `RangeF`, `Sound`, `TurretScript`, `Utils`

### `GuardSpawner` (`GuardSpawner.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 9, properties: 1, methods: 7.
- **Поля:**
  - [public] `additionalSpawnDelay` (`float`, `GuardSpawner.additionalSpawnDelay`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `GuardSpawner.body`) — Property of type `Body`.
  - [public] `door` (`SpriteRenderer`, `GuardSpawner.door`) — Field of type `SpriteRenderer`.
  - [public] `guardsToSpawn` (`int`, `GuardSpawner.guardsToSpawn`) — Field of type `int`.
  - [public] `maxDistanceToSpawn` (`float`, `GuardSpawner.maxDistanceToSpawn`) — Field of type `float`.
  - [public] `minDistanceToSpawn` (`float`, `GuardSpawner.minDistanceToSpawn`) — Field of type `float`.
  - [public] `minTimeBetweenSpawn` (`float`, `GuardSpawner.minTimeBetweenSpawn`) — Field of type `float`.
  - [public] `noMelee` (`bool`, `GuardSpawner.noMelee`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `openPos` (`Vector2`, `GuardSpawner.openPos`) — Field of type `Vector2`.
  - [public] `openProgress` (`float`, `GuardSpawner.openProgress`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `GuardSpawner.#ctor()` -> `void` — Returns `void`.
  - [public] `GuardSpawner.CreateGuard()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardSpawner.OnDrawGizmosSelected()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardSpawner.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardSpawner.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardSpawner.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GuardSpawner.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `EndLabScript`, `PlayerCamera`, `Sound`, `Utils`

### `GunScript` (`GunScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 32, properties: 1, methods: 10.
- **Поля:**
  - [public] `ammoType` (`GunScript.AmmoType`, `GunScript.ammoType`) — Field of type `GunScript.AmmoType`.
  - [public] `animalDamage` (`float`, `GunScript.animalDamage`) — Field of type `float`.
  - [public] `barrel` (`Transform`, `GunScript.barrel`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `GunScript.body`) — Property of type `Body`.
  - [public] `conditionLossPerShot` (`float`, `GunScript.conditionLossPerShot`) — Field of type `float`.
  - [public] `customRack` (`AudioClip`, `GunScript.customRack`) — Field of type `AudioClip`.
  - [public] `customUnrack` (`AudioClip`, `GunScript.customUnrack`) — Field of type `AudioClip`.
  - [public] `desiredGasTime` (`float`, `GunScript.desiredGasTime`) — Field of type `float`.
  - [public] `feedType` (`GunScript.FeedType`, `GunScript.feedType`) — Field of type `GunScript.FeedType`.
  - [public] `fireSound` (`AudioClip`, `GunScript.fireSound`) — Field of type `AudioClip`.
  - [public] `firingMode` (`GunScript.FiringMode`, `GunScript.firingMode`) — Field of type `GunScript.FiringMode`.
  - [public] `firingPinStruck` (`bool`, `GunScript.firingPinStruck`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `gasTime` (`float`, `GunScript.gasTime`) — Field of type `float`.
  - [public] `hasMag` (`bool`, `GunScript.hasMag`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `it` (`Item`, `GunScript.it`) — Field of type `Item`.
  - [public] `knockBack` (`float`, `GunScript.knockBack`) — Field of type `float`.
  - [public] `lastRacked` (`bool`, `GunScript.lastRacked`) — Field of type `bool`.
  - [public] `loudness` (`float`, `GunScript.loudness`) — Field of type `float`.
  - [public] `magCapacity` (`int`, `GunScript.magCapacity`) — Field of type `int`.
  - [public] `muzzleParticle` (`ParticleSystem`, `GunScript.muzzleParticle`) — Field of type `ParticleSystem`.
  - [public] `normalSprite` (`Sprite`, `GunScript.normalSprite`) — Field of type `Sprite`.
  - [public] `normalSpriteNoMag` (`Sprite`, `GunScript.normalSpriteNoMag`) — Field of type `Sprite`.
  - [public] `racked` (`bool`, `GunScript.racked`) — Field of type `bool`.
  - [public] `rackedSprite` (`Sprite`, `GunScript.rackedSprite`) — Field of type `Sprite`.
  - [public] `rackedSpriteNoMag` (`Sprite`, `GunScript.rackedSpriteNoMag`) — Field of type `Sprite`.
  - [non-public, reflection/Harmony only] `render` (`SpriteRenderer`, `GunScript.render`) — Field of type `SpriteRenderer`.
  - [public] `roundInChamber` (`GunScript.RoundInChamber`, `GunScript.roundInChamber`) — Field of type `GunScript.RoundInChamber`.
  - [public] `roundsInMag` (`int`, `GunScript.roundsInMag`) — Field of type `int`.
  - [public] `safe` (`bool`, `GunScript.safe`) — Field of type `bool`.
  - [public] `shotsPerFire` (`int`, `GunScript.shotsPerFire`) — Field of type `int`.
  - [public] `structureDamage` (`float`, `GunScript.structureDamage`) — Field of type `float`.
  - [public] `triggerPressed` (`bool`, `GunScript.triggerPressed`) — Field of type `bool`.
  - [public] `verticalSpread` (`float`, `GunScript.verticalSpread`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `GunScript.#ctor()` -> `void` — Returns `void`.
  - [public] `GunScript.Fire(bool)` -> `void` — Returns `void` (bool suicide).
  - [public] `GunScript.JamChance()` -> `float` — Returns `float`.
  - [public] `GunScript.LoadMag(AmmoScript)` -> `void` — Returns `void` (AmmoScript ammo).
  - [non-public, reflection/Harmony only] `GunScript.Start()` -> `void` — Returns `void`.
  - [public] `GunScript.ToggleSafety()` -> `void` — Returns `void`.
  - [public] `GunScript.TryRack()` -> `void` — Returns `void`.
  - [public] `GunScript.UnloadMag()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GunScript.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GunScript.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `AmmoScript`, `Body`, `FireInfo`, `Item`, `PlayerCamera`, `Sound`, `SteamManager`, `TurretScript`

### `GunScript+AmmoType` (`GunScript.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Pistol` (`GunScript.AmmoType`, `GunScript+AmmoType.Pistol`) — Field of type `GunScript.AmmoType`.
  - [public static] `Rifle` (`GunScript.AmmoType`, `GunScript+AmmoType.Rifle`) — Field of type `GunScript.AmmoType`.
  - [public static] `Shotgun` (`GunScript.AmmoType`, `GunScript+AmmoType.Shotgun`) — Field of type `GunScript.AmmoType`.
- **Harmony-точки:** нет.

### `GunScript+FeedType` (`GunScript.cs`) [public]
- **Роль:** Enum; fields: 2, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Direct` (`GunScript.FeedType`, `GunScript+FeedType.Direct`) — Field of type `GunScript.FeedType`.
  - [public static] `Mag` (`GunScript.FeedType`, `GunScript+FeedType.Mag`) — Field of type `GunScript.FeedType`.
- **Harmony-точки:** нет.

### `GunScript+FiringMode` (`GunScript.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Auto` (`GunScript.FiringMode`, `GunScript+FiringMode.Auto`) — Field of type `GunScript.FiringMode`.
  - [public static] `Pump` (`GunScript.FiringMode`, `GunScript+FiringMode.Pump`) — Field of type `GunScript.FiringMode`.
  - [public static] `SemiAuto` (`GunScript.FiringMode`, `GunScript+FiringMode.SemiAuto`) — Field of type `GunScript.FiringMode`.
- **Harmony-точки:** нет.

### `GunScript+RoundInChamber` (`GunScript.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Casing` (`GunScript.RoundInChamber`, `GunScript+RoundInChamber.Casing`) — Field of type `GunScript.RoundInChamber`.
  - [public static] `None` (`GunScript.RoundInChamber`, `GunScript+RoundInChamber.None`) — Field of type `GunScript.RoundInChamber`.
  - [public static] `Round` (`GunScript.RoundInChamber`, `GunScript+RoundInChamber.Round`) — Field of type `GunScript.RoundInChamber`.
- **Harmony-точки:** нет.

### `GunmineScript` (`GunmineScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 2.
- **Поля:**
  - [public] `cooldown` (`float`, `GunmineScript.cooldown`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `didReload` (`bool`, `GunmineScript.didReload`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `GunmineScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `GunmineScript.OnWillRenderObject()` -> `void` — Returns `void`.
- **Связи:** `FireInfo`, `Sound`, `TurretScript`

### `HandCrankMinigame` (`HandCrankMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 4, properties: 0, methods: 9.
- **Поля:**
  - [public] `crank` (`RectTransform`, `HandCrankMinigame.crank`) — Field of type `RectTransform`.
  - [public] `handle` (`RectTransform`, `HandCrankMinigame.handle`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `held` (`bool`, `HandCrankMinigame.held`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `HandCrankMinigame.source`) — Field of type `AudioSource`.
- **Harmony-точки:**
  - [public] `HandCrankMinigame.#ctor()` -> `void` — Returns `void`.
  - [public static] `HandCrankMinigame.GetAngleFromVector(Vector2)` -> `float` — Returns `float` (Vector2 dir).
  - [public static] `HandCrankMinigame.GetVectorFromAngle(float)` -> `Vector2` — Returns `Vector2` (float angle).
  - [public] `HandCrankMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `HandCrankMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `HandCrankMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `HandCrankMinigame.PhysicsUpdate(float)` -> `void` — Returns `void` (float deltaTime).
  - [public] `HandCrankMinigame.Start()` -> `void` — Returns `void`.
  - [public] `HandCrankMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `BatteryItem`, `Minigame`, `MinigameBase`

### `HearDamageSound` (`HearDamageSound.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `HearDamageSound.source`) — Field of type `AudioSource`.
- **Harmony-точки:**
  - [public] `HearDamageSound.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `HearDamageSound.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `HearDamageSound.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `PlayerCamera`

### `Heater` (`Heater.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 5, properties: 2, methods: 5.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `Heater.body`) — Property of type `Body`.
  - [public] `cooker` (`bool`, `Heater.cooker`) — Field of type `bool`.
  - [public] `desiredTemp` (`float`, `Heater.desiredTemp`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `isHeater` (`bool { get; }`, `Heater.isHeater`) — Property of type `bool`.
  - [non-public, reflection/Harmony only] `lastTime` (`float`, `Heater.lastTime`) — Field of type `float`.
  - [public] `maxDistance` (`float`, `Heater.maxDistance`) — Field of type `float`.
  - [public] `tempLerpStrength` (`float`, `Heater.tempLerpStrength`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `Heater.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Heater.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `Heater.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Heater.get_body()` -> `Body` — Returns `Body`.
  - [non-public, reflection/Harmony only] `Heater.get_isHeater()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `Item`, `ItemInfo`, `PlayerCamera`, `Sound`

### `HitFlash` (`HitFlash.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 2.
- **Поля:**
  - [public] `clr` (`Color`, `HitFlash.clr`) — Field of type `Color`.
  - [non-public, reflection/Harmony only] `time` (`float`, `HitFlash.time`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `HitFlash.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `HitFlash.Update()` -> `void` — Returns `void`.

### `HookPoint` (`HookPoint.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 2.
- **Поля:**
  - [public] `hook` (`GrapplingHook`, `HookPoint.hook`) — Field of type `GrapplingHook`.
- **Harmony-точки:**
  - [public] `HookPoint.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `HookPoint.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
- **Связи:** `GrapplingHook`

### `HotModifier` (`HotModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `HotModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `HotModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `HotModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `IKHandle` (`IKHandle.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 7, properties: 2, methods: 10.
- **Поля:**
  - [public static] `ITERATIONS` (`int`, `IKHandle.ITERATIONS`) — Field of type `int`.
  - [public] `alwaysUpdate` (`bool`, `IKHandle.alwaysUpdate`) — Field of type `bool`.
  - [public] `doPos` (`bool`, `IKHandle.doPos`) — Field of type `bool`.
  - [public] `lineRenderer` (`LineRenderer { get; set; }`, `IKHandle.lineRenderer`) — Property of type `LineRenderer`.
  - [public] `maxLength` (`float { get; set; }`, `IKHandle.maxLength`) — Property of type `float`.
  - [non-public static, reflection/Harmony only] `mc` (`Camera`, `IKHandle.mc`) — Field of type `Camera`.
  - [public] `rootPos` (`Vector2`, `IKHandle.rootPos`) — Field of type `Vector2`.
  - [public] `segments` (`List<IKSegment>`, `IKHandle.segments`) — Field of type `List<IKSegment>`.
  - [public] `targetPos` (`Vector2`, `IKHandle.targetPos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `IKHandle.#cctor()` -> `void` — Returns `void`.
  - [public] `IKHandle.#ctor()` -> `void` — Returns `void`.
  - [public] `IKHandle.RecalculateLength()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `IKHandle.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `IKHandle.Update()` -> `void` — Returns `void`.
  - [public] `IKHandle.UpdateIK()` -> `void` — Returns `void`.
  - [public] `IKHandle.get_lineRenderer()` -> `LineRenderer` — Returns `LineRenderer`.
  - [public] `IKHandle.get_maxLength()` -> `float` — Returns `float`.
  - [non-public, reflection/Harmony only] `IKHandle.set_lineRenderer(LineRenderer)` -> `void` — Returns `void` (LineRenderer value).
  - [non-public, reflection/Harmony only] `IKHandle.set_maxLength(float)` -> `void` — Returns `void` (float value).
- **Связи:** `IKSegment`, `WorldGeneration`

### `IKSegment` (`IKSegment.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `length` (`float`, `IKSegment.length`) — Field of type `float`.
  - [public] `pos` (`Vector2`, `IKSegment.pos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `IKSegment.#ctor()` -> `void` — Returns `void`.

### `ISimEntity` (`ISimEntity.cs`) [public]
- **Роль:** Interface; fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `ISimEntity.CheckCurrentChunk(ChunkScript)` -> `void` — Returns `void` (ChunkScript chunk).
  - [public] `ISimEntity.ChunkUpdate()` -> `void` — Returns `void`.
- **Связи:** `ChunkScript`

### `ImageCycle` (`ImageCycle.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `image` (`UnityEngine.UI.Image`, `ImageCycle.image`) — Field of type `Image`.
  - [non-public, reflection/Harmony only] `index` (`int`, `ImageCycle.index`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `lastTime` (`float`, `ImageCycle.lastTime`) — Field of type `float`.
  - [public] `sprites` (`List<Sprite>`, `ImageCycle.sprites`) — Field of type `List<Sprite>`.
- **Harmony-точки:**
  - [public] `ImageCycle.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ImageCycle.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ImageCycle.Update()` -> `void` — Returns `void`.
- **Связи:** `PlayerCamera`

### `InfestedModifier` (`InfestedModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `InfestedModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `InfestedModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `InfestedModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `InvButton` (`InvButton.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 15, properties: 2, methods: 10.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `InvButton.body`) — Property of type `Body`.
  - [public] `centerButtons` (`bool`, `InvButton.centerButtons`) — Field of type `bool`.
  - [public] `hovered` (`bool`, `InvButton.hovered`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `image` (`UnityEngine.UI.Image`, `InvButton.image`) — Field of type `Image`.
  - [public] `isBody` (`bool { get; }`, `InvButton.isBody`) — Property of type `bool`.
  - [public] `itemCond` (`UnityEngine.UI.Image`, `InvButton.itemCond`) — Field of type `Image`.
  - [public] `itemImg` (`UnityEngine.UI.Image`, `InvButton.itemImg`) — Field of type `Image`.
  - [public] `locked` (`UnityEngine.UI.Image`, `InvButton.locked`) — Field of type `Image`.
  - [public] `maxImageSize` (`float`, `InvButton.maxImageSize`) — Field of type `float`.
  - [public] `miniHovered` (`bool`, `InvButton.miniHovered`) — Field of type `bool`.
  - [public] `mutedSprite` (`Sprite`, `InvButton.mutedSprite`) — Field of type `Sprite`.
  - [public] `normalSprite` (`Sprite`, `InvButton.normalSprite`) — Field of type `Sprite`.
  - [public] `refItem` (`Item`, `InvButton.refItem`) — Field of type `Item`.
  - [public] `slot` (`int`, `InvButton.slot`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `tooltip` (`UITooltip`, `InvButton.tooltip`) — Field of type `UITooltip`.
  - [public] `waterFill` (`UnityEngine.UI.Image`, `InvButton.waterFill`) — Field of type `Image`.
  - [public] `woundView` (`bool`, `InvButton.woundView`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `InvButton.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `InvButton.Awake()` -> `void` — Returns `void`.
  - [public] `InvButton.GetItem()` -> `Item` — Returns `Item`.
  - [public] `InvButton.Overlaps(List<UnityEngine.EventSystems.RaycastResult>)` -> `bool` — Возвращает `bool` (List<UnityEngine.EventSystems.RaycastResult> casts).
  - [public] `InvButton.TryGetItem(out Item)` -> `bool` — Returns `bool` (out Item item).
  - [non-public, reflection/Harmony only] `InvButton.Update()` -> `void` — Returns `void`.
  - [public] `InvButton.UpdateGraphic()` -> `void` — Returns `void`.
  - [public] `InvButton.UpdateRefs()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `InvButton.get_body()` -> `Body` — Returns `Body`.
  - [public] `InvButton.get_isBody()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `Container`, `InventorySlot`, `Item`, `ItemInfo`, `PlayerCamera`, `UITooltip`, `Utils`, `WaterContainerItem`

### `InventorySlot` (`InventorySlot.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 8, properties: 2, methods: 5.
- **Поля:**
  - [public] `armPowerMult` (`float { get; }`, `InventorySlot.armPowerMult`) — Property of type `float`.
  - [public] `body` (`Body`, `InventorySlot.body`) — Field of type `Body`.
  - [public] `canPickUp` (`bool { get; }`, `InventorySlot.canPickUp`) — Property of type `bool`.
  - [public] `dropWhenUnconscious` (`bool`, `InventorySlot.dropWhenUnconscious`) — Field of type `bool`.
  - [public] `isHand` (`bool`, `InventorySlot.isHand`) — Field of type `bool`.
  - [public] `isMainHand` (`bool`, `InventorySlot.isMainHand`) — Field of type `bool`.
  - [public] `limb` (`Limb`, `InventorySlot.limb`) — Field of type `Limb`.
  - [public] `slot` (`int`, `InventorySlot.slot`) — Field of type `int`.
  - [public] `spriteSortOrder` (`int`, `InventorySlot.spriteSortOrder`) — Field of type `int`.
  - [public] `useLimbs` (`Limb[]`, `InventorySlot.useLimbs`) — Field of type `Limb[]`.
- **Harmony-точки:**
  - [public] `InventorySlot.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `InventorySlot.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `InventorySlot.Update()` -> `void` — Returns `void`.
  - [public] `InventorySlot.get_armPowerMult()` -> `float` — Returns `float`.
  - [public] `InventorySlot.get_canPickUp()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `Limb`

### `IonizedModifier` (`IonizedModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `IonizedModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `IonizedModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `IonizedModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `Item` (`Item.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 16, properties: 6, methods: 30.
- **Поля:**
  - [public static] `ColorSwatches` (`Color[]`, `Item.ColorSwatches`) — Field of type `Color[]`.
  - [public static] `GlobalItems` (`Dictionary<string,ItemInfo>`, `Item.GlobalItems`) — Field of type `Dictionary<string,ItemInfo>`.
  - [public] `Stats` (`ItemInfo { get; }`, `Item.Stats`) — Property of type `ItemInfo`.
  - [public] `affect` (`LiquidAffect`, `Item.affect`) — Field of type `LiquidAffect`.
  - [public static] `allItems` (`List<Item>`, `Item.allItems`) — Field of type `List<Item>`.
  - [public] `battery` (`BatteryItem`, `Item.battery`) — Field of type `BatteryItem`.
  - [public] `canGetWet` (`bool { get; set; }`, `Item.canGetWet`) — Property of type `bool`.
  - [public] `colorSwatch` (`int`, `Item.colorSwatch`) — Field of type `int`.
  - [public] `condition` (`float`, `Item.condition`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `cont` (`Container`, `Item.cont`) — Field of type `Container`.
  - [public] `container` (`Container { get; }`, `Item.container`) — Property of type `Container`.
  - [public] `currentChunk` (`UnityEngine.Tilemaps.TilemapRenderer`, `Item.currentChunk`) — Field of type `TilemapRenderer`.
  - [public] `decayMultiplier` (`float`, `Item.decayMultiplier`) — Field of type `float`.
  - [public] `favourited` (`bool`, `Item.favourited`) — Field of type `bool`.
  - [public] `fullName` (`string { get; }`, `Item.fullName`) — Property of type `string`.
  - [public] `id` (`string`, `Item.id`) — Field of type `string`.
  - [public] `isWet` (`bool { get; }`, `Item.isWet`) — Property of type `bool`.
  - [public static] `itemFloating` (`bool`, `Item.itemFloating`) — Field of type `bool`.
  - [public] `label` (`string`, `Item.label`) — Field of type `string`.
  - [public] `rb` (`Rigidbody2D`, `Item.rb`) — Field of type `Rigidbody2D`.
  - [public] `totalWeight` (`float { get; }`, `Item.totalWeight`) — Property of type `float`.
  - [public] `wetTime` (`float`, `Item.wetTime`) — Field of type `float`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `Item.#cctor()` -> `void` — Returns `void`.
  - [public] `Item.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Item.Awake()` -> `void` — Returns `void`.
  - [public] `Item.Defibrillate(Item.DefibInfo)` -> `void` — Returns `void` (Item.DefibInfo info).
  - [public static] `Item.DoAmputate(Item,Limb)` -> `void` — Returns `void` (Item item, Limb limb).
  - [public static] `Item.DrawBlood(WaterContainerItem,Limb,Item)` -> `void` — Returns `void` (WaterContainerItem wat, Limb limb, Item item).
  - [public static] `Item.GetItem(string)` -> `ItemInfo` — Returns `ItemInfo` (string id).
  - [public static] `Item.GetQualityThatMeetsCriteria(CraftingQuality,List<CraftingQuality>)` -> `CraftingQuality` — Returns `CraftingQuality` (CraftingQuality target, List<CraftingQuality> list).
  - [public static] `Item.GetRandomItem()` -> `string` — Returns `string`.
  - [public] `Item.HandleDecay()` -> `void` — Returns `void`.
  - [public static] `Item.HasCommonQuality(CraftingQuality,List<CraftingQuality>)` -> `CraftingQuality` — Returns `CraftingQuality` (CraftingQuality target, List<CraftingQuality> list).
  - [non-public, reflection/Harmony only] `Item.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `Item.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Item.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public] `Item.ParentContainer()` -> `Container` — Returns `Container`.
  - [public static] `Item.PegLimbInfo()` -> `Limb.ProstheticInfo` — Returns `Limb.ProstheticInfo`.
  - [public] `Item.SetCondition(float)` -> `void` — Returns `void` (float newCond).
  - [public static] `Item.SetupItems()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Item.Start()` -> `void` — Returns `void`.
  - [public] `Item.TimeUntilDecayed()` -> `TimeSpan` — Returns `TimeSpan`.
  - [public] `Item.TryGetParentContainer(out Container)` -> `bool` — Returns `bool` (out Container cont).
  - [public static] `Item.TryProsthesisRepair(Item,Limb,int,string)` -> `void` — Returns `void` (Item item, Limb limb, int holeCount, string prosthesisType).
  - [non-public, reflection/Harmony only] `Item.Update()` -> `void` — Returns `void`.
  - [public] `Item.get_Stats()` -> `ItemInfo` — Returns `ItemInfo`.
  - [public] `Item.get_canGetWet()` -> `bool` — Returns `bool`.
  - [public] `Item.get_container()` -> `Container` — Returns `Container`.
  - [public] `Item.get_fullName()` -> `string` — Returns `string`.
  - [public] `Item.get_isWet()` -> `bool` — Returns `bool`.
  - [public] `Item.get_totalWeight()` -> `float` — Returns `float`.
  - [non-public, reflection/Harmony only] `Item.set_canGetWet(bool)` -> `void` — Returns `void` (bool value).
- **Связи:** `AmputationMinigame`, `BatteryInfo`, `BatteryItem`, `Body`, `Container`, `CraftingQuality`, `FluidManager`, `ItemInfo`, `ItemInfo+Use`, `ItemInfo+UseLimb`

### `Item+DefibInfo` (`Item.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `chance` (`float`, `Item+DefibInfo.chance`) — Field of type `float`.
  - [public] `limb` (`Limb`, `Item+DefibInfo.limb`) — Field of type `Limb`.
- **Harmony-точки:**
  - [public] `Item+DefibInfo.#ctor()` -> `void` — Returns `void`.
- **Связи:** `Limb`

### `ItemDrop` (`ItemDrop.cs`) [public]
- **Роль:** Class (: `object`); fields: 4, properties: 0, methods: 1.
- **Поля:**
  - [public] `chance` (`float`, `ItemDrop.chance`) — Field of type `float`.
  - [public] `conditionMax` (`float`, `ItemDrop.conditionMax`) — Field of type `float`.
  - [public] `conditionMin` (`float`, `ItemDrop.conditionMin`) — Field of type `float`.
  - [public] `id` (`string`, `ItemDrop.id`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `ItemDrop.#ctor()` -> `void` — Returns `void`.

### `ItemInfo` (`ItemInfo.cs`) [public]
- **Роль:** Class (: `object`); fields: 35, properties: 0, methods: 7.
- **Поля:**
  - [non-public, reflection/Harmony only] `actualTags` (`string[]`, `ItemInfo.actualTags`) — Field of type `string[]`.
  - [public] `autoAttack` (`bool`, `ItemInfo.autoAttack`) — Field of type `bool`.
  - [public] `category` (`string`, `ItemInfo.category`) — Field of type `string`.
  - [public] `combineable` (`bool`, `ItemInfo.combineable`) — Field of type `bool`.
  - [public] `decayInfo` (`byte`, `ItemInfo.decayInfo`) — Field of type `byte`.
  - [public] `decayMinutes` (`float`, `ItemInfo.decayMinutes`) — Field of type `float`.
  - [public] `description` (`string`, `ItemInfo.description`) — Field of type `string`.
  - [public] `desiredWearLimb` (`string`, `ItemInfo.desiredWearLimb`) — Field of type `string`.
  - [public] `destroyAtZeroCondition` (`bool`, `ItemInfo.destroyAtZeroCondition`) — Field of type `bool`.
  - [public] `fullName` (`string`, `ItemInfo.fullName`) — Field of type `string`.
  - [public] `ignoreDepression` (`bool`, `ItemInfo.ignoreDepression`) — Field of type `bool`.
  - [public] `jumpHeightMultChange` (`float`, `ItemInfo.jumpHeightMultChange`) — Field of type `float`.
  - [public] `onlyHoldInHands` (`bool`, `ItemInfo.onlyHoldInHands`) — Field of type `bool`.
  - [public] `qualities` (`List<CraftingQuality>`, `ItemInfo.qualities`) — Field of type `List<CraftingQuality>`.
  - [public] `rec` (`Recognition`, `ItemInfo.rec`) — Field of type `Recognition`.
  - [public] `rotSpeed` (`float`, `ItemInfo.rotSpeed`) — Field of type `float`.
  - [public] `scaleWeightWithCondition` (`bool`, `ItemInfo.scaleWeightWithCondition`) — Field of type `bool`.
  - [public] `secret` (`bool`, `ItemInfo.secret`) — Field of type `bool`.
  - [public] `slotRotation` (`float`, `ItemInfo.slotRotation`) — Field of type `float`.
  - [public] `tags` (`string`, `ItemInfo.tags`) — Field of type `string`.
  - [public] `untradeable` (`bool`, `ItemInfo.untradeable`) — Field of type `bool`.
  - [public] `usable` (`bool`, `ItemInfo.usable`) — Field of type `bool`.
  - [public] `usableOnLimb` (`bool`, `ItemInfo.usableOnLimb`) — Field of type `bool`.
  - [public] `usableWithLMB` (`bool`, `ItemInfo.usableWithLMB`) — Field of type `bool`.
  - [public] `useAction` (`ItemInfo.Use`, `ItemInfo.useAction`) — Field of type `ItemInfo.Use`.
  - [public] `useLimbAction` (`ItemInfo.UseLimb`, `ItemInfo.useLimbAction`) — Field of type `ItemInfo.UseLimb`.
  - [public] `value` (`int`, `ItemInfo.value`) — Field of type `int`.
  - [public] `wearSlotId` (`string`, `ItemInfo.wearSlotId`) — Field of type `string`.
  - [public] `wearable` (`bool`, `ItemInfo.wearable`) — Field of type `bool`.
  - [public] `wearableArmor` (`float`, `ItemInfo.wearableArmor`) — Field of type `float`.
  - [public] `wearableCanBeHeld` (`bool`, `ItemInfo.wearableCanBeHeld`) — Field of type `bool`.
  - [public] `wearableHitDurabilityLossMultiplier` (`float`, `ItemInfo.wearableHitDurabilityLossMultiplier`) — Field of type `float`.
  - [public] `wearableIsolation` (`float`, `ItemInfo.wearableIsolation`) — Field of type `float`.
  - [public] `wearableVisualOffset` (`int`, `ItemInfo.wearableVisualOffset`) — Field of type `int`.
  - [public] `weight` (`float`, `ItemInfo.weight`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ItemInfo.#ctor()` -> `void` — Returns `void`.
  - [public] `ItemInfo.ActuallyUsableOnLimb(Item)` -> `bool` — Returns `bool` (Item item).
  - [public] `ItemInfo.DefaultValue()` -> `int` — Returns `int`.
  - [public] `ItemInfo.GetTags()` -> `string[]` — Returns `string[]`.
  - [public] `ItemInfo.GetValue(Item)` -> `int` — Returns `int` (Item item).
  - [public] `ItemInfo.HasTag(string)` -> `bool` — Returns `bool` (string tag).
  - [public] `ItemInfo.SetTags()` -> `void` — Returns `void`.
- **Связи:** `CraftingQuality`, `Item`, `Recognition`
