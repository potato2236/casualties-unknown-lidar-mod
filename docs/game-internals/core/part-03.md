# Part 03 (`core/part-03.md`)

> Справочник подсистемы игры.
>
> **Примечание по доступу:** члены с пометкой `[non-public, reflection/Harmony only]` недоступны для прямых вызовов и `nameof(...)` в C# — используйте строковые имена в `[HarmonyPatch]` или `AccessTools` / рефлексию.

## Содержание

CrystalKinetic • CrystalMetamorphic • CrystalMimic • CrystalSeptic • CrystalShy • CrystalTeleport • CrystalTemperature • CrystalUnstable • CustomItemBehaviour • DamageNumberScript • Damageable • DamagingCrate • DelayedAchievement • DestroyWithChance • DislocationMinigame • DrillPod • DroneScript • DroneTrack • DryModifier • DuneMode • ECGVisualizer • EPdaScript • ElderThornbackBehaviour • EndLabScript • EscapeCourse • ExperimentOscillate • ExplosionParams • Eye • FacialExpression • FanTrap • FastNoiseLite • FastNoiseLite+CellularDistanceFunction • FastNoiseLite+CellularReturnType • FastNoiseLite+DomainWarpType • FastNoiseLite+FractalType • FastNoiseLite+NoiseType • FastNoiseLite+RotationType3D • FastNoiseLite+TransformType3D • FilledImagePP • FireInfo

---

