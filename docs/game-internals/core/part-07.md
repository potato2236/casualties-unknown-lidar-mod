# Part 07 (`core/part-07.md`)

> Справочник подсистемы игры.
>
> **Примечание по доступу:** члены с пометкой `[non-public, reflection/Harmony only]` недоступны для прямых вызовов и `nameof(...)` в C# — используйте строковые имена в `[HarmonyPatch]` или `AccessTools` / рефлексию.

## Содержание

RecipeItem • RecipeItemButton • RecipeResult • Recipes • Recipes+RecipeCategory • Recognition • RichModifier • RunSetting • RunSettingBool • RunSettingDisplay • RunSettingDropdown • RunSettingFloat • RunSettings • RunSettingsPreset • SandboxCourse • SaveInfo • SaveSystem • Saveable • SavedItem • SavedRecipeData • SawbladeScript • ScannerScript • ScarfPhysics • ScrapEaterScript • ScrollableText • ScrollableText+TextCloseType • SeasonalManager • SeasonalManager+SeasonalEventType • SelfHarmMinigame • SelfHarmer • Setting • Setting+SettingCategory • SettingBool • SettingDropdown • SettingFloat • SettingInt • SettingKeybind • SettingSaveData • Settings • SettingsMenu

---

### `RecipeItem` (`RecipeItem.cs`) [public]
- **Роль:** Class (: `object`); fields: 8, properties: 0, methods: 4.
- **Поля:**
  - [public] `destroyItem` (`bool`, `RecipeItem.destroyItem`) — Field of type `bool`.
  - [public] `ignoredId` (`string`, `RecipeItem.ignoredId`) — Field of type `string`.
  - [public] `isLiquid` (`bool`, `RecipeItem.isLiquid`) — Field of type `bool`.
  - [public] `minimumCondition` (`float`, `RecipeItem.minimumCondition`) — Field of type `float`.
  - [public] `noMaxCondition` (`bool`, `RecipeItem.noMaxCondition`) — Field of type `bool`.
  - [public] `quality` (`CraftingQuality`, `RecipeItem.quality`) — Field of type `CraftingQuality`.
  - [public] `specific` (`bool`, `RecipeItem.specific`) — Field of type `bool`.
  - [public] `specificId` (`string`, `RecipeItem.specificId`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `RecipeItem.#ctor(float)` -> `void` — Returns `void` (float minimumCondition).
  - [public] `RecipeItem.DoesUseItemType(Item)` -> `bool` — Returns `bool` (Item item).
  - [public] `RecipeItem.GetMatchingItem(List<Item>,List<Item>)` -> `Item` — Returns `Item` (List<Item> items, List<Item> exclusions).
  - [public] `RecipeItem.UseItem(Item)` -> `void` — Returns `void` (Item item).
- **Связи:** `BatteryItem`, `Body`, `Container`, `CraftingQuality`, `Item`, `LiquidType`, `PlayerCamera`, `WaterContainerItem`

### `RecipeItemButton` (`RecipeItemButton.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 2.
- **Поля:**
  - [public] `item` (`string`, `RecipeItemButton.item`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `RecipeItemButton.#ctor()` -> `void` — Returns `void`.
  - [public] `RecipeItemButton.Clicked()` -> `void` — Returns `void`.

### `RecipeResult` (`RecipeResult.cs`) [public]
- **Роль:** Class (: `object`); fields: 5, properties: 0, methods: 2.
- **Поля:**
  - [public] `amount` (`int`, `RecipeResult.amount`) — Field of type `int`.
  - [public] `dontDrainResultLiquid` (`bool`, `RecipeResult.dontDrainResultLiquid`) — Field of type `bool`.
  - [public] `id` (`string`, `RecipeResult.id`) — Field of type `string`.
  - [public] `isLiquid` (`bool`, `RecipeResult.isLiquid`) — Field of type `bool`.
  - [public] `resultCondition` (`float`, `RecipeResult.resultCondition`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `RecipeResult.#ctor()` -> `void` — Returns `void`.
  - [public] `RecipeResult.SpawnResult(int)` -> `void` — Returns `void` (int recipeInt).
- **Связи:** `BatteryItem`, `Body`, `Container`, `Item`, `PlayerCamera`, `SteamManager`, `Utils`, `WaterContainerItem`

### `Recipes` (`Recipes.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 5.
- **Поля:**
  - [public static] `QualityExamples` (`Dictionary<CraftingQuality,string>`, `Recipes.QualityExamples`) — Field of type `Dictionary<CraftingQuality,string>`.
  - [public static] `recipes` (`List<Recipe>`, `Recipes.recipes`) — Field of type `List<Recipe>`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `Recipes.#cctor()` -> `void` — Returns `void`.
  - [public] `Recipes.#ctor()` -> `void` — Returns `void`.
  - [public static] `Recipes.GetVisibleRecipes(Item)` -> `List<Recipe>` — Returns `List<Recipe>` (Item filterItem).
  - [public static] `Recipes.RandomRecipeIndex()` -> `int` — Returns `int`.
  - [public static] `Recipes.SetUpRecipes()` -> `void` — Returns `void`.
- **Связи:** `CraftingQuality`, `Item`, `Recipe`, `RecipeItem`, `RecipeResult`

### `Recipes+RecipeCategory` (`Recipes.cs`) [public]
- **Роль:** Enum; fields: 5, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Food` (`Recipes.RecipeCategory`, `Recipes+RecipeCategory.Food`) — Field of type `Recipes.RecipeCategory`.
  - [public static] `Materials` (`Recipes.RecipeCategory`, `Recipes+RecipeCategory.Materials`) — Field of type `Recipes.RecipeCategory`.
  - [public static] `Medicine` (`Recipes.RecipeCategory`, `Recipes+RecipeCategory.Medicine`) — Field of type `Recipes.RecipeCategory`.
  - [public static] `Tools` (`Recipes.RecipeCategory`, `Recipes+RecipeCategory.Tools`) — Field of type `Recipes.RecipeCategory`.
  - [public static] `Utilities` (`Recipes.RecipeCategory`, `Recipes+RecipeCategory.Utilities`) — Field of type `Recipes.RecipeCategory`.
- **Harmony-точки:** нет.

### `Recognition` (`Recognition.cs`) [public]
- **Роль:** Class (: `object`); fields: 1, properties: 1, methods: 2.
- **Поля:**
  - [public] `min` (`int`, `Recognition.min`) — Field of type `int`.
  - [public] `recognizable` (`bool { get; }`, `Recognition.recognizable`) — Property of type `bool`.
- **Harmony-точки:**
  - [public] `Recognition.#ctor(int)` -> `void` — Returns `void` (int min).
  - [public] `Recognition.get_recognizable()` -> `bool` — Returns `bool`.
- **Связи:** `PlayerCamera`

### `RichModifier` (`RichModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `RichModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `RichModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `RichModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `RunSetting` (`RunSetting.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `divider` (`string`, `RunSetting.divider`) — Field of type `string`.
  - [public] `name` (`string`, `RunSetting.name`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `RunSetting.#ctor()` -> `void` — Returns `void`.

### `RunSettingBool` (`RunSettingBool.cs`) [public]
- **Роль:** Class (: `RunSetting`); fields: 0, properties: 0, methods: 1.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `RunSettingBool.#ctor(string)` -> `void` — Returns `void` (string name).
- **Связи:** `RunSetting`

### `RunSettingDisplay` (`RunSettingDisplay.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 3, methods: 7.
- **Поля:**
  - [public] `associated` (`RunSetting`, `RunSettingDisplay.associated`) — Field of type `RunSetting`.
  - [non-public, reflection/Harmony only] `didInitialize` (`bool`, `RunSettingDisplay.didInitialize`) — Field of type `bool`.
  - [public] `isBool` (`bool { get; }`, `RunSettingDisplay.isBool`) — Property of type `bool`.
  - [public] `isDropdown` (`bool { get; }`, `RunSettingDisplay.isDropdown`) — Property of type `bool`.
  - [public] `isFloat` (`bool { get; }`, `RunSettingDisplay.isFloat`) — Property of type `bool`.
  - [public] `settingType` (`Type`, `RunSettingDisplay.settingType`) — Field of type `Type`.
- **Harmony-точки:**
  - [public] `RunSettingDisplay.#ctor()` -> `void` — Returns `void`.
  - [public] `RunSettingDisplay.SetAssociated(RunSetting)` -> `void` — Returns `void` (RunSetting ass).
  - [public] `RunSettingDisplay.UpdateSetting(Dictionary<string,object>)` -> `void` — Returns `void` (Dictionary<string,object> settings).
  - [public] `RunSettingDisplay.UpdateSettingDisplay(Dictionary<string,object>)` -> `void` — Returns `void` (Dictionary<string,object> settings).
  - [public] `RunSettingDisplay.get_isBool()` -> `bool` — Returns `bool`.
  - [public] `RunSettingDisplay.get_isDropdown()` -> `bool` — Returns `bool`.
  - [public] `RunSettingDisplay.get_isFloat()` -> `bool` — Returns `bool`.
- **Связи:** `Locale`, `PreRunScript`, `RunSetting`

### `RunSettingDropdown` (`RunSettingDropdown.cs`) [public]
- **Роль:** Class (: `RunSetting`); fields: 1, properties: 0, methods: 1.
- **Поля:**
  - [public] `choices` (`string[]`, `RunSettingDropdown.choices`) — Field of type `string[]`.
- **Harmony-точки:**
  - [public] `RunSettingDropdown.#ctor(string,string[])` -> `void` — Returns `void` (string name, string[] choices).
- **Связи:** `RunSetting`

### `RunSettingFloat` (`RunSettingFloat.cs`) [public]
- **Роль:** Class (: `RunSetting`); fields: 3, properties: 0, methods: 1.
- **Поля:**
  - [public] `limits` (`RangeF`, `RunSettingFloat.limits`) — Field of type `RangeF`.
  - [public] `postfix` (`string`, `RunSettingFloat.postfix`) — Field of type `string`.
  - [public] `wholeNum` (`bool`, `RunSettingFloat.wholeNum`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `RunSettingFloat.#ctor(string)` -> `void` — Returns `void` (string name).
- **Связи:** `RangeF`, `RunSetting`

### `RunSettings` (`RunSettings.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 4.
- **Поля:**
  - [public static] `presets` (`List<RunSettingsPreset>`, `RunSettings.presets`) — Field of type `List<RunSettingsPreset>`.
  - [public static] `settingTypes` (`List<RunSetting>`, `RunSettings.settingTypes`) — Field of type `List<RunSetting>`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `RunSettings.#cctor()` -> `void` — Returns `void`.
  - [public] `RunSettings.#ctor()` -> `void` — Returns `void`.
  - [public static] `RunSettings.GetPreset(string)` -> `RunSettingsPreset` — Returns `RunSettingsPreset` (string presetName).
  - [public static] `RunSettings.GetSetting(string)` -> `RunSetting` — Returns `RunSetting` (string name).
- **Связи:** `RangeF`, `RunSetting`, `RunSettingBool`, `RunSettingDropdown`, `RunSettingFloat`, `RunSettingsPreset`

### `RunSettingsPreset` (`RunSettingsPreset.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `presetName` (`string`, `RunSettingsPreset.presetName`) — Field of type `string`.
  - [public] `presetValues` (`Dictionary<string,object>`, `RunSettingsPreset.presetValues`) — Field of type `Dictionary<string,object>`.
- **Harmony-точки:**
  - [public] `RunSettingsPreset.#ctor()` -> `void` — Returns `void`.

### `SandboxCourse` (`SandboxCourse.cs`) [public]
- **Роль:** Class (: `TutorialCourse`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `SandboxCourse.#ctor()` -> `void` — Returns `void`.
  - [public] `SandboxCourse.LocaleName()` -> `string` — Returns `string`.
  - [public] `SandboxCourse.Sequence()` -> `IEnumerator` — Returns `IEnumerator`.
- **Связи:** `TutorialCourse`

### `SaveInfo` (`SaveInfo.cs`) [public]
- **Роль:** Class (: `object`); fields: 23, properties: 0, methods: 1.
- **Поля:**
  - [public] `biome` (`int`, `SaveInfo.biome`) — Field of type `int`.
  - [public] `body` (`Body`, `SaveInfo.body`) — Field of type `Body`.
  - [public] `bodyComponents` (`Dictionary<Type,Component>`, `SaveInfo.bodyComponents`) — Field of type `Dictionary<Type,Component>`.
  - [public] `cAge` (`int`, `SaveInfo.cAge`) — Field of type `int`.
  - [public] `cHeight` (`int`, `SaveInfo.cHeight`) — Field of type `int`.
  - [public] `cId` (`int`, `SaveInfo.cId`) — Field of type `int`.
  - [public] `cVer` (`int`, `SaveInfo.cVer`) — Field of type `int`.
  - [public] `caloriesConsumed` (`int`, `SaveInfo.caloriesConsumed`) — Field of type `int`.
  - [public] `character` (`int`, `SaveInfo.character`) — Field of type `int`.
  - [public] `cheatedSave` (`bool`, `SaveInfo.cheatedSave`) — Field of type `bool`.
  - [public] `endlessLoops` (`int`, `SaveInfo.endlessLoops`) — Field of type `int`.
  - [public] `isMercRun` (`bool`, `SaveInfo.isMercRun`) — Field of type `bool`.
  - [public] `itemComponents` (`Dictionary<Type,Component>[]`, `SaveInfo.itemComponents`) — Field of type `Dictionary<Type,Component>[]`.
  - [public] `items` (`SavedItem[]`, `SaveInfo.items`) — Field of type `SavedItem[]`.
  - [public] `lastHappiness` (`float[]`, `SaveInfo.lastHappiness`) — Field of type `float[]`.
  - [public] `limbComponents` (`Dictionary<Type,Component>[]`, `SaveInfo.limbComponents`) — Field of type `Dictionary<Type,Component>[]`.
  - [public] `limbs` (`Limb[]`, `SaveInfo.limbs`) — Field of type `Limb[]`.
  - [public] `lootRarity` (`float`, `SaveInfo.lootRarity`) — Field of type `float`.
  - [public] `runSettings` (`List<ValueTuple<string,object>>`, `SaveInfo.runSettings`) — Field of type `List<ValueTuple<string,object>>`.
  - [public] `runTime` (`float`, `SaveInfo.runTime`) — Field of type `float`.
  - [public] `savedRecipeData` (`SavedRecipeData`, `SaveInfo.savedRecipeData`) — Field of type `SavedRecipeData`.
  - [public] `totalTraveled` (`int`, `SaveInfo.totalTraveled`) — Field of type `int`.
  - [public] `trapRarity` (`float`, `SaveInfo.trapRarity`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `SaveInfo.#ctor()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Limb`, `SavedItem`, `SavedRecipeData`

### `SaveSystem` (`SaveSystem.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 1, methods: 10.
- **Поля:**
  - [non-public static, reflection/Harmony only] `body` (`Body { get; }`, `SaveSystem.body`) — Property of type `Body`.
  - [public static] `loadedRun` (`bool`, `SaveSystem.loadedRun`) — Field of type `bool`.
  - [public static] `savedRunTime` (`float`, `SaveSystem.savedRunTime`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `SaveSystem.#ctor()` -> `void` — Returns `void`.
  - [public static] `SaveSystem.DicToTupleList(Dictionary<string,object>)` -> `List<ValueTuple<string,object>>` — Returns `List<ValueTuple<string,object>>` (Dictionary<string,object> dictionary).
  - [public static] `SaveSystem.HasSave()` -> `bool` — Returns `bool`.
  - [public static] `SaveSystem.SaveGame()` -> `void` — Returns `void`.
  - [public static] `SaveSystem.TryLoadGame()` -> `void` — Returns `void`.
  - [public static] `SaveSystem.TupleListToDic(List<ValueTuple<string,string>>)` -> `Dictionary<string,object>` — Returns `Dictionary<string,object>` (List<ValueTuple<string,string>> tupleList).
  - [public static] `SaveSystem.Unzip(byte[])` -> `string` — Returns `string` (byte[] compressed).
  - [public static] `SaveSystem.Zip(string)` -> `byte[]` — Returns `byte[]` (string uncompressed).
  - [non-public static, reflection/Harmony only] `SaveSystem.get_body()` -> `Body` — Returns `Body`.
  - [public static] `SaveSystem.help(string)` -> `bool` — Returns `bool` (string s).
- **Связи:** `Body`, `ConsoleScript`, `Container`, `Item`, `PlayerCamera`, `RunSettings`, `SaveInfo`, `SavedItem`, `SavedRecipeData`, `WoundView`

### `Saveable` (`Saveable.cs`) [public]
- **Роль:** Class (: `Attribute`); fields: 0, properties: 0, methods: 1.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `Saveable.#ctor()` -> `void` — Returns `void`.

### `SavedItem` (`SavedItem.cs`) [public]
- **Роль:** Class (: `object`); fields: 7, properties: 0, methods: 1.
- **Поля:**
  - [public] `condition` (`float`, `SavedItem.condition`) — Field of type `float`.
  - [public] `favourited` (`bool`, `SavedItem.favourited`) — Field of type `bool`.
  - [public] `id` (`string`, `SavedItem.id`) — Field of type `string`.
  - [public] `label` (`string`, `SavedItem.label`) — Field of type `string`.
  - [public] `slot` (`int`, `SavedItem.slot`) — Field of type `int`.
  - [public] `swatch` (`int`, `SavedItem.swatch`) — Field of type `int`.
  - [public] `wearSlot` (`string`, `SavedItem.wearSlot`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `SavedItem.#ctor()` -> `void` — Returns `void`.

### `SavedRecipeData` (`SavedRecipeData.cs`) [public]
- **Роль:** Class (: `object`); fields: 1, properties: 0, methods: 1.
- **Поля:**
  - [public] `saved` (`ValueTuple<bool,int>[]`, `SavedRecipeData.saved`) — Field of type `ValueTuple<bool,int>[]`.
- **Harmony-точки:**
  - [public] `SavedRecipeData.#ctor()` -> `void` — Returns `void`.

### `SawbladeScript` (`SawbladeScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 5.
- **Поля:**
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `SawbladeScript.bld`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `limbCooldown` (`float`, `SawbladeScript.limbCooldown`) — Field of type `float`.
  - [public] `sawBloody` (`Sprite`, `SawbladeScript.sawBloody`) — Field of type `Sprite`.
- **Harmony-точки:**
  - [public] `SawbladeScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SawbladeScript.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `SawbladeScript.OnCollisionStay2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `SawbladeScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SawbladeScript.Start()` -> `void` — Returns `void`.
- **Связи:** `Body`, `BuildingEntity`, `Item`, `Limb`, `Sound`

### `ScannerScript` (`ScannerScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 10, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `cool` (`int`, `ScannerScript.cool`) — Field of type `int`.
  - [public static] `main` (`ScannerScript`, `ScannerScript.main`) — Field of type `ScannerScript`.
  - [public] `pos` (`Vector2`, `ScannerScript.pos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `progress` (`float`, `ScannerScript.progress`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `range` (`float`, `ScannerScript.range`) — Field of type `float`.
  - [public] `scanBack` (`RectTransform`, `ScannerScript.scanBack`) — Field of type `RectTransform`.
  - [public] `scanCenter` (`RectTransform`, `ScannerScript.scanCenter`) — Field of type `RectTransform`.
  - [public] `scanDot` (`GameObject`, `ScannerScript.scanDot`) — Field of type `GameObject`.
  - [public] `scanLine` (`RectTransform`, `ScannerScript.scanLine`) — Field of type `RectTransform`.
  - [non-public, reflection/Harmony only] `timeDone` (`float`, `ScannerScript.timeDone`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ScannerScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScannerScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScannerScript.Update()` -> `void` — Returns `void`.
  - [public static] `ScannerScript.rotate(Vector2,float)` -> `Vector2` — Returns `Vector2` (Vector2 v, float delta).
- **Связи:** `Sound`

### `ScarfPhysics` (`ScarfPhysics.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 12, properties: 0, methods: 4.
- **Поля:**
  - [public] `groundCollide` (`bool`, `ScarfPhysics.groundCollide`) — Field of type `bool`.
  - [public] `maxDistance` (`float`, `ScarfPhysics.maxDistance`) — Field of type `float`.
  - [public] `maxVelocity` (`float`, `ScarfPhysics.maxVelocity`) — Field of type `float`.
  - [public] `pointAmount` (`int`, `ScarfPhysics.pointAmount`) — Field of type `int`.
  - [public] `pointRenderer` (`LineRenderer`, `ScarfPhysics.pointRenderer`) — Field of type `LineRenderer`.
  - [public] `points` (`Vector2[]`, `ScarfPhysics.points`) — Field of type `Vector2[]`.
  - [non-public, reflection/Harmony only] `refSize` (`float`, `ScarfPhysics.refSize`) — Field of type `float`.
  - [public] `speedDamp` (`float`, `ScarfPhysics.speedDamp`) — Field of type `float`.
  - [public] `springStrength` (`float`, `ScarfPhysics.springStrength`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `timestep` (`float`, `ScarfPhysics.timestep`) — Field of type `float`.
  - [public] `updateRate` (`float`, `ScarfPhysics.updateRate`) — Field of type `float`.
  - [public] `velocities` (`Vector2[]`, `ScarfPhysics.velocities`) — Field of type `Vector2[]`.
- **Harmony-точки:**
  - [public] `ScarfPhysics.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScarfPhysics.LateUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScarfPhysics.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScarfPhysics.Update()` -> `void` — Returns `void`.

### `ScrapEaterScript` (`ScrapEaterScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 5.
- **Поля:**
  - [public] `build` (`BuildingEntity`, `ScrapEaterScript.build`) — Field of type `BuildingEntity`.
  - [public] `scrapAmount` (`float`, `ScrapEaterScript.scrapAmount`) — Field of type `float`.
  - [public static] `target` (`float`, `ScrapEaterScript.target`) — Field of type `float`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `ScrapEaterScript.#cctor()` -> `void` — Returns `void`.
  - [public] `ScrapEaterScript.#ctor()` -> `void` — Returns `void`.
  - [public] `ScrapEaterScript.OnUse()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScrapEaterScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScrapEaterScript.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `BuildingEntity`, `Locale`, `PlayerCamera`, `Sound`

### `ScrollableText` (`ScrollableText.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 13, properties: 3, methods: 11.
- **Поля:**
  - [public] `_onLastPanel` (`bool { get; }`, `ScrollableText._onLastPanel`) — Property of type `bool`.
  - [public static] `closeType` (`ScrollableText.TextCloseType`, `ScrollableText.closeType`) — Field of type `ScrollableText.TextCloseType`.
  - [non-public, reflection/Harmony only] `desiredText` (`string`, `ScrollableText.desiredText`) — Field of type `string`.
  - [public] `imgs` (`UnityEngine.UI.Image[]`, `ScrollableText.imgs`) — Field of type `Image[]`.
  - [non-public, reflection/Harmony only] `lastCheckTime` (`float`, `ScrollableText.lastCheckTime`) — Field of type `float`.
  - [public static] `onLastPanel` (`bool { get; }`, `ScrollableText.onLastPanel`) — Property of type `bool`.
  - [non-public, reflection/Harmony only] `posIndex` (`int`, `ScrollableText.posIndex`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `positions` (`List<int>`, `ScrollableText.positions`) — Field of type `List<int>`.
  - [non-public, reflection/Harmony only] `progress` (`int`, `ScrollableText.progress`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `sprites` (`List<Sprite>`, `ScrollableText.sprites`) — Field of type `List<Sprite>`.
  - [non-public, reflection/Harmony only] `src` (`AudioSource`, `ScrollableText.src`) — Field of type `AudioSource`.
  - [public] `startString` (`string`, `ScrollableText.startString`) — Field of type `string`.
  - [public] `text` (`TMPro.TextMeshProUGUI`, `ScrollableText.text`) — Field of type `TextMeshProUGUI`.
  - [public static] `textExists` (`bool { get; }`, `ScrollableText.textExists`) — Property of type `bool`.
  - [non-public static, reflection/Harmony only] `textObj` (`GameObject`, `ScrollableText.textObj`) — Field of type `GameObject`.
  - [non-public, reflection/Harmony only] `toClose` (`bool`, `ScrollableText.toClose`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `ScrollableText.#ctor()` -> `void` — Returns `void`.
  - [public static] `ScrollableText.CreateText(string,bool,List<Sprite>,TMPro.TMP_FontAsset)` -> `void` — Возвращает `void` (string text, bool cover, List<Sprite> spr, TMPro.TMP_FontAsset font).
  - [public static] `ScrollableText.ForceClose()` -> `void` — Returns `void`.
  - [public] `ScrollableText.ScrollDown()` -> `void` — Returns `void`.
  - [public] `ScrollableText.Skip()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScrollableText.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ScrollableText.Update()` -> `void` — Returns `void`.
  - [public] `ScrollableText.UpdateText(string)` -> `void` — Returns `void` (string str).
  - [public] `ScrollableText.get__onLastPanel()` -> `bool` — Returns `bool`.
  - [public static] `ScrollableText.get_onLastPanel()` -> `bool` — Returns `bool`.
  - [public static] `ScrollableText.get_textExists()` -> `bool` — Returns `bool`.
- **Связи:** `GlobalDark`, `KeyBinds`, `Locale`, `PlayerCamera`

### `ScrollableText+TextCloseType` (`ScrollableText.cs`) [public]
- **Роль:** Enum; fields: 2, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Instant` (`ScrollableText.TextCloseType`, `ScrollableText+TextCloseType.Instant`) — Field of type `ScrollableText.TextCloseType`.
  - [public static] `OnFade` (`ScrollableText.TextCloseType`, `ScrollableText+TextCloseType.OnFade`) — Field of type `ScrollableText.TextCloseType`.
- **Harmony-точки:** нет.

### `SeasonalManager` (`SeasonalManager.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `SeasonalManager.#ctor()` -> `void` — Returns `void`.
  - [public static] `SeasonalManager.GetSeasonalEvent()` -> `SeasonalManager.SeasonalEventType` — Returns `SeasonalManager.SeasonalEventType`.

### `SeasonalManager+SeasonalEventType` (`SeasonalManager.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Halloween` (`SeasonalManager.SeasonalEventType`, `SeasonalManager+SeasonalEventType.Halloween`) — Field of type `SeasonalManager.SeasonalEventType`.
  - [public static] `Holidays` (`SeasonalManager.SeasonalEventType`, `SeasonalManager+SeasonalEventType.Holidays`) — Field of type `SeasonalManager.SeasonalEventType`.
  - [public static] `None` (`SeasonalManager.SeasonalEventType`, `SeasonalManager+SeasonalEventType.None`) — Field of type `SeasonalManager.SeasonalEventType`.
- **Harmony-точки:** нет.

### `SelfHarmMinigame` (`SelfHarmMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 9, properties: 0, methods: 10.
- **Поля:**
  - [public] `currentCut` (`UnityEngine.UI.Image`, `SelfHarmMinigame.currentCut`) — Field of type `Image`.
  - [non-public, reflection/Harmony only] `cutTime` (`float`, `SelfHarmMinigame.cutTime`) — Field of type `float`.
  - [public] `cutsDone` (`int`, `SelfHarmMinigame.cutsDone`) — Field of type `int`.
  - [public] `cutsLeft` (`int`, `SelfHarmMinigame.cutsLeft`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `cutting` (`bool`, `SelfHarmMinigame.cutting`) — Field of type `bool`.
  - [public] `eye` (`UnityEngine.UI.Image`, `SelfHarmMinigame.eye`) — Field of type `Image`.
  - [public] `isEye` (`bool`, `SelfHarmMinigame.isEye`) — Field of type `bool`.
  - [public] `pupil` (`Transform`, `SelfHarmMinigame.pupil`) — Field of type `Transform`.
  - [public] `triesLeft` (`int`, `SelfHarmMinigame.triesLeft`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `SelfHarmMinigame.#ctor(int,bool)` -> `void` — Returns `void` (int cuts, bool isEye).
  - [public] `SelfHarmMinigame.CanExit()` -> `bool` — Returns `bool`.
  - [public] `SelfHarmMinigame.EndCut()` -> `void` — Returns `void`.
  - [public] `SelfHarmMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `SelfHarmMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `SelfHarmMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `SelfHarmMinigame.PhysicsUpdate(float)` -> `void` — Returns `void` (float deltaTime).
  - [public] `SelfHarmMinigame.Start()` -> `void` — Returns `void`.
  - [public] `SelfHarmMinigame.StartCut()` -> `void` — Returns `void`.
  - [public] `SelfHarmMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `Minigame`, `MinigameBase`, `PlayerCamera`, `Sound`

### `SelfHarmer` (`SelfHarmer.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 6, properties: 0, methods: 9.
- **Поля:**
  - [public] `blackAmount` (`float`, `SelfHarmer.blackAmount`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `body` (`Body`, `SelfHarmer.body`) — Field of type `Body`.
  - [public] `cooldownTime` (`float`, `SelfHarmer.cooldownTime`) — Field of type `float`.
  - [public] `harming` (`bool`, `SelfHarmer.harming`) — Field of type `bool`.
  - [public] `scarySource` (`AudioSource`, `SelfHarmer.scarySource`) — Field of type `AudioSource`.
  - [public] `timeWasStill` (`float`, `SelfHarmer.timeWasStill`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `SelfHarmer.#ctor()` -> `void` — Returns `void`.
  - [public] `SelfHarmer.AttemptHarm()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SelfHarmer.ClawAnim()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SelfHarmer.GunSuicide(Item)` -> `IEnumerator` — Returns `IEnumerator` (Item item).
  - [non-public, reflection/Harmony only] `SelfHarmer.SelfHarm()` -> `IEnumerator` — Returns `IEnumerator`.
  - [non-public, reflection/Harmony only] `SelfHarmer.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SelfHarmer.Suicide()` -> `IEnumerator` — Returns `IEnumerator`.
  - [non-public, reflection/Harmony only] `SelfHarmer.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SelfHarmer.WaitForMinigame(int,bool)` -> `IEnumerator` — Returns `IEnumerator` (int cuts, bool isEye).
- **Связи:** `Body`, `Item`, `Limb`, `Locale`, `PlayerCamera`, `Sound`, `SteamManager`, `Talker`, `Utils`, `Vomiter`

### `Setting` (`Setting.cs`) [public]
- **Роль:** Class (: `object`); fields: 3, properties: 0, methods: 4.
- **Поля:**
  - [public] `apply` (`Action`, `Setting.apply`) — Field of type `Action`.
  - [public] `category` (`Setting.SettingCategory`, `Setting.category`) — Field of type `Setting.SettingCategory`.
  - [public] `name` (`string`, `Setting.name`) — Field of type `string`.
- **Harmony-точки:**
  - [non-public, reflection/Harmony only] `Setting.#ctor()` -> `void` — Returns `void`.
  - [public] `Setting.Apply()` -> `void` — Returns `void`.
  - [public] `Setting.GetValue()` -> `object` — Returns `object`.
  - [public] `Setting.SetValue(object)` -> `void` — Returns `void` (object val).
- **Связи:** `Command+Action`

### `Setting+SettingCategory` (`Setting.cs`) [public]
- **Роль:** Enum; fields: 5, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Audio` (`Setting.SettingCategory`, `Setting+SettingCategory.Audio`) — Field of type `Setting.SettingCategory`.
  - [public static] `Game` (`Setting.SettingCategory`, `Setting+SettingCategory.Game`) — Field of type `Setting.SettingCategory`.
  - [public static] `Input` (`Setting.SettingCategory`, `Setting+SettingCategory.Input`) — Field of type `Setting.SettingCategory`.
  - [public static] `Language` (`Setting.SettingCategory`, `Setting+SettingCategory.Language`) — Field of type `Setting.SettingCategory`.
  - [public static] `Video` (`Setting.SettingCategory`, `Setting+SettingCategory.Video`) — Field of type `Setting.SettingCategory`.
- **Harmony-точки:** нет.

### `SettingBool` (`SettingBool.cs`) [public]
- **Роль:** Class (: `Setting`); fields: 1, properties: 0, methods: 3.
- **Поля:**
  - [public] `value` (`bool`, `SettingBool.value`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `SettingBool.#ctor()` -> `void` — Returns `void`.
  - [public] `SettingBool.GetValue()` -> `object` — Returns `object`.
  - [public] `SettingBool.SetValue(object)` -> `void` — Returns `void` (object val).
- **Связи:** `Setting`

### `SettingDropdown` (`SettingDropdown.cs`) [public]
- **Роль:** Class (: `Setting`); fields: 2, properties: 0, methods: 3.
- **Поля:**
  - [public] `choices` (`string[]`, `SettingDropdown.choices`) — Field of type `string[]`.
  - [public] `value` (`int`, `SettingDropdown.value`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `SettingDropdown.#ctor()` -> `void` — Returns `void`.
  - [public] `SettingDropdown.GetValue()` -> `object` — Returns `object`.
  - [public] `SettingDropdown.SetValue(object)` -> `void` — Returns `void` (object val).
- **Связи:** `Setting`

### `SettingFloat` (`SettingFloat.cs`) [public]
- **Роль:** Class (: `Setting`); fields: 4, properties: 0, methods: 4.
- **Поля:**
  - [public] `formatValue` (`Func<float,string>`, `SettingFloat.formatValue`) — Field of type `Func<float,string>`.
  - [public] `max` (`float`, `SettingFloat.max`) — Field of type `float`.
  - [public] `min` (`float`, `SettingFloat.min`) — Field of type `float`.
  - [public] `value` (`float`, `SettingFloat.value`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `SettingFloat.#ctor()` -> `void` — Returns `void`.
  - [public] `SettingFloat.GetDisplayString()` -> `string` — Returns `string`.
  - [public] `SettingFloat.GetValue()` -> `object` — Returns `object`.
  - [public] `SettingFloat.SetValue(object)` -> `void` — Returns `void` (object val).
- **Связи:** `Setting`

### `SettingInt` (`SettingInt.cs`) [public]
- **Роль:** Class (: `Setting`); fields: 3, properties: 0, methods: 3.
- **Поля:**
  - [public] `max` (`int`, `SettingInt.max`) — Field of type `int`.
  - [public] `min` (`int`, `SettingInt.min`) — Field of type `int`.
  - [public] `value` (`int`, `SettingInt.value`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `SettingInt.#ctor()` -> `void` — Returns `void`.
  - [public] `SettingInt.GetValue()` -> `object` — Returns `object`.
  - [public] `SettingInt.SetValue(object)` -> `void` — Returns `void` (object val).
- **Связи:** `Setting`

### `SettingKeybind` (`SettingKeybind.cs`) [public]
- **Роль:** Class (: `Setting`); fields: 1, properties: 0, methods: 5.
- **Поля:**
  - [public] `value` (`KeyCode`, `SettingKeybind.value`) — Field of type `KeyCode`.
- **Harmony-точки:**
  - [public] `SettingKeybind.#ctor()` -> `void` — Returns `void`.
  - [public] `SettingKeybind.Apply()` -> `void` — Returns `void`.
  - [public] `SettingKeybind.GetDisplayString()` -> `string` — Returns `string`.
  - [public] `SettingKeybind.GetValue()` -> `object` — Returns `object`.
  - [public] `SettingKeybind.SetValue(object)` -> `void` — Returns `void` (object val).
- **Связи:** `KeyBinds`, `Locale`, `Setting`

### `SettingSaveData` (`SettingSaveData.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 1.
- **Поля:**
  - [public] `name` (`string`, `SettingSaveData.name`) — Field of type `string`.
  - [public] `value` (`object`, `SettingSaveData.value`) — Field of type `object`.
- **Harmony-точки:**
  - [public] `SettingSaveData.#ctor()` -> `void` — Returns `void`.

### `Settings` (`Settings.cs`) [public]
- **Роль:** Class (: `object`); fields: 2, properties: 0, methods: 9.
- **Поля:**
  - [non-public static, reflection/Harmony only] `initialized` (`bool`, `Settings.initialized`) — Field of type `bool`.
  - [public static] `settings` (`List<Setting>`, `Settings.settings`) — Field of type `List<Setting>`.
- **Harmony-точки:**
  - [public] `Settings.#ctor()` -> `void` — Returns `void`.
  - [public static] `Settings.ApplyAll()` -> `void` — Returns `void`.
  - [public static] `Settings.DefaultSettings()` -> `List<Setting>` — Returns `List<Setting>`.
  - [public static] `Settings.EnsureLoaded()` -> `void` — Returns `void`.
  - [public static] `Settings.Get(string)` -> `T` — Returns `T` (string name).
  - [public static] `Settings.GetAllSettings()` -> `List<Setting>` — Returns `List<Setting>`.
  - [non-public static, reflection/Harmony only] `Settings.GetSetting(string)` -> `T` — Returns `T` (string name).
  - [public static] `Settings.LoadSettings()` -> `void` — Returns `void`.
  - [public static] `Settings.SaveSettings()` -> `void` — Returns `void`.
- **Связи:** `Setting`, `SettingBool`, `SettingDropdown`, `SettingFloat`, `SettingInt`, `SettingKeybind`, `SettingSaveData`

### `SettingsMenu` (`SettingsMenu.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 6, properties: 0, methods: 8.
- **Поля:**
  - [public] `buttonClosed` (`Sprite`, `SettingsMenu.buttonClosed`) — Field of type `Sprite`.
  - [public] `buttonOpen` (`Sprite`, `SettingsMenu.buttonOpen`) — Field of type `Sprite`.
  - [public] `buttons` (`List<UnityEngine.UI.Button>`, `SettingsMenu.buttons`) — Field of type `List<Button>`.
  - [public] `content` (`RectTransform`, `SettingsMenu.content`) — Field of type `RectTransform`.
  - [public static] `instance` (`SettingsMenu`, `SettingsMenu.instance`) — Field of type `SettingsMenu`.
  - [non-public, reflection/Harmony only] `spawnedSettings` (`List<GameObject>`, `SettingsMenu.spawnedSettings`) — Field of type `List<GameObject>`.
- **Harmony-точки:**
  - [public] `SettingsMenu.#ctor()` -> `void` — Returns `void`.
  - [public] `SettingsMenu.Close()` -> `void` — Returns `void`.
  - [public static] `SettingsMenu.OpenMenu(Transform)` -> `void` — Returns `void` (Transform parent).
  - [public] `SettingsMenu.ResetToDefault()` -> `void` — Returns `void`.
  - [public] `SettingsMenu.SelectTab(Setting.SettingCategory)` -> `void` — Returns `void` (Setting.SettingCategory category).
  - [public] `SettingsMenu.SelectTab(int)` -> `void` — Returns `void` (int index).
  - [non-public, reflection/Harmony only] `SettingsMenu.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SettingsMenu.WaitForKeyPress(SettingKeybind,TMPro.TextMeshProUGUI)` -> `IEnumerator` — Возвращает `IEnumerator` (SettingKeybind keybind, TMPro.TextMeshProUGUI txt).
- **Связи:** `Locale`, `PlayerCamera`, `Setting`, `SettingFloat`, `SettingKeybind`, `Settings`, `Utils`
