# Part 05 (`core/part-05.md`)

> Справочник подсистемы игры.
>
> **Примечание по доступу:** члены с пометкой `[non-public, reflection/Harmony only]` недоступны для прямых вызовов и `nameof(...)` в C# — используйте строковые имена в `[HarmonyPatch]` или `AccessTools` / рефлексию.

## Содержание

ItemInfo+DecayType • ItemInfo+Use • ItemInfo+UseLimb • ItemLabel • ItemLock • ItemLootPool • JumpPadScript • KeyBinds • KeypadMinigame • LampScript • Language • LanguageSelect • LaserDroneCryoLine • LaserDroneScript • LayerModifier • LeadbushScript • LifepodButton • LifepodController • LifepodPump • LifepodShower • LightItem • Limb • Limb+ProstheticInfo • LiquidAffect • LiquidFiller • LiquidItemInfo • LiquidStack • LiquidTransfer • LiquidType • LiquidType+OnDrink • LiquidType+OnHealthUse • Liquids • Locale • LockpingMinigame • LookTarget • MP3Menu • ManualDefibMinigame • MedStationScript • MenuExperimentBlink • MenuParallax

---

### `ItemInfo+DecayType` (`ItemInfo.cs`) [public]
- **Роль:** Enum; fields: 4, properties: 0, methods: 0.
- **Поля:**
  - [public static] `BatteryDecay` (`ItemInfo.DecayType`, `ItemInfo+DecayType.BatteryDecay`) — Field of type `ItemInfo.DecayType`.
  - [public static] `NoDecayWhenNotWorn` (`ItemInfo.DecayType`, `ItemInfo+DecayType.NoDecayWhenNotWorn`) — Field of type `ItemInfo.DecayType`.
  - [public static] `NoDecayWhenStill` (`ItemInfo.DecayType`, `ItemInfo+DecayType.NoDecayWhenStill`) — Field of type `ItemInfo.DecayType`.
  - [public static] `NoDecayWithoutContainerItem` (`ItemInfo.DecayType`, `ItemInfo+DecayType.NoDecayWithoutContainerItem`) — Field of type `ItemInfo.DecayType`.
- **Harmony-точки:** нет.