### `CrystalKinetic` (`CrystalKinetic.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 2, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `cooldown` (`float`, `CrystalKinetic.cooldown`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `origPos` (`Vector2`, `CrystalKinetic.origPos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `CrystalKinetic.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalKinetic.Start()` -> `void` — Returns `void`.
  - [public] `CrystalKinetic.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalKinetic.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `CrystalEffect`, `PlayerCamera`, `Shaker`, `Sound`, `Utils`

### `CrystalMetamorphic` (`CrystalMetamorphic.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 1, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `CrystalMetamorphic.activated`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `CrystalMetamorphic.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalMetamorphic.Start()` -> `void` — Returns `void`.
  - [public] `CrystalMetamorphic.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
- **Связи:** `BuildingEntity`, `CrystalEffect`, `Item`, `PlayerCamera`, `Sound`, `Utils`

### `CrystalMimic` (`CrystalMimic.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 2, properties: 0, methods: 5.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `CrystalMimic.activated`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `enemyCount` (`int`, `CrystalMimic.enemyCount`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `CrystalMimic.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalMimic.Hit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalMimic.Start()` -> `void` — Returns `void`.
  - [public] `CrystalMimic.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalMimic.Update()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `CrystalEffect`, `CrystalEnemy`, `Sound`, `Utils`

### `CrystalSeptic` (`CrystalSeptic.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `CrystalSeptic.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalSeptic.Start()` -> `void` — Returns `void`.
  - [public] `CrystalSeptic.Update()` -> `void` — Returns `void`.
- **Связи:** `CrystalBehaviour`, `CrystalEffect`, `PlayerCamera`, `Utils`

### `CrystalShy` (`CrystalShy.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 1, properties: 0, methods: 2.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `CrystalShy.activated`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `CrystalShy.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalShy.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
- **Связи:** `CrystalEffect`, `Sound`, `Utils`

### `CrystalTeleport` (`CrystalTeleport.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `CrystalTeleport.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalTeleport.Start()` -> `void` — Returns `void`.
  - [public] `CrystalTeleport.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
- **Связи:** `Body`, `CrystalBehaviour`, `CrystalEffect`, `PlayerCamera`, `Sound`, `Utils`, `WorldGeneration`

### `CrystalTemperature` (`CrystalTemperature.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 1, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `sprite` (`SpriteRenderer`, `CrystalTemperature.sprite`) — Field of type `SpriteRenderer`.
- **Harmony-точки:**
  - [public] `CrystalTemperature.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalTemperature.Start()` -> `void` — Returns `void`.
  - [public] `CrystalTemperature.Update()` -> `void` — Returns `void`.
- **Связи:** `CrystalBehaviour`, `CrystalEffect`, `Utils`

### `CrystalUnstable` (`CrystalUnstable.cs`) [non-public, reflection/Harmony only]
- **Роль:** Class (: `CrystalEffect`); fields: 3, properties: 0, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `origPos` (`Vector2`, `CrystalUnstable.origPos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `timer` (`float`, `CrystalUnstable.timer`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `timerStarted` (`bool`, `CrystalUnstable.timerStarted`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `CrystalUnstable.#ctor()` -> `void` — Returns `void`.
  - [public] `CrystalUnstable.Hit(AttackInfo)` -> `void` — Returns `void` (AttackInfo atk).
  - [public] `CrystalUnstable.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CrystalUnstable.StartTimer(Body)` -> `void` — Returns `void` (Body body).
  - [public] `CrystalUnstable.Touched(GameObject)` -> `void` — Returns `void` (GameObject touched).
  - [public] `CrystalUnstable.Update()` -> `void` — Returns `void`.
- **Связи:** `AttackInfo`, `Body`, `CrystalBehaviour`, `CrystalEffect`, `ExplosionParams`, `PlayerCamera`, `RangeF`, `Sound`, `Talker`, `Utils`

### `CustomItemBehaviour` (`CustomItemBehaviour.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 5.
- **Поля:**
  - [public] `data` (`object[]`, `CustomItemBehaviour.data`) — Field of type `object[]`.
  - [non-public, reflection/Harmony only] `item` (`Item`, `CustomItemBehaviour.item`) — Field of type `Item`.
  - [public] `state` (`int`, `CustomItemBehaviour.state`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `CustomItemBehaviour.#ctor()` -> `void` — Returns `void`.
  - [public] `CustomItemBehaviour.CryoActivate()` -> `void` — Returns `void`.
  - [public] `CustomItemBehaviour.DynamiteExplode()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `CustomItemBehaviour.Start()` -> `void` — Returns `void`.
  - [public] `CustomItemBehaviour.Update()` -> `void` — Returns `void`.
- **Связи:** `BatteryItem`, `Body`, `Container`, `CrystalEnemy`, `ExplosionParams`, `FluidManager`, `Item`, `KeyBinds`, `Locale`, `PlayerCamera`

### `DamageNumberScript` (`DamageNumberScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `DamageNumberScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DamageNumberScript.Update()` -> `void` — Returns `void`.

### `Damageable` (`Damageable.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `Damageable.build`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `item` (`Item`, `Damageable.item`) — Field of type `Item`.
- **Harmony-точки:**
  - [public] `Damageable.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Damageable.Awake()` -> `void` — Returns `void`.
  - [public] `Damageable.Damage(float)` -> `void` — Returns `void` (float damage).
- **Связи:** `BuildingEntity`, `Item`

### `DamagingCrate` (`DamagingCrate.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 5.
- **Поля:**
  - [non-public, reflection/Harmony only] `prevFrameSpeed` (`Vector2`, `DamagingCrate.prevFrameSpeed`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `DamagingCrate.rb`) — Field of type `Rigidbody2D`.
  - [public] `stalactiteHitSound` (`string`, `DamagingCrate.stalactiteHitSound`) — Field of type `string`.
  - [public] `type` (`int`, `DamagingCrate.type`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `DamagingCrate.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DamagingCrate.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DamagingCrate.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `DamagingCrate.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DamagingCrate.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Limb`, `Sound`

### `DelayedAchievement` (`DelayedAchievement.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 2.
- **Поля:**
  - [public] `ach` (`string`, `DelayedAchievement.ach`) — Field of type `string`.
  - [public] `timer` (`float`, `DelayedAchievement.timer`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `DelayedAchievement.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DelayedAchievement.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `PlayerCamera`, `SteamManager`

### `DestroyWithChance` (`DestroyWithChance.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 2.
- **Поля:**
  - [public] `chanceToLive` (`float`, `DestroyWithChance.chanceToLive`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `DestroyWithChance.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DestroyWithChance.Start()` -> `void` — Returns `void`.

### `DislocationMinigame` (`DislocationMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 5, properties: 1, methods: 9.
- **Поля:**
  - [non-public, reflection/Harmony only] `FinishSpot` (`Vector2 { get; }`, `DislocationMinigame.FinishSpot`) — Property of type `Vector2`.
  - [non-public, reflection/Harmony only] `bone` (`RectTransform`, `DislocationMinigame.bone`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `boneVelocity` (`Vector2`, `DislocationMinigame.boneVelocity`) — Field of type `Vector2`.
  - [public] `hasWrench` (`bool`, `DislocationMinigame.hasWrench`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `DislocationMinigame.limb`) — Field of type `Limb`.
  - [non-public, reflection/Harmony only] `remainingText` (`TMPro.TextMeshProUGUI`, `DislocationMinigame.remainingText`) — Field of type `TextMeshProUGUI`.
- **Harmony-точки:**
  - [public] `DislocationMinigame.#ctor(Limb,bool)` -> `void` — Returns `void` (Limb limb, bool wrench).
  - [public] `DislocationMinigame.CheckForHit(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
  - [public static] `DislocationMinigame.GetRandomPointOnRightQuarter()` -> `Vector2` — Returns `Vector2`.
  - [public] `DislocationMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `DislocationMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `DislocationMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `DislocationMinigame.Start()` -> `void` — Returns `void`.
  - [public] `DislocationMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
  - [non-public, reflection/Harmony only] `DislocationMinigame.get_FinishSpot()` -> `Vector2` — Returns `Vector2`.
- **Связи:** `Limb`, `Locale`, `Minigame`, `MinigameBase`, `Sound`, `WorldGeneration`

### `DrillPod` (`DrillPod.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 1, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `DrillPod.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `didTeleport` (`bool`, `DrillPod.didTeleport`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `timeHeld` (`float`, `DrillPod.timeHeld`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `working` (`bool`, `DrillPod.working`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `DrillPod.#ctor()` -> `void` — Returns `void`.
  - [public] `DrillPod.OnUse()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DrillPod.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DrillPod.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `Locale`, `PlayerCamera`, `Sound`, `SteamManager`

### `DroneScript` (`DroneScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `active` (`bool`, `DroneScript.active`) — Field of type `bool`.
  - [public] `talker` (`Talker`, `DroneScript.talker`) — Field of type `Talker`.
- **Harmony-точки:**
  - [public] `DroneScript.#ctor()` -> `void` — Returns `void`.
- **Связи:** `Talker`

### `DroneTrack` (`DroneTrack.cs`) [public]
- **Роль:** Class (: `object`); fields: 3, properties: 0, methods: 1.
- **Поля:**
  - [public] `clip` (`AudioClip`, `DroneTrack.clip`) — Field of type `AudioClip`.
  - [public] `timeToFadeIn` (`float`, `DroneTrack.timeToFadeIn`) — Field of type `float`.
  - [public] `timeToFadeOut` (`float`, `DroneTrack.timeToFadeOut`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `DroneTrack.#ctor()` -> `void` — Returns `void`.

### `DryModifier` (`DryModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `DryModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `DryModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `DryModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `FluidManager`, `LayerModifier`, `PlayerCamera`, `WorldGeneration`

### `DuneMode` (`DuneMode.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 5.
- **Поля:**
  - [public static] `dune` (`DuneMode`, `DuneMode.dune`) — Field of type `DuneMode`.
  - [non-public, reflection/Harmony only] `duneMat` (`Material`, `DuneMode.duneMat`) — Field of type `Material`.
  - [non-public, reflection/Harmony only] `objects` (`GameObject[]`, `DuneMode.objects`) — Field of type `GameObject[]`.
  - [non-public static, reflection/Harmony only] `objectsPerFrame` (`int`, `DuneMode.objectsPerFrame`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `DuneMode.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DuneMode.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `DuneMode.OnSceneLoaded(UnityEngine.SceneManagement.Scene,UnityEngine.SceneManagement.LoadSceneMode)` -> `void` — Возвращает `void` (UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode).
  - [public] `DuneMode.ShuffleObjects()` -> `IEnumerator` — Returns `IEnumerator`.
  - [non-public, reflection/Harmony only] `DuneMode.Update()` -> `void` — Returns `void`.
- **Связи:** `Utils`

### `ECGVisualizer` (`ECGVisualizer.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 13, properties: 1, methods: 4.
- **Поля:**
  - [public] `active` (`bool`, `ECGVisualizer.active`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `ECGVisualizer.body`) — Property of type `Body`.
  - [public] `followBody` (`bool`, `ECGVisualizer.followBody`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `height` (`int`, `ECGVisualizer.height`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `img` (`UnityEngine.UI.RawImage`, `ECGVisualizer.img`) — Field of type `RawImage`.
  - [non-public, reflection/Harmony only] `lastY` (`int`, `ECGVisualizer.lastY`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `pixelBuffer` (`Color32[]`, `ECGVisualizer.pixelBuffer`) — Field of type `Color32[]`.
  - [non-public, reflection/Harmony only] `pixelGrid` (`Color32[,]`, `ECGVisualizer.pixelGrid`) — Field of type `Color32[,]`.
  - [non-public, reflection/Harmony only] `tex` (`Texture2D`, `ECGVisualizer.tex`) — Field of type `Texture2D`.
  - [public] `textureSize` (`Vector2Int`, `ECGVisualizer.textureSize`) — Field of type `Vector2Int`.
  - [non-public, reflection/Harmony only] `timeToUpdate` (`float`, `ECGVisualizer.timeToUpdate`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `width` (`int`, `ECGVisualizer.width`) — Field of type `int`.
  - [public] `writeHeight` (`float`, `ECGVisualizer.writeHeight`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `writeX` (`int`, `ECGVisualizer.writeX`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `ECGVisualizer.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ECGVisualizer.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ECGVisualizer.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ECGVisualizer.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `PlayerCamera`

### `EPdaScript` (`EPdaScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 7, properties: 0, methods: 5.
- **Поля:**
  - [public] `hasBeenRead` (`bool`, `EPdaScript.hasBeenRead`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `item` (`Item`, `EPdaScript.item`) — Field of type `Item`.
  - [public] `light` (`SpriteRenderer`, `EPdaScript.light`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `mySprite` (`SpriteRenderer`, `EPdaScript.mySprite`) — Field of type `SpriteRenderer`.
  - [public] `offSprite` (`Sprite`, `EPdaScript.offSprite`) — Field of type `Sprite`.
  - [public] `onSprite` (`Sprite`, `EPdaScript.onSprite`) — Field of type `Sprite`.
  - [public] `savedIndex` (`int`, `EPdaScript.savedIndex`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `EPdaScript.#ctor()` -> `void` — Returns `void`.
  - [public] `EPdaScript.GetText()` -> `string` — Returns `string`.
  - [non-public, reflection/Harmony only] `EPdaScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `EPdaScript.Update()` -> `void` — Returns `void`.
  - [public] `EPdaScript.Use()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Item`, `Locale`, `PlayerCamera`, `ScrollableText`, `Skills`, `SteamManager`, `SurvivorNote`, `Utils`

### `ElderThornbackBehaviour` (`ElderThornbackBehaviour.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 6, properties: 1, methods: 7.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `ElderThornbackBehaviour.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `ElderThornbackBehaviour.build`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `mat` (`Material`, `ElderThornbackBehaviour.mat`) — Field of type `Material`.
  - [public static] `maxDistance` (`float`, `ElderThornbackBehaviour.maxDistance`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `me` (`SpiderHandler`, `ElderThornbackBehaviour.me`) — Field of type `SpiderHandler`.
  - [non-public, reflection/Harmony only] `stage` (`int`, `ElderThornbackBehaviour.stage`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `timeChecked` (`float`, `ElderThornbackBehaviour.timeChecked`) — Field of type `float`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `ElderThornbackBehaviour.#cctor()` -> `void` — Returns `void`.
  - [public] `ElderThornbackBehaviour.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ElderThornbackBehaviour.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ElderThornbackBehaviour.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ElderThornbackBehaviour.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ElderThornbackBehaviour.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ElderThornbackBehaviour.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `BuildingEntity`, `MusicManager`, `PlayerCamera`, `RangeF`, `Sound`, `SpiderHandler`, `SteamManager`, `WorldGeneration`

### `EndLabScript` (`EndLabScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 31, properties: 2, methods: 11.
- **Поля:**
  - [public] `announcer` (`Talker`, `EndLabScript.announcer`) — Field of type `Talker`.
  - [public] `announcerUi` (`TMPro.TextMeshProUGUI`, `EndLabScript.announcerUi`) — Field of type `TextMeshProUGUI`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `EndLabScript.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `cam` (`PlayerCamera { get; }`, `EndLabScript.cam`) — Property of type `PlayerCamera`.
  - [public] `canStartSurgery` (`bool`, `EndLabScript.canStartSurgery`) — Field of type `bool`.
  - [public] `doTimer` (`bool`, `EndLabScript.doTimer`) — Field of type `bool`.
  - [public] `doingEscape` (`bool`, `EndLabScript.doingEscape`) — Field of type `bool`.
  - [public] `doorJoint` (`FixedJoint2D`, `EndLabScript.doorJoint`) — Field of type `FixedJoint2D`.
  - [public] `end1` (`AudioClip`, `EndLabScript.end1`) — Field of type `AudioClip`.
  - [public] `end2` (`AudioClip`, `EndLabScript.end2`) — Field of type `AudioClip`.
  - [public] `endGuardSpawner` (`GuardSpawner`, `EndLabScript.endGuardSpawner`) — Field of type `GuardSpawner`.
  - [public] `escapeCoroutine` (`Coroutine`, `EndLabScript.escapeCoroutine`) — Field of type `Coroutine`.
  - [public] `escapeMusic` (`List<AudioClip>`, `EndLabScript.escapeMusic`) — Field of type `List<AudioClip>`.
  - [public] `exitPoint` (`Vector2`, `EndLabScript.exitPoint`) — Field of type `Vector2`.
  - [public] `injector` (`WaterContainerItem`, `EndLabScript.injector`) — Field of type `WaterContainerItem`.
  - [public static] `instance` (`EndLabScript`, `EndLabScript.instance`) — Field of type `EndLabScript`.
  - [non-public, reflection/Harmony only] `lightIndex` (`int`, `EndLabScript.lightIndex`) — Field of type `int`.
  - [public] `lights` (`List<LampScript>`, `EndLabScript.lights`) — Field of type `List<LampScript>`.
  - [public] `removedHeart` (`GameObject`, `EndLabScript.removedHeart`) — Field of type `GameObject`.
  - [public] `scientist` (`SpriteRenderer`, `EndLabScript.scientist`) — Field of type `SpriteRenderer`.
  - [public] `scientistAnim` (`Animator`, `EndLabScript.scientistAnim`) — Field of type `Animator`.
  - [non-public, reflection/Harmony only] `scientistAnimType` (`int`, `EndLabScript.scientistAnimType`) — Field of type `int`.
  - [public] `scientistCoroutine` (`Coroutine`, `EndLabScript.scientistCoroutine`) — Field of type `Coroutine`.
  - [public] `scientistSprites` (`Sprite[]`, `EndLabScript.scientistSprites`) — Field of type `Sprite[]`.
  - [public] `scientistTalker` (`Talker`, `EndLabScript.scientistTalker`) — Field of type `Talker`.
  - [public] `surgeryDoor` (`CosmeticDoor`, `EndLabScript.surgeryDoor`) — Field of type `CosmeticDoor`.
  - [public] `surgicalDevice` (`BuildingEntity`, `EndLabScript.surgicalDevice`) — Field of type `BuildingEntity`.
  - [public] `thoughtUi` (`TMPro.TextMeshProUGUI`, `EndLabScript.thoughtUi`) — Field of type `TextMeshProUGUI`.
  - [non-public, reflection/Harmony only] `timeLeft` (`float`, `EndLabScript.timeLeft`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `timeSinceEscape` (`float`, `EndLabScript.timeSinceEscape`) — Field of type `float`.
  - [public] `timerTransparency` (`AnimationCurve`, `EndLabScript.timerTransparency`) — Field of type `AnimationCurve`.
  - [public] `timerUi` (`TMPro.TextMeshProUGUI`, `EndLabScript.timerUi`) — Field of type `TextMeshProUGUI`.
  - [public] `turret` (`CeilingTurret`, `EndLabScript.turret`) — Field of type `CeilingTurret`.
- **Harmony-точки:**
  - [public] `EndLabScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `EndLabScript.Awake()` -> `void` — Returns `void`.
  - [public] `EndLabScript.BeginEscapeSequence()` -> `void` — Returns `void`.
  - [public] `EndLabScript.EscapeCoroutine()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `EndLabScript.ForceBaseStats()` -> `void` — Returns `void`.
  - [public] `EndLabScript.ScientistCutscene()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `EndLabScript.SetLightsColor(Color)` -> `void` — Returns `void` (Color color).
  - [non-public, reflection/Harmony only] `EndLabScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `EndLabScript.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `EndLabScript.get_body()` -> `Body` — Returns `Body`.
  - [non-public, reflection/Harmony only] `EndLabScript.get_cam()` -> `PlayerCamera` — Returns `PlayerCamera`.
- **Связи:** `Body`, `BuildingEntity`, `CeilingTurret`, `CosmeticDoor`, `GuardSpawner`, `LampScript`, `Locale`, `MusicManager`, `PlayerCamera`, `Sound`

### `EscapeCourse` (`EscapeCourse.cs`) [public]
- **Роль:** Class (: `TutorialCourse`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `EscapeCourse.#ctor()` -> `void` — Returns `void`.
  - [public] `EscapeCourse.LocaleName()` -> `string` — Returns `string`.
  - [public] `EscapeCourse.Sequence()` -> `IEnumerator` — Returns `IEnumerator`.
- **Связи:** `TutorialCourse`

### `ExperimentOscillate` (`ExperimentOscillate.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 2.
- **Поля:**
  - [non-public, reflection/Harmony only] `index` (`int`, `ExperimentOscillate.index`) — Field of type `int`.
  - [public] `sprites` (`Sprite[]`, `ExperimentOscillate.sprites`) — Field of type `Sprite[]`.
  - [public] `timePerFrame` (`float`, `ExperimentOscillate.timePerFrame`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `tm` (`float`, `ExperimentOscillate.tm`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ExperimentOscillate.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ExperimentOscillate.Update()` -> `void` — Returns `void`.

### `ExplosionParams` (`ExplosionParams.cs`) [public]
- **Роль:** Class (: `object`); fields: 15, properties: 0, methods: 1.
- **Поля:**
  - [public] `bleedAmount` (`RangeF`, `ExplosionParams.bleedAmount`) — Field of type `RangeF`.
  - [public] `bleedChance` (`float`, `ExplosionParams.bleedChance`) — Field of type `float`.
  - [public] `boneBreakChance` (`float`, `ExplosionParams.boneBreakChance`) — Field of type `float`.
  - [public] `disfigureChance` (`float`, `ExplosionParams.disfigureChance`) — Field of type `float`.
  - [public] `dislocationChance` (`float`, `ExplosionParams.dislocationChance`) — Field of type `float`.
  - [public] `dismemberChance` (`float`, `ExplosionParams.dismemberChance`) — Field of type `float`.
  - [public] `muscleDamage` (`RangeF`, `ExplosionParams.muscleDamage`) — Field of type `RangeF`.
  - [public] `position` (`Vector2`, `ExplosionParams.position`) — Field of type `Vector2`.
  - [public] `range` (`float`, `ExplosionParams.range`) — Field of type `float`.
  - [public] `shrapnelChance` (`float`, `ExplosionParams.shrapnelChance`) — Field of type `float`.
  - [public] `skinDamage` (`RangeF`, `ExplosionParams.skinDamage`) — Field of type `RangeF`.
  - [public] `skinDamageChance` (`float`, `ExplosionParams.skinDamageChance`) — Field of type `float`.
  - [public] `sound` (`string`, `ExplosionParams.sound`) — Field of type `string`.
  - [public] `structuralDamage` (`float`, `ExplosionParams.structuralDamage`) — Field of type `float`.
  - [public] `velocity` (`float`, `ExplosionParams.velocity`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ExplosionParams.#ctor()` -> `void` — Returns `void`.
- **Связи:** `RangeF`

### `Eye` (`Eye.cs`) [public]
- **Роль:** Struct; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public] `back` (`Sprite`, `Eye.back`) — Field of type `Sprite`.
  - [public] `front` (`Sprite`, `Eye.front`) — Field of type `Sprite`.
  - [public] `lightMult` (`float`, `Eye.lightMult`) — Field of type `float`.
- **Harmony-точки:** нет.

### `FacialExpression` (`FacialExpression.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 17, properties: 1, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `blinkTime` (`float`, `FacialExpression.blinkTime`) — Field of type `float`.
  - [public] `body` (`Body`, `FacialExpression.body`) — Field of type `Body`.
  - [public] `defaultHead` (`Sprite`, `FacialExpression.defaultHead`) — Field of type `Sprite`.
  - [public] `defaultHeadMouth` (`Sprite`, `FacialExpression.defaultHeadMouth`) — Field of type `Sprite`.
  - [public] `defaultHeadMouthHalf` (`Sprite`, `FacialExpression.defaultHeadMouthHalf`) — Field of type `Sprite`.
  - [public] `disfiguredHead` (`Sprite[]`, `FacialExpression.disfiguredHead`) — Field of type `Sprite[]`.
  - [public] `disfiguredHeadHeal` (`Sprite[]`, `FacialExpression.disfiguredHeadHeal`) — Field of type `Sprite[]`.
  - [public] `disfiguredIndex` (`int`, `FacialExpression.disfiguredIndex`) — Field of type `int`.
  - [public] `disfiguredTimeFullSkin` (`float`, `FacialExpression.disfiguredTimeFullSkin`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `doBackEye` (`bool { get; }`, `FacialExpression.doBackEye`) — Property of type `bool`.
  - [public] `eyeLight` (`UnityEngine.Rendering.Universal.Light2D`, `FacialExpression.eyeLight`) — Field of type `Light2D`.
  - [public] `eyeList` (`List<Eye>`, `FacialExpression.eyeList`) — Field of type `List<Eye>`.
  - [public] `eyeTimeHealed` (`float`, `FacialExpression.eyeTimeHealed`) — Field of type `float`.
  - [public] `eyes` (`SpriteRenderer`, `FacialExpression.eyes`) — Field of type `SpriteRenderer`.
  - [public] `eyesGone` (`Sprite`, `FacialExpression.eyesGone`) — Field of type `Sprite`.
  - [public] `eyesGoneHealed` (`Sprite`, `FacialExpression.eyesGoneHealed`) — Field of type `Sprite`.
  - [public] `head` (`SpriteRenderer`, `FacialExpression.head`) — Field of type `SpriteRenderer`.
  - [public] `nosebleedSprite` (`SpriteRenderer`, `FacialExpression.nosebleedSprite`) — Field of type `SpriteRenderer`.
- **Harmony-точки:**
  - [public] `FacialExpression.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FacialExpression.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FacialExpression.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FacialExpression.get_doBackEye()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `Eye`

### `FanTrap` (`FanTrap.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 12, properties: 0, methods: 8.
- **Поля:**
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `FanTrap.bld`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `desiredSpinSpeed` (`float`, `FanTrap.desiredSpinSpeed`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `dislodged` (`bool`, `FanTrap.dislodged`) — Field of type `bool`.
  - [public] `fan1` (`SpriteRenderer`, `FanTrap.fan1`) — Field of type `SpriteRenderer`.
  - [public] `fan2` (`SpriteRenderer`, `FanTrap.fan2`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `fanProgress` (`float`, `FanTrap.fanProgress`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `front` (`bool[]`, `FanTrap.front`) — Field of type `bool[]`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `FanTrap.rb`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `speedMult` (`float`, `FanTrap.speedMult`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `spinSpeed` (`float`, `FanTrap.spinSpeed`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `spr` (`SpriteRenderer`, `FanTrap.spr`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `src` (`AudioSource`, `FanTrap.src`) — Field of type `AudioSource`.
- **Harmony-точки:**
  - [public] `FanTrap.#ctor()` -> `void` — Returns `void`.
  - [public] `FanTrap.BreakFan(int)` -> `void` — Returns `void` (int index).
  - [public] `FanTrap.DepthForSpin(float)` -> `float` — Returns `float` (float progress).
  - [non-public, reflection/Harmony only] `FanTrap.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FanTrap.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public] `FanTrap.SinForSpin(float)` -> `float` — Returns `float` (float progress).
  - [non-public, reflection/Harmony only] `FanTrap.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FanTrap.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `BuildingEntity`, `Item`, `Limb`, `Locale`, `Sound`, `Utils`, `WorldGeneration`

### `FastNoiseLite` (`FastNoiseLite.cs`) [public]
- **Роль:** Class (: `object`); fields: 27, properties: 0, methods: 81.
- **Поля:**
  - [non-public static, reflection/Harmony only] `Gradients2D` (`float[]`, `FastNoiseLite.Gradients2D`) — Field of type `float[]`.
  - [non-public static, reflection/Harmony only] `Gradients3D` (`float[]`, `FastNoiseLite.Gradients3D`) — Field of type `float[]`.
  - [non-public static, reflection/Harmony only] `INLINE` (`short`, `FastNoiseLite.INLINE`) — Field of type `short`.
  - [non-public static, reflection/Harmony only] `OPTIMISE` (`short`, `FastNoiseLite.OPTIMISE`) — Field of type `short`.
  - [non-public static, reflection/Harmony only] `PrimeX` (`int`, `FastNoiseLite.PrimeX`) — Field of type `int`.
  - [non-public static, reflection/Harmony only] `PrimeY` (`int`, `FastNoiseLite.PrimeY`) — Field of type `int`.
  - [non-public static, reflection/Harmony only] `PrimeZ` (`int`, `FastNoiseLite.PrimeZ`) — Field of type `int`.
  - [non-public static, reflection/Harmony only] `RandVecs2D` (`float[]`, `FastNoiseLite.RandVecs2D`) — Field of type `float[]`.
  - [non-public static, reflection/Harmony only] `RandVecs3D` (`float[]`, `FastNoiseLite.RandVecs3D`) — Field of type `float[]`.
  - [non-public, reflection/Harmony only] `mCellularDistanceFunction` (`FastNoiseLite.CellularDistanceFunction`, `FastNoiseLite.mCellularDistanceFunction`) — Field of type `FastNoiseLite.CellularDistanceFunction`.
  - [non-public, reflection/Harmony only] `mCellularJitterModifier` (`float`, `FastNoiseLite.mCellularJitterModifier`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mCellularReturnType` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite.mCellularReturnType`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [non-public, reflection/Harmony only] `mDomainWarpAmp` (`float`, `FastNoiseLite.mDomainWarpAmp`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mDomainWarpType` (`FastNoiseLite.DomainWarpType`, `FastNoiseLite.mDomainWarpType`) — Field of type `FastNoiseLite.DomainWarpType`.
  - [non-public, reflection/Harmony only] `mFractalBounding` (`float`, `FastNoiseLite.mFractalBounding`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mFractalType` (`FastNoiseLite.FractalType`, `FastNoiseLite.mFractalType`) — Field of type `FastNoiseLite.FractalType`.
  - [non-public, reflection/Harmony only] `mFrequency` (`float`, `FastNoiseLite.mFrequency`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mGain` (`float`, `FastNoiseLite.mGain`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mLacunarity` (`float`, `FastNoiseLite.mLacunarity`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mNoiseType` (`FastNoiseLite.NoiseType`, `FastNoiseLite.mNoiseType`) — Field of type `FastNoiseLite.NoiseType`.
  - [non-public, reflection/Harmony only] `mOctaves` (`int`, `FastNoiseLite.mOctaves`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `mPingPongStrength` (`float`, `FastNoiseLite.mPingPongStrength`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `mRotationType3D` (`FastNoiseLite.RotationType3D`, `FastNoiseLite.mRotationType3D`) — Field of type `FastNoiseLite.RotationType3D`.
  - [non-public, reflection/Harmony only] `mSeed` (`int`, `FastNoiseLite.mSeed`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `mTransformType3D` (`FastNoiseLite.TransformType3D`, `FastNoiseLite.mTransformType3D`) — Field of type `FastNoiseLite.TransformType3D`.
  - [non-public, reflection/Harmony only] `mWarpTransformType3D` (`FastNoiseLite.TransformType3D`, `FastNoiseLite.mWarpTransformType3D`) — Field of type `FastNoiseLite.TransformType3D`.
  - [non-public, reflection/Harmony only] `mWeightedStrength` (`float`, `FastNoiseLite.mWeightedStrength`) — Field of type `float`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `FastNoiseLite.#cctor()` -> `void` — Returns `void`.
  - [public] `FastNoiseLite.#ctor(int)` -> `void` — Returns `void` (int seed).
  - [non-public, reflection/Harmony only] `FastNoiseLite.CalculateFractalBounding()` -> `void` — Returns `void`.
  - [non-public static, reflection/Harmony only] `FastNoiseLite.CubicLerp(float,float,float,float,float)` -> `float` — Returns `float` (float a, float b, float c, float d, float t).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DoSingleDomainWarp(int,float,float,float,float,float,ref float,ref float,ref float)` -> `void` — Returns `void` (int seed, float amp, float freq, float x, float y, float z, ref float xr, ref float yr, ref float zr).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DoSingleDomainWarp(int,float,float,float,float,ref float,ref float)` -> `void` — Returns `void` (int seed, float amp, float freq, float x, float y, ref float xr, ref float yr).
  - [public] `FastNoiseLite.DomainWarp(ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y).
  - [public] `FastNoiseLite.DomainWarp(ref float,ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y, ref float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DomainWarpFractalIndependent(ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DomainWarpFractalIndependent(ref float,ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y, ref float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DomainWarpFractalProgressive(ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DomainWarpFractalProgressive(ref float,ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y, ref float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DomainWarpSingle(ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.DomainWarpSingle(ref float,ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y, ref float z).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.FastAbs(float)` -> `float` — Returns `float` (float f).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.FastFloor(float)` -> `int` — Returns `int` (float f).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.FastMax(float,float)` -> `float` — Returns `float` (float a, float b).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.FastMin(float,float)` -> `float` — Returns `float` (float a, float b).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.FastRound(float)` -> `int` — Returns `int` (float f).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.FastSqrt(float)` -> `float` — Returns `float` (float f).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenFractalFBm(float,float)` -> `float` — Returns `float` (float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenFractalFBm(float,float,float)` -> `float` — Returns `float` (float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenFractalPingPong(float,float)` -> `float` — Returns `float` (float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenFractalPingPong(float,float,float)` -> `float` — Returns `float` (float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenFractalRidged(float,float)` -> `float` — Returns `float` (float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenFractalRidged(float,float,float)` -> `float` — Returns `float` (float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenNoiseSingle(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.GenNoiseSingle(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [public] `FastNoiseLite.GetNoise(float,float)` -> `float` — Returns `float` (float x, float y).
  - [public] `FastNoiseLite.GetNoise(float,float,float)` -> `float` — Returns `float` (float x, float y, float z).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.GradCoord(int,int,int,float,float)` -> `float` — Returns `float` (int seed, int xPrimed, int yPrimed, float xd, float yd).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.GradCoord(int,int,int,int,float,float,float)` -> `float` — Returns `float` (int seed, int xPrimed, int yPrimed, int zPrimed, float xd, float yd, float zd).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.GradCoordDual(int,int,int,float,float,out float,out float)` -> `void` — Returns `void` (int seed, int xPrimed, int yPrimed, float xd, float yd, out float xo, out float yo).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.GradCoordDual(int,int,int,int,float,float,float,out float,out float,out float)` -> `void` — Returns `void` (int seed, int xPrimed, int yPrimed, int zPrimed, float xd, float yd, float zd, out float xo, out float yo, out float zo).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.GradCoordOut(int,int,int,int,out float,out float,out float)` -> `void` — Returns `void` (int seed, int xPrimed, int yPrimed, int zPrimed, out float xo, out float yo, out float zo).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.GradCoordOut(int,int,int,out float,out float)` -> `void` — Returns `void` (int seed, int xPrimed, int yPrimed, out float xo, out float yo).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.Hash(int,int,int)` -> `int` — Returns `int` (int seed, int xPrimed, int yPrimed).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.Hash(int,int,int,int)` -> `int` — Returns `int` (int seed, int xPrimed, int yPrimed, int zPrimed).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.InterpHermite(float)` -> `float` — Returns `float` (float t).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.InterpQuintic(float)` -> `float` — Returns `float` (float t).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.Lerp(float,float,float)` -> `float` — Returns `float` (float a, float b, float t).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.PingPong(float)` -> `float` — Returns `float` (float t).
  - [public] `FastNoiseLite.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction)` -> `void` — Returns `void` (FastNoiseLite.CellularDistanceFunction cellularDistanceFunction).
  - [public] `FastNoiseLite.SetCellularJitter(float)` -> `void` — Returns `void` (float cellularJitter).
  - [public] `FastNoiseLite.SetCellularReturnType(FastNoiseLite.CellularReturnType)` -> `void` — Returns `void` (FastNoiseLite.CellularReturnType cellularReturnType).
  - [public] `FastNoiseLite.SetDomainWarpAmp(float)` -> `void` — Returns `void` (float domainWarpAmp).
  - [public] `FastNoiseLite.SetDomainWarpType(FastNoiseLite.DomainWarpType)` -> `void` — Returns `void` (FastNoiseLite.DomainWarpType domainWarpType).
  - [public] `FastNoiseLite.SetFractalGain(float)` -> `void` — Returns `void` (float gain).
  - [public] `FastNoiseLite.SetFractalLacunarity(float)` -> `void` — Returns `void` (float lacunarity).
  - [public] `FastNoiseLite.SetFractalOctaves(int)` -> `void` — Returns `void` (int octaves).
  - [public] `FastNoiseLite.SetFractalPingPongStrength(float)` -> `void` — Returns `void` (float pingPongStrength).
  - [public] `FastNoiseLite.SetFractalType(FastNoiseLite.FractalType)` -> `void` — Returns `void` (FastNoiseLite.FractalType fractalType).
  - [public] `FastNoiseLite.SetFractalWeightedStrength(float)` -> `void` — Returns `void` (float weightedStrength).
  - [public] `FastNoiseLite.SetFrequency(float)` -> `void` — Returns `void` (float frequency).
  - [public] `FastNoiseLite.SetNoiseType(FastNoiseLite.NoiseType)` -> `void` — Returns `void` (FastNoiseLite.NoiseType noiseType).
  - [public] `FastNoiseLite.SetRotationType3D(FastNoiseLite.RotationType3D)` -> `void` — Returns `void` (FastNoiseLite.RotationType3D rotationType3D).
  - [public] `FastNoiseLite.SetSeed(int)` -> `void` — Returns `void` (int seed).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleCellular(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleCellular(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleDomainWarpBasicGrid(int,float,float,float,float,float,ref float,ref float,ref float)` -> `void` — Returns `void` (int seed, float warpAmp, float frequency, float x, float y, float z, ref float xr, ref float yr, ref float zr).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleDomainWarpBasicGrid(int,float,float,float,float,ref float,ref float)` -> `void` — Returns `void` (int seed, float warpAmp, float frequency, float x, float y, ref float xr, ref float yr).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleDomainWarpOpenSimplex2Gradient(int,float,float,float,float,float,ref float,ref float,ref float,bool)` -> `void` — Returns `void` (int seed, float warpAmp, float frequency, float x, float y, float z, ref float xr, ref float yr, ref float zr, bool outGradOnly).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleDomainWarpSimplexGradient(int,float,float,float,float,ref float,ref float,bool)` -> `void` — Returns `void` (int seed, float warpAmp, float frequency, float x, float y, ref float xr, ref float yr, bool outGradOnly).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleOpenSimplex2(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleOpenSimplex2S(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleOpenSimplex2S(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SinglePerlin(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SinglePerlin(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleSimplex(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleValue(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleValue(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleValueCubic(int,float,float)` -> `float` — Returns `float` (int seed, float x, float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.SingleValueCubic(int,float,float,float)` -> `float` — Returns `float` (int seed, float x, float y, float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.TransformDomainWarpCoordinate(ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.TransformDomainWarpCoordinate(ref float,ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y, ref float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.TransformNoiseCoordinate(ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y).
  - [non-public, reflection/Harmony only] `FastNoiseLite.TransformNoiseCoordinate(ref float,ref float,ref float)` -> `void` — Returns `void` (ref float x, ref float y, ref float z).
  - [non-public, reflection/Harmony only] `FastNoiseLite.UpdateTransformType3D()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FastNoiseLite.UpdateWarpTransformType3D()` -> `void` — Returns `void`.
  - [non-public static, reflection/Harmony only] `FastNoiseLite.ValCoord(int,int,int)` -> `float` — Returns `float` (int seed, int xPrimed, int yPrimed).
  - [non-public static, reflection/Harmony only] `FastNoiseLite.ValCoord(int,int,int,int)` -> `float` — Returns `float` (int seed, int xPrimed, int yPrimed, int zPrimed).

### `FastNoiseLite+CellularDistanceFunction` (`FastNoiseLite.cs`) [public]
- **Роль:** Enum; fields: 4, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Euclidean` (`FastNoiseLite.CellularDistanceFunction`, `FastNoiseLite+CellularDistanceFunction.Euclidean`) — Field of type `FastNoiseLite.CellularDistanceFunction`.
  - [public static] `EuclideanSq` (`FastNoiseLite.CellularDistanceFunction`, `FastNoiseLite+CellularDistanceFunction.EuclideanSq`) — Field of type `FastNoiseLite.CellularDistanceFunction`.
  - [public static] `Hybrid` (`FastNoiseLite.CellularDistanceFunction`, `FastNoiseLite+CellularDistanceFunction.Hybrid`) — Field of type `FastNoiseLite.CellularDistanceFunction`.
  - [public static] `Manhattan` (`FastNoiseLite.CellularDistanceFunction`, `FastNoiseLite+CellularDistanceFunction.Manhattan`) — Field of type `FastNoiseLite.CellularDistanceFunction`.
- **Harmony-точки:** нет.

### `FastNoiseLite+CellularReturnType` (`FastNoiseLite.cs`) [public]
- **Роль:** Enum; fields: 7, properties: 0, methods: 0.
- **Поля:**
  - [public static] `CellValue` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.CellValue`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [public static] `Distance` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.Distance`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [public static] `Distance2` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.Distance2`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [public static] `Distance2Add` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.Distance2Add`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [public static] `Distance2Div` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.Distance2Div`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [public static] `Distance2Mul` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.Distance2Mul`) — Field of type `FastNoiseLite.CellularReturnType`.
  - [public static] `Distance2Sub` (`FastNoiseLite.CellularReturnType`, `FastNoiseLite+CellularReturnType.Distance2Sub`) — Field of type `FastNoiseLite.CellularReturnType`.
- **Harmony-точки:** нет.

### `FastNoiseLite+DomainWarpType` (`FastNoiseLite.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `BasicGrid` (`FastNoiseLite.DomainWarpType`, `FastNoiseLite+DomainWarpType.BasicGrid`) — Field of type `FastNoiseLite.DomainWarpType`.
  - [public static] `OpenSimplex2` (`FastNoiseLite.DomainWarpType`, `FastNoiseLite+DomainWarpType.OpenSimplex2`) — Field of type `FastNoiseLite.DomainWarpType`.
  - [public static] `OpenSimplex2Reduced` (`FastNoiseLite.DomainWarpType`, `FastNoiseLite+DomainWarpType.OpenSimplex2Reduced`) — Field of type `FastNoiseLite.DomainWarpType`.
- **Harmony-точки:** нет.

### `FastNoiseLite+FractalType` (`FastNoiseLite.cs`) [public]
- **Роль:** Enum; fields: 6, properties: 0, methods: 0.
- **Поля:**
  - [public static] `DomainWarpIndependent` (`FastNoiseLite.FractalType`, `FastNoiseLite+FractalType.DomainWarpIndependent`) — Field of type `FastNoiseLite.FractalType`.
  - [public static] `DomainWarpProgressive` (`FastNoiseLite.FractalType`, `FastNoiseLite+FractalType.DomainWarpProgressive`) — Field of type `FastNoiseLite.FractalType`.
  - [public static] `FBm` (`FastNoiseLite.FractalType`, `FastNoiseLite+FractalType.FBm`) — Field of type `FastNoiseLite.FractalType`.
  - [public static] `None` (`FastNoiseLite.FractalType`, `FastNoiseLite+FractalType.None`) — Field of type `FastNoiseLite.FractalType`.
  - [public static] `PingPong` (`FastNoiseLite.FractalType`, `FastNoiseLite+FractalType.PingPong`) — Field of type `FastNoiseLite.FractalType`.
  - [public static] `Ridged` (`FastNoiseLite.FractalType`, `FastNoiseLite+FractalType.Ridged`) — Field of type `FastNoiseLite.FractalType`.
- **Harmony-точки:** нет.

### `FastNoiseLite+NoiseType` (`FastNoiseLite.cs`) [public]
- **Роль:** Enum; fields: 6, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Cellular` (`FastNoiseLite.NoiseType`, `FastNoiseLite+NoiseType.Cellular`) — Field of type `FastNoiseLite.NoiseType`.
  - [public static] `OpenSimplex2` (`FastNoiseLite.NoiseType`, `FastNoiseLite+NoiseType.OpenSimplex2`) — Field of type `FastNoiseLite.NoiseType`.
  - [public static] `OpenSimplex2S` (`FastNoiseLite.NoiseType`, `FastNoiseLite+NoiseType.OpenSimplex2S`) — Field of type `FastNoiseLite.NoiseType`.
  - [public static] `Perlin` (`FastNoiseLite.NoiseType`, `FastNoiseLite+NoiseType.Perlin`) — Field of type `FastNoiseLite.NoiseType`.
  - [public static] `Value` (`FastNoiseLite.NoiseType`, `FastNoiseLite+NoiseType.Value`) — Field of type `FastNoiseLite.NoiseType`.
  - [public static] `ValueCubic` (`FastNoiseLite.NoiseType`, `FastNoiseLite+NoiseType.ValueCubic`) — Field of type `FastNoiseLite.NoiseType`.
- **Harmony-точки:** нет.

### `FastNoiseLite+RotationType3D` (`FastNoiseLite.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `ImproveXYPlanes` (`FastNoiseLite.RotationType3D`, `FastNoiseLite+RotationType3D.ImproveXYPlanes`) — Field of type `FastNoiseLite.RotationType3D`.
  - [public static] `ImproveXZPlanes` (`FastNoiseLite.RotationType3D`, `FastNoiseLite+RotationType3D.ImproveXZPlanes`) — Field of type `FastNoiseLite.RotationType3D`.
  - [public static] `None` (`FastNoiseLite.RotationType3D`, `FastNoiseLite+RotationType3D.None`) — Field of type `FastNoiseLite.RotationType3D`.
- **Harmony-точки:** нет.

### `FastNoiseLite+TransformType3D` (`FastNoiseLite.cs`) [non-public, reflection/Harmony only]
- **Роль:** Enum; fields: 4, properties: 0, methods: 0.
- **Поля:**
  - [public static] `DefaultOpenSimplex2` (`FastNoiseLite.TransformType3D`, `FastNoiseLite+TransformType3D.DefaultOpenSimplex2`) — Field of type `FastNoiseLite.TransformType3D`.
  - [public static] `ImproveXYPlanes` (`FastNoiseLite.TransformType3D`, `FastNoiseLite+TransformType3D.ImproveXYPlanes`) — Field of type `FastNoiseLite.TransformType3D`.
  - [public static] `ImproveXZPlanes` (`FastNoiseLite.TransformType3D`, `FastNoiseLite+TransformType3D.ImproveXZPlanes`) — Field of type `FastNoiseLite.TransformType3D`.
  - [public static] `None` (`FastNoiseLite.TransformType3D`, `FastNoiseLite+TransformType3D.None`) — Field of type `FastNoiseLite.TransformType3D`.
- **Harmony-точки:** нет.

### `FilledImagePP` (`FilledImagePP.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 3.
- **Поля:**
  - [public] `fillAmount` (`float`, `FilledImagePP.fillAmount`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `img` (`UnityEngine.UI.Image`, `FilledImagePP.img`) — Field of type `Image`.
- **Harmony-точки:**
  - [public] `FilledImagePP.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FilledImagePP.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `FilledImagePP.Update()` -> `void` — Returns `void`.

### `FireInfo` (`FireInfo.cs`) [public]
- **Роль:** Class (: `object`); fields: 9, properties: 0, methods: 1.
- **Поля:**
  - [public] `animalDamage` (`float`, `FireInfo.animalDamage`) — Field of type `float`.
  - [public] `dir` (`Vector2`, `FireInfo.dir`) — Field of type `Vector2`.
  - [public] `doTinnitus` (`bool`, `FireInfo.doTinnitus`) — Field of type `bool`.
  - [public] `forceHead` (`bool`, `FireInfo.forceHead`) — Field of type `bool`.
  - [public] `ignoreBody` (`bool`, `FireInfo.ignoreBody`) — Field of type `bool`.
  - [public] `ignoreTrans` (`Transform`, `FireInfo.ignoreTrans`) — Field of type `Transform`.
  - [public] `playerDamageMultiplier` (`float`, `FireInfo.playerDamageMultiplier`) — Field of type `float`.
  - [public] `pos` (`Vector2`, `FireInfo.pos`) — Field of type `Vector2`.
  - [public] `structureDamage` (`float`, `FireInfo.structureDamage`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `FireInfo.#ctor()` -> `void` — Returns `void`.