### `ItemInfo+Use` (`ItemInfo.cs`) [public]
- **Роль:** Delegate (: `MulticastDelegate`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `ItemInfo+Use.#ctor(object,IntPtr)` -> `void` — Returns `void` (object object, IntPtr method).
  - [public] `ItemInfo+Use.BeginInvoke(Body,Item,AsyncCallback,object)` -> `IAsyncResult` — Returns `IAsyncResult` (Body body, Item item, AsyncCallback callback, object object).
  - [public] `ItemInfo+Use.EndInvoke(IAsyncResult)` -> `void` — Returns `void` (IAsyncResult result).
  - [public] `ItemInfo+Use.Invoke(Body,Item)` -> `void` — Returns `void` (Body body, Item item).
- **Связи:** `Body`, `Item`

### `ItemInfo+UseLimb` (`ItemInfo.cs`) [public]
- **Роль:** Delegate (: `MulticastDelegate`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `ItemInfo+UseLimb.#ctor(object,IntPtr)` -> `void` — Returns `void` (object object, IntPtr method).
  - [public] `ItemInfo+UseLimb.BeginInvoke(Limb,Item,AsyncCallback,object)` -> `IAsyncResult` — Returns `IAsyncResult` (Limb limb, Item item, AsyncCallback callback, object object).
  - [public] `ItemInfo+UseLimb.EndInvoke(IAsyncResult)` -> `void` — Returns `void` (IAsyncResult result).
  - [public] `ItemInfo+UseLimb.Invoke(Limb,Item)` -> `void` — Returns `void` (Limb limb, Item item).
- **Связи:** `Item`, `Limb`

### `ItemLabel` (`ItemLabel.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 6, properties: 0, methods: 3.
- **Поля:**
  - [public] `hovered` (`bool`, `ItemLabel.hovered`) — Field of type `bool`.
  - [public] `icon` (`UnityEngine.UI.Image`, `ItemLabel.icon`) — Field of type `Image`.
  - [public] `image` (`UnityEngine.UI.Image`, `ItemLabel.image`) — Field of type `Image`.
  - [public] `rect` (`RectTransform`, `ItemLabel.rect`) — Field of type `RectTransform`.
  - [public] `refItem` (`Item`, `ItemLabel.refItem`) — Field of type `Item`.
  - [public] `tip` (`UITooltip`, `ItemLabel.tip`) — Field of type `UITooltip`.
- **Harmony-точки:**
  - [public] `ItemLabel.#ctor()` -> `void` — Returns `void`.
  - [public] `ItemLabel.GetRect(Vector2)` -> `Rect` — Returns `Rect` (Vector2 pos).
  - [public] `ItemLabel.SetItem(Item)` -> `void` — Returns `void` (Item item).
- **Связи:** `Item`, `PlayerCamera`, `UITooltip`

### `ItemLock` (`ItemLock.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `pos` (`Vector2`, `ItemLock.pos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `ItemLock.rb`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `rot` (`float`, `ItemLock.rot`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ItemLock.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ItemLock.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ItemLock.Update()` -> `void` — Returns `void`.

### `ItemLootPool` (`ItemLootPool.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 4.
- **Поля:**
  - [public static] `pool` (`Dictionary<string,List<string>>`, `ItemLootPool.pool`) — Field of type `Dictionary<string,List<string>>`.
- **Harmony-точки:**
  - [public] `ItemLootPool.#ctor()` -> `void` — Returns `void`.
  - [public static] `ItemLootPool.AllItemsFromPool(string)` -> `List<ValueTuple<string,ItemInfo>>` — Returns `List<ValueTuple<string,ItemInfo>>` (string category).
  - [public static] `ItemLootPool.InitializePool()` -> `void` — Returns `void`.
  - [public static] `ItemLootPool.RandomFromPool(string)` -> `ValueTuple<string,ItemInfo>` — Returns `ValueTuple<string,ItemInfo>` (string category).
- **Связи:** `Item`, `ItemInfo`, `Utils`

### `JumpPadScript` (`JumpPadScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `child` (`SpriteRenderer`, `JumpPadScript.child`) — Field of type `SpriteRenderer`.
  - [non-public, reflection/Harmony only] `cooldown` (`float`, `JumpPadScript.cooldown`) — Field of type `float`.
  - [public] `disabled` (`bool`, `JumpPadScript.disabled`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `light` (`UnityEngine.Rendering.Universal.Light2D`, `JumpPadScript.light`) — Field of type `Light2D`.
- **Harmony-точки:**
  - [public] `JumpPadScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `JumpPadScript.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `JumpPadScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `JumpPadScript.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `PlayerCamera`, `Shaker`, `Sound`

### `KeyBinds` (`KeyBinds.cs`) [public static]
- **Роль:** Static class (: `object`); fields: 1, properties: 0, methods: 4.
- **Поля:**
  - [non-public static, reflection/Harmony only] `cachedBinds` (`Dictionary<string,KeyCode>`, `KeyBinds.cachedBinds`) — Field of type `Dictionary<string,KeyCode>`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `KeyBinds.#cctor()` -> `void` — Returns `void`.
  - [public static] `KeyBinds.CacheBind(SettingKeybind)` -> `void` — Returns `void` (SettingKeybind keybind).
  - [public static] `KeyBinds.GetBind(string)` -> `KeyCode` — Returns `KeyCode` (string action).
  - [public static] `KeyBinds.GetBindName(string)` -> `string` — Returns `string` (string action).
- **Связи:** `SettingKeybind`

### `KeypadMinigame` (`KeypadMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 7, properties: 0, methods: 11.
- **Поля:**
  - [non-public, reflection/Harmony only] `clearButton` (`GameObject`, `KeypadMinigame.clearButton`) — Field of type `GameObject`.
  - [public] `current` (`string`, `KeypadMinigame.current`) — Field of type `string`.
  - [public] `inputButtons` (`List<GameObject>`, `KeypadMinigame.inputButtons`) — Field of type `List<GameObject>`.
  - [non-public, reflection/Harmony only] `inputText` (`TMPro.TextMeshProUGUI`, `KeypadMinigame.inputText`) — Field of type `TextMeshProUGUI`.
  - [public] `match` (`string`, `KeypadMinigame.match`) — Field of type `string`.
  - [non-public, reflection/Harmony only] `matchText` (`TMPro.TextMeshProUGUI`, `KeypadMinigame.matchText`) — Field of type `TextMeshProUGUI`.
  - [public] `toDestroy` (`BuildingEntity`, `KeypadMinigame.toDestroy`) — Field of type `BuildingEntity`.
- **Harmony-точки:**
  - [public] `KeypadMinigame.#ctor(BuildingEntity,string)` -> `void` — Returns `void` (BuildingEntity build, string code).
  - [public static] `KeypadMinigame.AddDashes(string)` -> `string` — Returns `string` (string input).
  - [public] `KeypadMinigame.CheckCasts(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
  - [public] `KeypadMinigame.CheckForMegalovania()` -> `void` — Returns `void`.
  - [public static] `KeypadMinigame.GenerateCode()` -> `string` — Returns `string`.
  - [public] `KeypadMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `KeypadMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `KeypadMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `KeypadMinigame.PhysicsUpdate(float)` -> `void` — Returns `void` (float deltaTime).
  - [public] `KeypadMinigame.Start()` -> `void` — Returns `void`.
  - [public] `KeypadMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `BuildingEntity`, `ExplosionParams`, `Minigame`, `MinigameBase`, `RangeF`, `Sound`, `WorldGeneration`

### `LampScript` (`LampScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `LampScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LampScript.OnDestroy()` -> `void` — Returns `void`.
  - [public] `LampScript.SetColor(Color)` -> `void` — Returns `void` (Color color).
- **Связи:** `BuildingEntity`, `TraderScript`

### `Language` (`Language.cs`) [public]
- **Роль:** Class (: `object`); fields: 11, properties: 0, methods: 1.
- **Поля:**
  - [public] `buildings` (`Dictionary<string,string>`, `Language.buildings`) — Field of type `Dictionary<string,string>`.
  - [public] `character` (`Dictionary<string,List<string>>[]`, `Language.character`) — Field of type `Dictionary<string,List<string>>[]`.
  - [public] `description` (`string`, `Language.description`) — Field of type `string`.
  - [public] `main` (`Dictionary<string,string>`, `Language.main`) — Field of type `Dictionary<string,string>`.
  - [public] `moodles` (`Dictionary<string,string>`, `Language.moodles`) — Field of type `Dictionary<string,string>`.
  - [public] `name` (`string`, `Language.name`) — Field of type `string`.
  - [public] `notes` (`List<ValueTuple<string,string,string>>[]`, `Language.notes`) — Field of type `List<ValueTuple<string,string,string>>[]`.
  - [public] `other` (`Dictionary<string,string>`, `Language.other`) — Field of type `Dictionary<string,string>`.
  - [public] `pauseQuotes` (`Dictionary<string,List<string>>`, `Language.pauseQuotes`) — Field of type `Dictionary<string,List<string>>`.
  - [public] `pdaNotes` (`List<ValueTuple<string,string>>`, `Language.pdaNotes`) — Field of type `List<ValueTuple<string,string>>`.
  - [public] `version` (`string`, `Language.version`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `Language.#ctor()` -> `void` — Returns `void`.

### `LanguageSelect` (`LanguageSelect.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `LanguageSelect.#ctor()` -> `void` — Returns `void`.
  - [public static] `LanguageSelect.LoadLanguageError()` -> `void` — Returns `void`.
  - [public static] `LanguageSelect.LoadLanguageOutdated()` -> `void` — Returns `void`.
- **Связи:** `Locale`

### `LaserDroneCryoLine` (`LaserDroneCryoLine.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `end` (`Vector2`, `LaserDroneCryoLine.end`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `lifetime` (`float`, `LaserDroneCryoLine.lifetime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `line` (`LineRenderer`, `LaserDroneCryoLine.line`) — Field of type `LineRenderer`.
  - [non-public, reflection/Harmony only] `start` (`Vector2`, `LaserDroneCryoLine.start`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `LaserDroneCryoLine.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneCryoLine.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneCryoLine.Update()` -> `void` — Returns `void`.

### `LaserDroneScript` (`LaserDroneScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 23, properties: 2, methods: 13.
- **Поля:**
  - [public] `armL` (`Transform`, `LaserDroneScript.armL`) — Field of type `Transform`.
  - [public] `armR` (`Transform`, `LaserDroneScript.armR`) — Field of type `Transform`.
  - [public] `barrel` (`Transform`, `LaserDroneScript.barrel`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `LaserDroneScript.bld`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `LaserDroneScript.body`) — Property of type `Body`.
  - [public] `buildHealthNormalized` (`float { get; }`, `LaserDroneScript.buildHealthNormalized`) — Property of type `float`.
  - [non-public, reflection/Harmony only] `fireTime` (`float`, `LaserDroneScript.fireTime`) — Field of type `float`.
  - [public] `head` (`Transform`, `LaserDroneScript.head`) — Field of type `Transform`.
  - [public] `heat` (`float`, `LaserDroneScript.heat`) — Field of type `float`.
  - [public] `hidden` (`bool`, `LaserDroneScript.hidden`) — Field of type `bool`.
  - [public] `jetpacks` (`SpriteRenderer[]`, `LaserDroneScript.jetpacks`) — Field of type `SpriteRenderer[]`.
  - [public] `laser` (`Transform`, `LaserDroneScript.laser`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `laserAngle` (`float`, `LaserDroneScript.laserAngle`) — Field of type `float`.
  - [public] `open` (`bool`, `LaserDroneScript.open`) — Field of type `bool`.
  - [public] `openAmount` (`float`, `LaserDroneScript.openAmount`) — Field of type `float`.
  - [public] `openSprite` (`Sprite`, `LaserDroneScript.openSprite`) — Field of type `Sprite`.
  - [non-public, reflection/Harmony only] `overheat` (`bool`, `LaserDroneScript.overheat`) — Field of type `bool`.
  - [public] `overheatSprite` (`SpriteRenderer`, `LaserDroneScript.overheatSprite`) — Field of type `SpriteRenderer`.
  - [public] `posClosed` (`Vector2[]`, `LaserDroneScript.posClosed`) — Field of type `Vector2[]`.
  - [public] `posOpen` (`Vector2[]`, `LaserDroneScript.posOpen`) — Field of type `Vector2[]`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `LaserDroneScript.rb`) — Field of type `Rigidbody2D`.
  - [public] `render` (`SpriteRenderer`, `LaserDroneScript.render`) — Field of type `SpriteRenderer`.
  - [public] `shootTarget` (`Vector2`, `LaserDroneScript.shootTarget`) — Field of type `Vector2`.
  - [public] `smoke` (`ParticleSystem`, `LaserDroneScript.smoke`) — Field of type `ParticleSystem`.
  - [non-public, reflection/Harmony only] `transformTime` (`float`, `LaserDroneScript.transformTime`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `LaserDroneScript.#ctor()` -> `void` — Returns `void`.
  - [public] `LaserDroneScript.AddHeat(float)` -> `void` — Returns `void` (float amt).
  - [public] `LaserDroneScript.BuildingHit()` -> `void` — Returns `void`.
  - [public] `LaserDroneScript.Close()` -> `void` — Returns `void`.
  - [public] `LaserDroneScript.FireShot()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneScript.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneScript.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `LaserDroneScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public] `LaserDroneScript.Open()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneScript.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LaserDroneScript.get_body()` -> `Body` — Returns `Body`.
  - [public] `LaserDroneScript.get_buildHealthNormalized()` -> `float` — Returns `float`.
- **Связи:** `Body`, `BuildingEntity`, `Limb`, `Locale`, `PlayerCamera`, `Sound`, `Utils`, `WorldGeneration`

### `LayerModifier` (`LayerModifier.cs`) [public]
- **Роль:** Class (: `object`); fields: 4, properties: 0, methods: 4.
- **Поля:**
  - [public] `active` (`bool`, `LayerModifier.active`) — Field of type `bool`.
  - [public static] `availableModifiers` (`LayerModifier[]`, `LayerModifier.availableModifiers`) — Field of type `LayerModifier[]`.
  - [public] `hideOnFirstLayer` (`bool`, `LayerModifier.hideOnFirstLayer`) — Field of type `bool`.
  - [public] `modifierIndex` (`int`, `LayerModifier.modifierIndex`) — Field of type `int`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `LayerModifier.#cctor()` -> `void` — Returns `void`.
  - [public] `LayerModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `LayerModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `LayerModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `BeautifulModifier`, `ColdModifier`, `DryModifier`, `FloodedModifier`, `FoggyModifier`, `FreezingModifier`, `HotModifier`, `InfestedModifier`, `IonizedModifier`, `OxygenatedModifier`

### `LeadbushScript` (`LeadbushScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `LeadbushScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LeadbushScript.OnWillRenderObject()` -> `void` — Returns `void`.

### `LifepodButton` (`LifepodButton.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 2.
- **Поля:**
  - [public] `controller` (`LifepodController`, `LifepodButton.controller`) — Field of type `LifepodController`.
  - [public] `type` (`int`, `LifepodButton.type`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `LifepodButton.#ctor()` -> `void` — Returns `void`.
  - [public] `LifepodButton.OnUse()` -> `void` — Returns `void`.
- **Связи:** `LifepodController`

### `LifepodController` (`LifepodController.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 11, properties: 0, methods: 4.
- **Поля:**
  - [public] `baseColor` (`Color`, `LifepodController.baseColor`) — Field of type `Color`.
  - [public] `coldColor` (`Color`, `LifepodController.coldColor`) — Field of type `Color`.
  - [public] `disinfectSprite` (`SpriteRenderer`, `LifepodController.disinfectSprite`) — Field of type `SpriteRenderer`.
  - [public] `heatButton` (`BuildingEntity`, `LifepodController.heatButton`) — Field of type `BuildingEntity`.
  - [public] `heatSprite` (`SpriteRenderer`, `LifepodController.heatSprite`) — Field of type `SpriteRenderer`.
  - [public] `heatState` (`int`, `LifepodController.heatState`) — Field of type `int`.
  - [public] `heater` (`Heater`, `LifepodController.heater`) — Field of type `Heater`.
  - [public] `hotColor` (`Color`, `LifepodController.hotColor`) — Field of type `Color`.
  - [public] `offColor` (`Color`, `LifepodController.offColor`) — Field of type `Color`.
  - [public] `onColor` (`Color`, `LifepodController.onColor`) — Field of type `Color`.
  - [public] `shower` (`LifepodShower`, `LifepodController.shower`) — Field of type `LifepodShower`.
- **Harmony-точки:**
  - [public] `LifepodController.#ctor()` -> `void` — Returns `void`.
  - [public] `LifepodController.ActivateShower()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LifepodController.Start()` -> `void` — Returns `void`.
  - [public] `LifepodController.ToggleHeatState()` -> `void` — Returns `void`.
- **Связи:** `BuildingEntity`, `Heater`, `LifepodShower`, `Locale`

### `LifepodPump` (`LifepodPump.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 5.
- **Поля:**
  - [public] `pumpMax` (`Vector2Int`, `LifepodPump.pumpMax`) — Field of type `Vector2Int`.
  - [public] `pumpMin` (`Vector2Int`, `LifepodPump.pumpMin`) — Field of type `Vector2Int`.
  - [public] `pumpOut` (`Vector2Int`, `LifepodPump.pumpOut`) — Field of type `Vector2Int`.
- **Harmony-точки:**
  - [public] `LifepodPump.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LifepodPump.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LifepodPump.OnDestroy()` -> `void` — Returns `void`.
  - [public] `LifepodPump.PumpLoop()` -> `IEnumerator` — Returns `IEnumerator`.
  - [non-public, reflection/Harmony only] `LifepodPump.Start()` -> `void` — Returns `void`.
- **Связи:** `WorldGeneration`

### `LifepodShower` (`LifepodShower.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 1, methods: 5.
- **Поля:**
  - [public] `activated` (`bool`, `LifepodShower.activated`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `LifepodShower.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `timeActive` (`float`, `LifepodShower.timeActive`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `LifepodShower.#ctor()` -> `void` — Returns `void`.
  - [public] `LifepodShower.Activate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LifepodShower.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LifepodShower.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LifepodShower.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `Limb`, `PlayerCamera`, `Sound`

### `LightItem` (`LightItem.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 3.
- **Поля:**
  - [public] `inContainer` (`bool`, `LightItem.inContainer`) — Field of type `bool`.
  - [public] `light` (`UnityEngine.Rendering.Universal.Light2D`, `LightItem.light`) — Field of type `Light2D`.
  - [public] `shouldEnable` (`bool`, `LightItem.shouldEnable`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `LightItem.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LightItem.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LightItem.Update()` -> `void` — Returns `void`.

### `Limb` (`Limb.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 55, properties: 7, methods: 34.
- **Поля:**
  - [public] `MuscleHealRate` (`float { get; }`, `Limb.MuscleHealRate`) — Property of type `float`.
  - [public] `SkinHealRate` (`float { get; }`, `Limb.SkinHealRate`) — Property of type `float`.
  - [non-public, reflection/Harmony only] `affect` (`LiquidAffect`, `Limb.affect`) — Field of type `LiquidAffect`.
  - [public] `animLimb` (`Transform`, `Limb.animLimb`) — Field of type `Transform`.
  - [public] `bandageMinigameSpeedMult` (`float`, `Limb.bandageMinigameSpeedMult`) — Field of type `float`.
  - [public] `bandageSlowAmount` (`float`, `Limb.bandageSlowAmount`) — Field of type `float`.
  - [public] `baseMass` (`float`, `Limb.baseMass`) — Field of type `float`.
  - [public] `bleedAmount` (`float`, `Limb.bleedAmount`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `bleedPart` (`ParticleSystem`, `Limb.bleedPart`) — Field of type `ParticleSystem`.
  - [public] `bleedSpeedMult` (`float { get; }`, `Limb.bleedSpeedMult`) — Property of type `float`.
  - [public] `blockedBleeding` (`bool`, `Limb.blockedBleeding`) — Field of type `bool`.
  - [public] `body` (`Body`, `Limb.body`) — Field of type `Body`.
  - [public static] `boneHealSpeed` (`float`, `Limb.boneHealSpeed`) — Field of type `float`.
  - [public] `boneHealTimer` (`float`, `Limb.boneHealTimer`) — Field of type `float`.
  - [public] `bonusRendererToAffect` (`SpriteRenderer`, `Limb.bonusRendererToAffect`) — Field of type `SpriteRenderer`.
  - [public] `bonusRot` (`float`, `Limb.bonusRot`) — Field of type `float`.
  - [public] `broken` (`bool`, `Limb.broken`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `brokenBoneObj` (`GameObject`, `Limb.brokenBoneObj`) — Field of type `GameObject`.
  - [public] `brokenPainMultiplier` (`float`, `Limb.brokenPainMultiplier`) — Field of type `float`.
  - [public] `connectedLimbs` (`Limb[]`, `Limb.connectedLimbs`) — Field of type `Limb[]`.
  - [public] `disinfectionTime` (`float`, `Limb.disinfectionTime`) — Field of type `float`.
  - [public] `dislocated` (`bool`, `Limb.dislocated`) — Field of type `bool`.
  - [public static] `dislocationHealSpeed` (`float`, `Limb.dislocationHealSpeed`) — Field of type `float`.
  - [public] `dislocationTimer` (`float`, `Limb.dislocationTimer`) — Field of type `float`.
  - [public] `dismembered` (`bool`, `Limb.dismembered`) — Field of type `bool`.
  - [public] `distanceToHeart` (`int`, `Limb.distanceToHeart`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `dripEmmis` (`ParticleSystem.EmissionModule`, `Limb.dripEmmis`) — Field of type `ParticleSystem.EmissionModule`.
  - [public] `forceMult` (`float`, `Limb.forceMult`) — Field of type `float`.
  - [public] `fullName` (`string`, `Limb.fullName`) — Field of type `string`.
  - [public] `furBloodAmount` (`float`, `Limb.furBloodAmount`) — Field of type `float`.
  - [public] `generateHeat` (`bool`, `Limb.generateHeat`) — Field of type `bool`.
  - [public] `hasShrapnel` (`bool { get; }`, `Limb.hasShrapnel`) — Property of type `bool`.
  - [public] `horizontalTemporaryScale` (`float`, `Limb.horizontalTemporaryScale`) — Field of type `float`.
  - [public] `infected` (`bool`, `Limb.infected`) — Field of type `bool`.
  - [public] `infectionAmount` (`float`, `Limb.infectionAmount`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `infectionCheckTime` (`float`, `Limb.infectionCheckTime`) — Field of type `float`.
  - [public] `infectionSpeedMult` (`float`, `Limb.infectionSpeedMult`) — Field of type `float`.
  - [public] `injuryHealTime` (`float { get; }`, `Limb.injuryHealTime`) — Property of type `float`.
  - [public] `isAbdomen` (`bool`, `Limb.isAbdomen`) — Field of type `bool`.
  - [public] `isArm` (`bool`, `Limb.isArm`) — Field of type `bool`.
  - [public] `isHead` (`bool`, `Limb.isHead`) — Field of type `bool`.
  - [public] `isLegLimb` (`bool`, `Limb.isLegLimb`) — Field of type `bool`.
  - [public] `isVital` (`bool`, `Limb.isVital`) — Field of type `bool`.
  - [public] `joint` (`HingeJoint2D`, `Limb.joint`) — Field of type `HingeJoint2D`.
  - [non-public, reflection/Harmony only] `mat` (`Material`, `Limb.mat`) — Field of type `Material`.
  - [public static] `muscleDeathThreshold` (`float`, `Limb.muscleDeathThreshold`) — Field of type `float`.
  - [public] `muscleHealth` (`float`, `Limb.muscleHealth`) — Field of type `float`.
  - [public] `pain` (`float`, `Limb.pain`) — Field of type `float`.
  - [public] `prostheticInfo` (`Limb.ProstheticInfo`, `Limb.prostheticInfo`) — Field of type `Limb.ProstheticInfo`.
  - [non-public, reflection/Harmony only] `randDripMult` (`float`, `Limb.randDripMult`) — Field of type `float`.
  - [public] `rb` (`Rigidbody2D`, `Limb.rb`) — Field of type `Rigidbody2D`.
  - [public] `shortName` (`string`, `Limb.shortName`) — Field of type `string`.
  - [public] `shrapnel` (`int`, `Limb.shrapnel`) — Field of type `int`.
  - [public] `skinHealAmount` (`float`, `Limb.skinHealAmount`) — Field of type `float`.
  - [public] `skinHealth` (`float`, `Limb.skinHealth`) — Field of type `float`.
  - [public] `splinted` (`bool`, `Limb.splinted`) — Field of type `bool`.
  - [public] `starvationHealthLossMult` (`float`, `Limb.starvationHealthLossMult`) — Field of type `float`.
  - [public] `strokeAffected` (`bool`, `Limb.strokeAffected`) — Field of type `bool`.
  - [public] `totalBleedAmount` (`float { get; }`, `Limb.totalBleedAmount`) — Property of type `float`.
  - [public] `totalForce` (`float { get; }`, `Limb.totalForce`) — Property of type `float`.
  - [non-public, reflection/Harmony only] `waterBleedPart` (`ParticleSystem`, `Limb.waterBleedPart`) — Field of type `ParticleSystem`.
  - [public] `weightVisualScaleMult` (`float`, `Limb.weightVisualScaleMult`) — Field of type `float`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `Limb.#cctor()` -> `void` — Returns `void`.
  - [public] `Limb.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Limb.ApplyProstheticValues(Limb.ProstheticInfo)` -> `void` — Returns `void` (Limb.ProstheticInfo prosthetic).
  - [public] `Limb.AttachProsthetic(Limb.ProstheticInfo,bool)` -> `void` — Returns `void` (Limb.ProstheticInfo prosthetic, bool isLoad).
  - [non-public, reflection/Harmony only] `Limb.Awake()` -> `void` — Returns `void`.
  - [public] `Limb.BreakBone()` -> `void` — Returns `void`.
  - [public] `Limb.CreateTemporarySprite(Sprite,float,Color?,bool,float,WoundView.LimbCondition)` -> `void` — Returns `void` (Sprite spr, float angle, Color? clr, bool scaleLimb, float time, WoundView.LimbCondition removeCondition).
  - [public] `Limb.DamageWearables(float)` -> `void` — Returns `void` (float conditionLoss).
  - [public] `Limb.Dislocate()` -> `void` — Returns `void`.
  - [public] `Limb.Dismember()` -> `void` — Returns `void`.
  - [public] `Limb.FurBloodUpdate()` -> `void` — Returns `void`.
  - [public] `Limb.GetArmorReduction()` -> `float` — Returns `float`.
  - [public] `Limb.GetBaseColor()` -> `Color` — Returns `Color`.
  - [public] `Limb.GetInfectionSpeed()` -> `float` — Returns `float`.
  - [public] `Limb.GetLimbWearables()` -> `List<Item>` — Returns `List<Item>`.
  - [public] `Limb.Heal()` -> `void` — Returns `void`.
  - [public] `Limb.ImpactDamage(float,Vector2)` -> `void` — Returns `void` (float force, Vector2 dir).
  - [public static] `Limb.InCubic(float)` -> `float` — Returns `float` (float t).
  - [non-public, reflection/Harmony only] `Limb.MakeBoneSprite()` -> `void` — Returns `void`.
  - [public] `Limb.MendBone()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Limb.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D col).
  - [public static] `Limb.OutCubic(float)` -> `float` — Returns `float` (float t).
  - [public] `Limb.Reattach()` -> `void` — Returns `void`.
  - [public] `Limb.SetDisinfect(float)` -> `void` — Returns `void` (float num).
  - [public] `Limb.Start()` -> `void` — Returns `void`.
  - [public] `Limb.UnDislocate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Limb.Update()` -> `void` — Returns `void`.
  - [public] `Limb.get_MuscleHealRate()` -> `float` — Returns `float`.
  - [public] `Limb.get_SkinHealRate()` -> `float` — Returns `float`.
  - [public] `Limb.get_bleedSpeedMult()` -> `float` — Returns `float`.
  - [public] `Limb.get_hasShrapnel()` -> `bool` — Returns `bool`.
  - [public] `Limb.get_injuryHealTime()` -> `float` — Returns `float`.
  - [public] `Limb.get_totalBleedAmount()` -> `float` — Returns `float`.
  - [public] `Limb.get_totalForce()` -> `float` — Returns `float`.
- **Связи:** `Body`, `ConsoleScript`, `Item`, `LiquidAffect`, `Locale`, `PlayerCamera`, `Shaker`, `Sound`, `SteamManager`, `TourniquetScript`

### `Limb+ProstheticInfo` (`Limb.cs`) [public]
- **Роль:** Struct; fields: 10, properties: 0, methods: 0.
- **Поля:**
  - [public] `appearancePath` (`string`, `Limb+ProstheticInfo.appearancePath`) — Field of type `string`.
  - [public] `armorChange` (`float`, `Limb+ProstheticInfo.armorChange`) — Field of type `float`.
  - [public] `b` (`float`, `Limb+ProstheticInfo.b`) — Field of type `float`.
  - [public] `destroyItem` (`string`, `Limb+ProstheticInfo.destroyItem`) — Field of type `string`.
  - [public] `forceChange` (`float`, `Limb+ProstheticInfo.forceChange`) — Field of type `float`.
  - [public] `g` (`float`, `Limb+ProstheticInfo.g`) — Field of type `float`.
  - [public] `hasProsthetic` (`bool`, `Limb+ProstheticInfo.hasProsthetic`) — Field of type `bool`.
  - [public] `itemId` (`string`, `Limb+ProstheticInfo.itemId`) — Field of type `string`.
  - [public] `maxHoles` (`int`, `Limb+ProstheticInfo.maxHoles`) — Field of type `int`.
  - [public] `r` (`float`, `Limb+ProstheticInfo.r`) — Field of type `float`.
- **Harmony-точки:** нет.

### `LiquidAffect` (`LiquidAffect.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 10, properties: 0, methods: 3.
- **Поля:**
  - [non-public static, reflection/Harmony only] `bigSplash` (`AudioClip[]`, `LiquidAffect.bigSplash`) — Field of type `AudioClip[]`.
  - [non-public, reflection/Harmony only] `body` (`Body`, `LiquidAffect.body`) — Field of type `Body`.
  - [non-public, reflection/Harmony only] `item` (`Item`, `LiquidAffect.item`) — Field of type `Item`.
  - [non-public static, reflection/Harmony only] `lastSplash` (`float`, `LiquidAffect.lastSplash`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `LiquidAffect.limb`) — Field of type `Limb`.
  - [non-public static, reflection/Harmony only] `mediumSplash` (`AudioClip[]`, `LiquidAffect.mediumSplash`) — Field of type `AudioClip[]`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `LiquidAffect.rb`) — Field of type `Rigidbody2D`.
  - [non-public static, reflection/Harmony only] `setSplash` (`bool`, `LiquidAffect.setSplash`) — Field of type `bool`.
  - [non-public static, reflection/Harmony only] `smallSplash` (`AudioClip[]`, `LiquidAffect.smallSplash`) — Field of type `AudioClip[]`.
  - [public] `wasWater` (`bool`, `LiquidAffect.wasWater`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `LiquidAffect.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LiquidAffect.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LiquidAffect.Start()` -> `void` — Returns `void`.
- **Связи:** `Body`, `CustomItemBehaviour`, `FluidManager`, `Item`, `Limb`, `Sound`, `Talker`, `Utils`, `WorldGeneration`

### `LiquidFiller` (`LiquidFiller.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 3.
- **Поля:**
  - [public] `liquidId` (`byte`, `LiquidFiller.liquidId`) — Field of type `byte`.
- **Harmony-точки:**
  - [public] `LiquidFiller.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LiquidFiller.OnDrawGizmos()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LiquidFiller.Start()` -> `void` — Returns `void`.
- **Связи:** `FluidManager`, `WorldGeneration`

### `LiquidItemInfo` (`LiquidItemInfo.cs`) [public]
- **Роль:** Class (: `ItemInfo`); fields: 3, properties: 0, methods: 1.
- **Поля:**
  - [public] `autoFill` (`bool`, `LiquidItemInfo.autoFill`) — Field of type `bool`.
  - [public] `capacity` (`float`, `LiquidItemInfo.capacity`) — Field of type `float`.
  - [public] `defaultContents` (`List<LiquidStack>`, `LiquidItemInfo.defaultContents`) — Field of type `List<LiquidStack>`.
- **Harmony-точки:**
  - [public] `LiquidItemInfo.#ctor()` -> `void` — Returns `void`.
- **Связи:** `ItemInfo`, `LiquidStack`

### `LiquidStack` (`LiquidStack.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `amount` (`float`, `LiquidStack.amount`) — Field of type `float`.
  - [public] `liquidId` (`string`, `LiquidStack.liquidId`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `LiquidStack.#ctor(string,float)` -> `void` — Returns `void` (string id, float amount).

### `LiquidTransfer` (`LiquidTransfer.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 8, properties: 0, methods: 6.
- **Поля:**
  - [public] `amount` (`float`, `LiquidTransfer.amount`) — Field of type `float`.
  - [public] `amountBar` (`UnityEngine.UI.Image`, `LiquidTransfer.amountBar`) — Field of type `Image`.
  - [public] `amountText` (`TMPro.TextMeshProUGUI`, `LiquidTransfer.amountText`) — Field of type `TextMeshProUGUI`.
  - [public] `amountTick` (`UnityEngine.UI.Image`, `LiquidTransfer.amountTick`) — Field of type `Image`.
  - [public static] `instance` (`LiquidTransfer`, `LiquidTransfer.instance`) — Field of type `LiquidTransfer`.
  - [public] `ml` (`float`, `LiquidTransfer.ml`) — Field of type `float`.
  - [public] `transferFrom` (`WaterContainerItem`, `LiquidTransfer.transferFrom`) — Field of type `WaterContainerItem`.
  - [public] `transferTo` (`WaterContainerItem`, `LiquidTransfer.transferTo`) — Field of type `WaterContainerItem`.
- **Harmony-точки:**
  - [public] `LiquidTransfer.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LiquidTransfer.Awake()` -> `void` — Returns `void`.
  - [public] `LiquidTransfer.Finish()` -> `void` — Returns `void`.
  - [public static] `LiquidTransfer.NormalToValue(Vector2)` -> `float` — Returns `float` (Vector2 normal).
  - [non-public, reflection/Harmony only] `LiquidTransfer.OnDestroy()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LiquidTransfer.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `KeyBinds`, `PlayerCamera`, `WaterContainerItem`

### `LiquidType` (`LiquidType.cs`) [public]
- **Роль:** Class (: `object`); fields: 10, properties: 0, methods: 2.
- **Поля:**
  - [public] `color` (`Color`, `LiquidType.color`) — Field of type `Color`.
  - [public] `healthUsable` (`bool`, `LiquidType.healthUsable`) — Field of type `bool`.
  - [public] `injectable` (`bool`, `LiquidType.injectable`) — Field of type `bool`.
  - [public] `injectionSickness` (`float`, `LiquidType.injectionSickness`) — Field of type `float`.
  - [public] `localeFromItem` (`bool`, `LiquidType.localeFromItem`) — Field of type `bool`.
  - [public] `localeName` (`string`, `LiquidType.localeName`) — Field of type `string`.
  - [public] `onDrink` (`LiquidType.OnDrink`, `LiquidType.onDrink`) — Field of type `LiquidType.OnDrink`.
  - [public] `onHealthUse` (`LiquidType.OnHealthUse`, `LiquidType.onHealthUse`) — Field of type `LiquidType.OnHealthUse`.
  - [public] `qualities` (`List<CraftingQuality>`, `LiquidType.qualities`) — Field of type `List<CraftingQuality>`.
  - [public] `valuePerLiter` (`float`, `LiquidType.valuePerLiter`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `LiquidType.#ctor()` -> `void` — Returns `void`.
  - [public] `LiquidType.GetScaledQualities(float)` -> `List<CraftingQuality>` — Returns `List<CraftingQuality>` (float ml).
- **Связи:** `CraftingQuality`

### `LiquidType+OnDrink` (`LiquidType.cs`) [public]
- **Роль:** Delegate (: `MulticastDelegate`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `LiquidType+OnDrink.#ctor(object,IntPtr)` -> `void` — Returns `void` (object object, IntPtr method).
  - [public] `LiquidType+OnDrink.BeginInvoke(float,Body,AsyncCallback,object)` -> `IAsyncResult` — Returns `IAsyncResult` (float ml, Body body, AsyncCallback callback, object object).
  - [public] `LiquidType+OnDrink.EndInvoke(IAsyncResult)` -> `void` — Returns `void` (IAsyncResult result).
  - [public] `LiquidType+OnDrink.Invoke(float,Body)` -> `void` — Returns `void` (float ml, Body body).
- **Связи:** `Body`

### `LiquidType+OnHealthUse` (`LiquidType.cs`) [public]
- **Роль:** Delegate (: `MulticastDelegate`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `LiquidType+OnHealthUse.#ctor(object,IntPtr)` -> `void` — Returns `void` (object object, IntPtr method).
  - [public] `LiquidType+OnHealthUse.BeginInvoke(float,Limb,AsyncCallback,object)` -> `IAsyncResult` — Returns `IAsyncResult` (float ml, Limb limb, AsyncCallback callback, object object).
  - [public] `LiquidType+OnHealthUse.EndInvoke(IAsyncResult)` -> `void` — Returns `void` (IAsyncResult result).
  - [public] `LiquidType+OnHealthUse.Invoke(float,Limb)` -> `void` — Returns `void` (float ml, Limb limb).
- **Связи:** `Limb`

### `Liquids` (`Liquids.cs`) [public static]
- **Роль:** Static class (: `object`); fields: 2, properties: 0, methods: 4.
- **Поля:**
  - [public static] `DangerList` (`List<string>`, `Liquids.DangerList`) — Field of type `List<string>`.
  - [public static] `Registry` (`Dictionary<string,LiquidType>`, `Liquids.Registry`) — Field of type `Dictionary<string,LiquidType>`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `Liquids.#cctor()` -> `void` — Returns `void`.
  - [non-public static, reflection/Harmony only] `Liquids.HighGradeStimulantStep(Limb)` -> `void` — Returns `void` (Limb limb).
  - [public static] `Liquids.LiquidExists(string)` -> `bool` — Returns `bool` (string id).
  - [non-public static, reflection/Harmony only] `Liquids.LowGradeStimulantStep(Limb)` -> `void` — Returns `void` (Limb limb).
- **Связи:** `Body`, `CoUtils`, `CraftingQuality`, `Limb`, `LiquidType`, `LiquidType+OnDrink`, `LiquidType+OnHealthUse`, `Vomiter`

### `Locale` (`Locale.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 18.
- **Поля:**
  - [public static] `currentLang` (`Language`, `Locale.currentLang`) — Field of type `Language`.
  - [public static] `currentLangName` (`string`, `Locale.currentLangName`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `Locale.#ctor()` -> `void` — Returns `void`.
  - [public static] `Locale.ChangeLanguage(string)` -> `void` — Returns `void` (string str).
  - [public static] `Locale.GenerateTestLanguageBase()` -> `void` — Returns `void`.
  - [public static] `Locale.GetAllLanguages()` -> `List<MiniLang>` — Returns `List<MiniLang>`.
  - [public static] `Locale.GetBuilding(string)` -> `string` — Returns `string` (string str).
  - [public static] `Locale.GetCharacter(string)` -> `List<string>` — Returns `List<string>` (string str).
  - [public static] `Locale.GetCharacter(string,int)` -> `List<string>` — Returns `List<string>` (string str, int chr).
  - [public static] `Locale.GetCharacter(string,int,int)` -> `string` — Returns `string` (string str, int chr, int index).
  - [public static] `Locale.GetItem(string)` -> `string` — Returns `string` (string str).
  - [public static] `Locale.GetMoodle(string)` -> `string` — Returns `string` (string str).
  - [public static] `Locale.GetNote(int)` -> `ValueTuple<string,string,string>` — Returns `ValueTuple<string,string,string>` (int index).
  - [public static] `Locale.GetOther(string)` -> `string` — Returns `string` (string str).
  - [public static] `Locale.GetPauseQuote(string)` -> `string` — Returns `string` (string type).
  - [public static] `Locale.GetPdaNote()` -> `ValueTuple<string,string>` — Returns `ValueTuple<string,string>`.
  - [public static] `Locale.GetPdaNote(int)` -> `ValueTuple<string,string>` — Returns `ValueTuple<string,string>` (int index).
  - [public static] `Locale.GetString(string,int)` -> `string` — Returns `string` (string str, int type).
  - [public static] `Locale.GetTutorial(string)` -> `string` — Returns `string` (string str).
  - [public static] `Locale.LoadLanguage()` -> `void` — Returns `void`.
- **Связи:** `Language`, `LanguageSelect`, `MiniLang`, `PlayerCamera`, `Utils`

### `LockpingMinigame` (`LockpingMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 11, properties: 2, methods: 12.
- **Поля:**
  - [public] `HandAngle` (`float { get; }`, `LockpingMinigame.HandAngle`) — Property of type `float`.
  - [public] `HandDistance` (`float { get; }`, `LockpingMinigame.HandDistance`) — Property of type `float`.
  - [public] `anglePrecision` (`float`, `LockpingMinigame.anglePrecision`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `breakSound` (`AudioSource`, `LockpingMinigame.breakSound`) — Field of type `AudioSource`.
  - [public] `clickingInside` (`bool`, `LockpingMinigame.clickingInside`) — Field of type `bool`.
  - [public] `correctAngle` (`float`, `LockpingMinigame.correctAngle`) — Field of type `float`.
  - [public] `lastHandPos` (`Vector2`, `LockpingMinigame.lastHandPos`) — Field of type `Vector2`.
  - [public] `lockProgress` (`float`, `LockpingMinigame.lockProgress`) — Field of type `float`.
  - [public] `lockRect` (`RectTransform`, `LockpingMinigame.lockRect`) — Field of type `RectTransform`.
  - [public] `pickLevel` (`int`, `LockpingMinigame.pickLevel`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `pickLoop` (`AudioSource`, `LockpingMinigame.pickLoop`) — Field of type `AudioSource`.
  - [non-public, reflection/Harmony only] `timeWasStuck` (`float`, `LockpingMinigame.timeWasStuck`) — Field of type `float`.
  - [public] `toDestroy` (`BuildingEntity`, `LockpingMinigame.toDestroy`) — Field of type `BuildingEntity`.
- **Harmony-точки:**
  - [public] `LockpingMinigame.#ctor(BuildingEntity,float)` -> `void` — Returns `void` (BuildingEntity build, float anglePrecision).
  - [public] `LockpingMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `LockpingMinigame.HandRotOffset()` -> `float` — Returns `float`.
  - [public] `LockpingMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `LockpingMinigame.MaxTurnProgress()` -> `float` — Returns `float`.
  - [public] `LockpingMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `LockpingMinigame.PhysicsUpdate(float)` -> `void` — Returns `void` (float deltaTime).
  - [public] `LockpingMinigame.Start()` -> `void` — Returns `void`.
  - [public] `LockpingMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
  - [public static] `LockpingMinigame.VectorToAngle(Vector2)` -> `float` — Returns `float` (Vector2 dir).
  - [public] `LockpingMinigame.get_HandAngle()` -> `float` — Returns `float`.
  - [public] `LockpingMinigame.get_HandDistance()` -> `float` — Returns `float`.
- **Связи:** `Body`, `BuildingEntity`, `Item`, `Locale`, `Minigame`, `MinigameBase`, `Sound`

### `LookTarget` (`LookTarget.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 2.
- **Поля:**
  - [public] `distance` (`float`, `LookTarget.distance`) — Field of type `float`.
  - [public] `scaredFace` (`bool`, `LookTarget.scaredFace`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `LookTarget.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `LookTarget.OnWillRenderObject()` -> `void` — Returns `void`.
- **Связи:** `PlayerCamera`

### `MP3Menu` (`MP3Menu.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 7.
- **Поля:**
  - [public static] `clips` (`List<AudioClip>`, `MP3Menu.clips`) — Field of type `List<AudioClip>`.
  - [public] `dropdown` (`TMPro.TMP_Dropdown`, `MP3Menu.dropdown`) — Field of type `TMP_Dropdown`.
  - [public static] `dropdownList` (`List<TMPro.TMP_Dropdown.OptionData>`, `MP3Menu.dropdownList`) — Field of type `List<TMP_Dropdown.OptionData>`.
  - [non-public static, reflection/Harmony only] `loadingMusic` (`bool`, `MP3Menu.loadingMusic`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `MP3Menu.#ctor()` -> `void` — Returns `void`.
  - [public] `MP3Menu.Exit()` -> `void` — Returns `void`.
  - [public] `MP3Menu.GetPostfix(int)` -> `string` — Returns `string` (int index).
  - [non-public, reflection/Harmony only] `MP3Menu.LoadAllMusic(string)` -> `IEnumerator` — Returns `IEnumerator` (string folderPath).
  - [public] `MP3Menu.Play()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `MP3Menu.Start()` -> `void` — Returns `void`.
  - [public] `MP3Menu.UpdateList()` -> `void` — Returns `void`.
- **Связи:** `MusicManager`, `PlayerCamera`

### `ManualDefibMinigame` (`ManualDefibMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 15, properties: 0, methods: 11.
- **Поля:**
  - [non-public, reflection/Harmony only] `battery` (`FilledImagePP`, `ManualDefibMinigame.battery`) — Field of type `FilledImagePP`.
  - [non-public, reflection/Harmony only] `charge` (`RectTransform`, `ManualDefibMinigame.charge`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `charging` (`bool`, `ManualDefibMinigame.charging`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `chargingImage` (`UnityEngine.UI.Image`, `ManualDefibMinigame.chargingImage`) — Field of type `Image`.
  - [non-public, reflection/Harmony only] `currentCharge` (`float`, `ManualDefibMinigame.currentCharge`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `desiredCharge` (`float`, `ManualDefibMinigame.desiredCharge`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `dial` (`RectTransform`, `ManualDefibMinigame.dial`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `ecg` (`ECGVisualizer`, `ManualDefibMinigame.ecg`) — Field of type `ECGVisualizer`.
  - [non-public, reflection/Harmony only] `holdingDial` (`bool`, `ManualDefibMinigame.holdingDial`) — Field of type `bool`.
  - [public] `limb` (`Limb`, `ManualDefibMinigame.limb`) — Field of type `Limb`.
  - [non-public, reflection/Harmony only] `onTorso` (`bool`, `ManualDefibMinigame.onTorso`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `rangeOffset` (`float`, `ManualDefibMinigame.rangeOffset`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `shock` (`RectTransform`, `ManualDefibMinigame.shock`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `shockCount` (`int`, `ManualDefibMinigame.shockCount`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `texts` (`List<TMPro.TextMeshProUGUI>`, `ManualDefibMinigame.texts`) — Field of type `List<TextMeshProUGUI>`.
- **Harmony-точки:**
  - [public] `ManualDefibMinigame.#ctor(Limb)` -> `void` — Returns `void` (Limb limb).
  - [non-public, reflection/Harmony only] `ManualDefibMinigame.AngleToChargeAmount(float)` -> `float` — Returns `float` (float angle).
  - [public] `ManualDefibMinigame.ChanceToWork()` -> `float` — Returns `float`.
  - [non-public, reflection/Harmony only] `ManualDefibMinigame.GetAngleToPoint(Vector2)` -> `float` — Returns `float` (Vector2 point).
  - [public] `ManualDefibMinigame.GetEstimationRange()` -> `float` — Returns `float`.
  - [public] `ManualDefibMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `ManualDefibMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `ManualDefibMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `ManualDefibMinigame.PhysicsUpdate(float)` -> `void` — Returns `void` (float deltaTime).
  - [public] `ManualDefibMinigame.Start()` -> `void` — Returns `void`.
  - [public] `ManualDefibMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `BatteryItem`, `ECGVisualizer`, `FilledImagePP`, `Item`, `Item+DefibInfo`, `Limb`, `Minigame`, `MinigameBase`, `Skills`, `Sound`

### `MedStationScript` (`MedStationScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 4.
- **Поля:**
  - [public] `build` (`BuildingEntity`, `MedStationScript.build`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `didHeal` (`bool`, `MedStationScript.didHeal`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `line` (`LineRenderer`, `MedStationScript.line`) — Field of type `LineRenderer`.
  - [non-public, reflection/Harmony only] `talker` (`Talker`, `MedStationScript.talker`) — Field of type `Talker`.
- **Harmony-точки:**
  - [public] `MedStationScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `MedStationScript.HealBody(Body)` -> `IEnumerator` — Returns `IEnumerator` (Body body).
  - [non-public, reflection/Harmony only] `MedStationScript.OnTriggerEnter2D(Collider2D)` -> `void` — Returns `void` (Collider2D collision).
  - [non-public, reflection/Harmony only] `MedStationScript.Start()` -> `void` — Returns `void`.
- **Связи:** `Body`, `BuildingEntity`, `Sound`, `Talker`

### `MenuExperimentBlink` (`MenuExperimentBlink.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 11, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `blinkTime` (`float`, `MenuExperimentBlink.blinkTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `chr` (`int`, `MenuExperimentBlink.chr`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `image` (`UnityEngine.UI.Image`, `MenuExperimentBlink.image`) — Field of type `Image`.
  - [public] `outline` (`UnityEngine.UI.Image`, `MenuExperimentBlink.outline`) — Field of type `Image`.
  - [public] `outlineSprites` (`Sprite[]`, `MenuExperimentBlink.outlineSprites`) — Field of type `Sprite[]`.
  - [public] `reserveCharSprites` (`Sprite[]`, `MenuExperimentBlink.reserveCharSprites`) — Field of type `Sprite[]`.
  - [public] `shine` (`UnityEngine.UI.Image`, `MenuExperimentBlink.shine`) — Field of type `Image`.
  - [public] `shineSprites` (`Sprite[]`, `MenuExperimentBlink.shineSprites`) — Field of type `Sprite[]`.
  - [public] `sprites` (`Sprite[]`, `MenuExperimentBlink.sprites`) — Field of type `Sprite[]`.
  - [public] `text` (`RectTransform`, `MenuExperimentBlink.text`) — Field of type `RectTransform`.
  - [public] `textOffset` (`Vector2[]`, `MenuExperimentBlink.textOffset`) — Field of type `Vector2[]`.
- **Harmony-точки:**
  - [public] `MenuExperimentBlink.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `MenuExperimentBlink.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `MenuExperimentBlink.Update()` -> `void` — Returns `void`.

### `MenuParallax` (`MenuParallax.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 5.
- **Поля:**
  - [public static] `instance` (`MenuParallax`, `MenuParallax.instance`) — Field of type `MenuParallax`.
  - [public] `mousePrevFirst` (`Vector2`, `MenuParallax.mousePrevFirst`) — Field of type `Vector2`.
  - [public] `mousePrevLast` (`Vector2`, `MenuParallax.mousePrevLast`) — Field of type `Vector2`.
  - [public] `parallax` (`MenuParallax.ParallaxImage`, `MenuParallax.parallax`) — Field of type `MenuParallax.ParallaxImage`.
- **Harmony-точки:**
  - [public] `MenuParallax.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `MenuParallax.Awake()` -> `void` — Returns `void`.
  - [public] `MenuParallax.GetMousePos()` -> `Vector2` — Returns `Vector2`.
  - [non-public, reflection/Harmony only] `MenuParallax.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `MenuParallax.Update()` -> `void` — Returns `void`.
