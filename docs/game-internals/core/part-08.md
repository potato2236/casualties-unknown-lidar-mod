# Part 08 (`core/part-08.md`)

> Справочник подсистемы игры.
>
> **Примечание по доступу:** члены с пометкой `[non-public, reflection/Harmony only]` недоступны для прямых вызовов и `nameof(...)` в C# — используйте строковые имена в `[HarmonyPatch]` или `AccessTools` / рефлексию.

## Содержание

Shaker • ShinyModifier • ShrapnelMinigame • ShuttleStartOpen • Skills • SleepingBagUse • SleepingPills • SongList • Sound • SoundCannon • SpiderHandler • SpiderHandlerTBE • SpikeStabberScript • SplintLimb • StableModifier • StalactiteDropper • SteamManager • SterileModifier • SurgicalDeviceBehavior • SurvivorNote • SyringeMinigame • SyringeMinigame+OnSyringeUse • TailScript • Talker • Talker+DelayTalkInfo • TechballScript • TerminalScript • TourniquetScript • TraderItem • TraderScript • TraderScript+TraderItemPreference • TurbulentModifier • TurretScript • TutorialCourse • TutorialCraftButtonBehaviour • TutorialHandler • TutorialHandler+BlockPlaceQuery • UIHoverDescription • UILocalizer • UITooltip

---

### `Shaker` (`Shaker.cs`) [public]
- **Роль:** Class (: `object`); fields: 4, properties: 1, methods: 5.
- **Поля:**
  - [non-public static, reflection/Harmony only] `frame` (`float`, `Shaker.frame`) — Field of type `float`.
  - [public] `multiplier` (`float { get; }`, `Shaker.multiplier`) — Property of type `float`.
  - [public] `pos` (`Vector2`, `Shaker.pos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `timesToUpdate` (`float`, `Shaker.timesToUpdate`) — Field of type `float`.
  - [public] `velocity` (`Vector2`, `Shaker.velocity`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `Shaker.#ctor()` -> `void` — Returns `void`.
  - [public] `Shaker.Shake(float)` -> `void` — Returns `void` (float amount).
  - [public] `Shaker.Update()` -> `void` — Returns `void`.
  - [public] `Shaker.Velocity(Vector2)` -> `void` — Returns `void` (Vector2 vel).
  - [public] `Shaker.get_multiplier()` -> `float` — Returns `float`.

### `ShinyModifier` (`ShinyModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `ShinyModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `ShinyModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `ShinyModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `ShrapnelMinigame` (`ShrapnelMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 6, properties: 0, methods: 7.
- **Поля:**
  - [non-public, reflection/Harmony only] `currentlyHeld` (`RectTransform`, `ShrapnelMinigame.currentlyHeld`) — Field of type `RectTransform`.
  - [public] `hasTweezers` (`bool`, `ShrapnelMinigame.hasTweezers`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `heldOffset` (`Vector2`, `ShrapnelMinigame.heldOffset`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `ShrapnelMinigame.limb`) — Field of type `Limb`.
  - [non-public, reflection/Harmony only] `objects` (`List<RectTransform>`, `ShrapnelMinigame.objects`) — Field of type `List<RectTransform>`.
  - [non-public, reflection/Harmony only] `source` (`AudioSource`, `ShrapnelMinigame.source`) — Field of type `AudioSource`.
- **Harmony-точки:**
  - [public] `ShrapnelMinigame.#ctor(Limb,bool)` -> `void` — Returns `void` (Limb limb, bool tweezers).
  - [public] `ShrapnelMinigame.BreakGrasp()` -> `void` — Returns `void`.
  - [public] `ShrapnelMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `ShrapnelMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `ShrapnelMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `ShrapnelMinigame.Start()` -> `void` — Returns `void`.
  - [public] `ShrapnelMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `Body`, `Limb`, `Minigame`, `MinigameBase`, `Sound`

### `ShuttleStartOpen` (`ShuttleStartOpen.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 6, properties: 0, methods: 4.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `ShuttleStartOpen.activated`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `didTalk` (`bool`, `ShuttleStartOpen.didTalk`) — Field of type `bool`.
  - [public] `doors` (`GameObject[]`, `ShuttleStartOpen.doors`) — Field of type `GameObject[]`.
  - [public] `origY` (`float`, `ShuttleStartOpen.origY`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `playedSound` (`bool`, `ShuttleStartOpen.playedSound`) — Field of type `bool`.
  - [public] `progress` (`float`, `ShuttleStartOpen.progress`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `ShuttleStartOpen.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ShuttleStartOpen.OnTriggerEnter2D(Collider2D)` -> `void` — Returns `void` (Collider2D collision).
  - [non-public, reflection/Harmony only] `ShuttleStartOpen.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `ShuttleStartOpen.Update()` -> `void` — Returns `void`.
- **Связи:** `Locale`, `PlayerCamera`, `Sound`, `Talker`

### `Skills` (`Skills.cs`) [public]
- **Роль:** Class (: `object`); fields: 15, properties: 4, methods: 13.
- **Поля:**
  - [public] `INT` (`int`, `Skills.INT`) — Field of type `int`.
  - [public] `INTFrom10` (`float { get; }`, `Skills.INTFrom10`) — Property of type `float`.
  - [public] `INTGainMult` (`float`, `Skills.INTGainMult`) — Field of type `float`.
  - [public] `RES` (`int`, `Skills.RES`) — Field of type `int`.
  - [public] `RESFrom10` (`float { get; }`, `Skills.RESFrom10`) — Property of type `float`.
  - [public] `RESGainMult` (`float`, `Skills.RESGainMult`) — Field of type `float`.
  - [public] `STR` (`int`, `Skills.STR`) — Field of type `int`.
  - [public] `STRFrom10` (`float { get; }`, `Skills.STRFrom10`) — Property of type `float`.
  - [public] `STRGainMult` (`float`, `Skills.STRGainMult`) — Field of type `float`.
  - [public] `expINT` (`float`, `Skills.expINT`) — Field of type `float`.
  - [public] `expRES` (`float`, `Skills.expRES`) — Field of type `float`.
  - [public] `expSTR` (`float`, `Skills.expSTR`) — Field of type `float`.
  - [public] `maxINT` (`int`, `Skills.maxINT`) — Field of type `int`.
  - [public] `maxRES` (`int`, `Skills.maxRES`) — Field of type `int`.
  - [public] `maxSTR` (`int`, `Skills.maxSTR`) — Field of type `int`.
  - [public] `minINT` (`int`, `Skills.minINT`) — Field of type `int`.
  - [public] `minRES` (`int`, `Skills.minRES`) — Field of type `int`.
  - [public] `minSTR` (`int`, `Skills.minSTR`) — Field of type `int`.
  - [public static] `xpGainMult` (`float { get; }`, `Skills.xpGainMult`) — Property of type `float`.
- **Harmony-точки:**
  - [public] `Skills.#ctor()` -> `void` — Returns `void`.
  - [public] `Skills.AddExp(int,float)` -> `void` — Returns `void` (int stat, float xp).
  - [public static] `Skills.BaseMultipliers(int)` -> `float[]` — Returns `float[]` (int chr).
  - [public static] `Skills.BaseSkills(int)` -> `int[]` — Returns `int[]` (int chr).
  - [public] `Skills.CheckForLevelUp(ref int,float,ref int)` -> `bool` — Returns `bool` (ref int level, float xp, ref int xpToLevel).
  - [public static] `Skills.GetExperienceForLevel(int)` -> `int` — Returns `int` (int targetLevel).
  - [public] `Skills.Setup(int)` -> `void` — Returns `void` (int chr).
  - [public] `Skills.ToNextNormalized(float,float,float)` -> `float` — Returns `float` (float xp, float min, float max).
  - [public] `Skills.UpdateExpBoundaries()` -> `void` — Returns `void`.
  - [public] `Skills.get_INTFrom10()` -> `float` — Returns `float`.
  - [public] `Skills.get_RESFrom10()` -> `float` — Returns `float`.
  - [public] `Skills.get_STRFrom10()` -> `float` — Returns `float`.
  - [public static] `Skills.get_xpGainMult()` -> `float` — Returns `float`.
- **Связи:** `Locale`, `PlayerCamera`, `Sound`, `WorldGeneration`

### `SleepingBagUse` (`SleepingBagUse.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 1, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `SleepingBagUse.body`) — Property of type `Body`.
- **Harmony-точки:**
  - [public] `SleepingBagUse.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SleepingBagUse.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SleepingBagUse.get_body()` -> `Body` — Returns `Body`.
- **Связи:** `Body`, `PlayerCamera`

### `SleepingPills` (`SleepingPills.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 3, properties: 0, methods: 3.
- **Поля:**
  - [public] `amount` (`float`, `SleepingPills.amount`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `body` (`Body`, `SleepingPills.body`) — Field of type `Body`.
  - [non-public, reflection/Harmony only] `wasSleeping` (`bool`, `SleepingPills.wasSleeping`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `SleepingPills.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SleepingPills.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SleepingPills.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`

### `SongList` (`SongList.cs`) [public]
- **Роль:** Class (: `object`); fields: 1, properties: 0, methods: 1.
- **Поля:**
  - [public] `songs` (`AudioClip[]`, `SongList.songs`) — Field of type `AudioClip[]`.
- **Harmony-точки:**
  - [public] `SongList.#ctor()` -> `void` — Returns `void`.

### `Sound` (`Sound.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `Sound.#ctor()` -> `void` — Returns `void`.
  - [public static] `Sound.Play(AudioClip,Vector2,bool,bool,Transform,float,float,bool,bool)` -> `AudioSource` — Returns `AudioSource` (AudioClip clip, Vector2 pos, bool twoDimensional, bool pitchShift, Transform follow, float volume, float pitch, bool noReverb, bool ignoreMixer).
  - [public static] `Sound.Play(string,Vector2,bool,bool,Transform,float,float,bool,bool)` -> `AudioSource` — Returns `AudioSource` (string clip, Vector2 pos, bool twoDimensional, bool pitchShift, Transform follow, float volume, float pitch, bool noReverb, bool ignoreMixer).

### `SoundCannon` (`SoundCannon.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 5, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `chargeTime` (`float`, `SoundCannon.chargeTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `charging` (`bool`, `SoundCannon.charging`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `checkTime` (`float`, `SoundCannon.checkTime`) — Field of type `float`.
  - [public] `maxDistance` (`float`, `SoundCannon.maxDistance`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `spent` (`bool`, `SoundCannon.spent`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `SoundCannon.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SoundCannon.CanSeePos(Vector2)` -> `bool` — Returns `bool` (Vector2 pos).
  - [non-public, reflection/Harmony only] `SoundCannon.Update()` -> `void` — Returns `void`.
- **Связи:** `FluidManager`, `PlayerCamera`, `Shaker`, `Sound`, `Talker`, `WorldGeneration`

### `SpiderHandler` (`SpiderHandler.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 42, properties: 0, methods: 13.
- **Поля:**
  - [public] `aggro` (`float`, `SpiderHandler.aggro`) — Field of type `float`.
  - [public] `attackSounds` (`List<AudioClip>`, `SpiderHandler.attackSounds`) — Field of type `List<AudioClip>`.
  - [public] `biteCoolToSet` (`float`, `SpiderHandler.biteCoolToSet`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `biteCooldown` (`float`, `SpiderHandler.biteCooldown`) — Field of type `float`.
  - [public] `biteMuscleDamage` (`float`, `SpiderHandler.biteMuscleDamage`) — Field of type `float`.
  - [public] `bitePain` (`float`, `SpiderHandler.bitePain`) — Field of type `float`.
  - [public] `biteSkinDamage` (`float`, `SpiderHandler.biteSkinDamage`) — Field of type `float`.
  - [public] `biteSound` (`string`, `SpiderHandler.biteSound`) — Field of type `string`.
  - [non-public, reflection/Harmony only] `bld` (`BuildingEntity`, `SpiderHandler.bld`) — Field of type `BuildingEntity`.
  - [public] `bleedDamage` (`float`, `SpiderHandler.bleedDamage`) — Field of type `float`.
  - [public] `breakBone` (`bool`, `SpiderHandler.breakBone`) — Field of type `bool`.
  - [public] `burrowWallDamage` (`float`, `SpiderHandler.burrowWallDamage`) — Field of type `float`.
  - [public] `burrowWalls` (`bool`, `SpiderHandler.burrowWalls`) — Field of type `bool`.
  - [public] `clawAnim` (`bool`, `SpiderHandler.clawAnim`) — Field of type `bool`.
  - [public] `doDeathExplode` (`bool`, `SpiderHandler.doDeathExplode`) — Field of type `bool`.
  - [public] `doFallDamage` (`bool`, `SpiderHandler.doFallDamage`) — Field of type `bool`.
  - [public] `droneToPlay` (`int`, `SpiderHandler.droneToPlay`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `emmis` (`ParticleSystem.EmissionModule`, `SpiderHandler.emmis`) — Field of type `ParticleSystem.EmissionModule`.
  - [public] `happinessLoss` (`float`, `SpiderHandler.happinessLoss`) — Field of type `float`.
  - [public] `hitConnected` (`bool`, `SpiderHandler.hitConnected`) — Field of type `bool`.
  - [public] `infectionChance` (`float`, `SpiderHandler.infectionChance`) — Field of type `float`.
  - [public] `legSpeed` (`float`, `SpiderHandler.legSpeed`) — Field of type `float`.
  - [public] `legs` (`IKHandle[]`, `SpiderHandler.legs`) — Field of type `IKHandle[]`.
  - [public] `lookForceMult` (`float`, `SpiderHandler.lookForceMult`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `maxHealth` (`float`, `SpiderHandler.maxHealth`) — Field of type `float`.
  - [public] `minVectorDotToBite` (`float`, `SpiderHandler.minVectorDotToBite`) — Field of type `float`.
  - [public] `moveForce` (`float`, `SpiderHandler.moveForce`) — Field of type `float`.
  - [public] `moveRange` (`float`, `SpiderHandler.moveRange`) — Field of type `float`.
  - [public] `moveTime` (`float`, `SpiderHandler.moveTime`) — Field of type `float`.
  - [public] `moveWaitTime` (`RangeF`, `SpiderHandler.moveWaitTime`) — Field of type `RangeF`.
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `SpiderHandler.rb`) — Field of type `Rigidbody2D`.
  - [public] `retreatHealth` (`float`, `SpiderHandler.retreatHealth`) — Field of type `float`.
  - [public] `retreatMoveTime` (`float`, `SpiderHandler.retreatMoveTime`) — Field of type `float`.
  - [public] `seeDistance` (`float`, `SpiderHandler.seeDistance`) — Field of type `float`.
  - [public static] `strengthMult` (`float`, `SpiderHandler.strengthMult`) — Field of type `float`.
  - [public] `stunMult` (`float`, `SpiderHandler.stunMult`) — Field of type `float`.
  - [public] `stunTime` (`float`, `SpiderHandler.stunTime`) — Field of type `float`.
  - [public] `target` (`Vector2`, `SpiderHandler.target`) — Field of type `Vector2`.
  - [public] `targets` (`Vector2[]`, `SpiderHandler.targets`) — Field of type `Vector2[]`.
  - [non-public, reflection/Harmony only] `threatWorkaround` (`bool`, `SpiderHandler.threatWorkaround`) — Field of type `bool`.
  - [public] `timeOffset` (`float`, `SpiderHandler.timeOffset`) — Field of type `float`.
  - [public] `venomAmount` (`float`, `SpiderHandler.venomAmount`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `SpiderHandler.#ctor()` -> `void` — Returns `void`.
  - [public] `SpiderHandler.AnimalDeath()` -> `void` — Returns `void`.
  - [public] `SpiderHandler.AnimalHit(float)` -> `void` — Returns `void` (float damage).
  - [public] `SpiderHandler.CheckForBlockDamage(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [public] `SpiderHandler.CheckForLimbDamage(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [public] `SpiderHandler.DamageLimb(Limb)` -> `void` — Returns `void` (Limb limb).
  - [non-public, reflection/Harmony only] `SpiderHandler.FixedUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SpiderHandler.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `SpiderHandler.OnCollisionStay2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [non-public, reflection/Harmony only] `SpiderHandler.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public] `SpiderHandler.PlayThreatMusic()` -> `void` — Returns `void`.
  - [public] `SpiderHandler.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SpiderHandler.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `BuildingEntity`, `FluidManager`, `IKHandle`, `Item`, `Limb`, `Locale`, `PlayerCamera`, `RangeF`, `Skills`

### `SpiderHandlerTBE` (`SpiderHandlerTBE.cs`) [public]
- **Роль:** Class (: `SpiderHandler`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `SpiderHandlerTBE.#ctor()` -> `void` — Returns `void`.
  - [public] `SpiderHandlerTBE.DamageLimb(Limb)` -> `void` — Returns `void` (Limb limb).
- **Связи:** `Body`, `Limb`, `PlayerCamera`, `SpiderHandler`, `WorldGeneration`

### `SpikeStabberScript` (`SpikeStabberScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 9, properties: 0, methods: 6.
- **Поля:**
  - [non-public, reflection/Harmony only] `activated` (`bool`, `SpikeStabberScript.activated`) — Field of type `bool`.
  - [public] `behaviour` (`int`, `SpikeStabberScript.behaviour`) — Field of type `int`.
  - [public] `bonusLight` (`UnityEngine.Rendering.Universal.Light2D`, `SpikeStabberScript.bonusLight`) — Field of type `Light2D`.
  - [public] `damageMult` (`float`, `SpikeStabberScript.damageMult`) — Field of type `float`.
  - [public] `hitSpikeSprite` (`Sprite`, `SpikeStabberScript.hitSpikeSprite`) — Field of type `Sprite`.
  - [non-public, reflection/Harmony only] `light` (`UnityEngine.Rendering.Universal.Light2D`, `SpikeStabberScript.light`) — Field of type `Light2D`.
  - [non-public, reflection/Harmony only] `randOffset` (`float`, `SpikeStabberScript.randOffset`) — Field of type `float`.
  - [public] `sound` (`string`, `SpikeStabberScript.sound`) — Field of type `string`.
  - [public] `spikeRenderer` (`SpriteRenderer`, `SpikeStabberScript.spikeRenderer`) — Field of type `SpriteRenderer`.
- **Harmony-точки:**
  - [public] `SpikeStabberScript.#ctor()` -> `void` — Returns `void`.
  - [public] `SpikeStabberScript.CheckStab()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SpikeStabberScript.OnTriggerEnter2D(Collider2D)` -> `void` — Returns `void` (Collider2D collision).
  - [non-public, reflection/Harmony only] `SpikeStabberScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public] `SpikeStabberScript.Stab()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SpikeStabberScript.Start()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Item`, `Limb`, `Locale`, `PlayerCamera`, `Shaker`, `Sound`

### `SplintLimb` (`SplintLimb.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 5.
- **Поля:**
  - [public] `condition` (`float`, `SplintLimb.condition`) — Field of type `float`.
  - [public] `conditionLossMinute` (`float`, `SplintLimb.conditionLossMinute`) — Field of type `float`.
  - [public] `item` (`string`, `SplintLimb.item`) — Field of type `string`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `SplintLimb.limb`) — Field of type `Limb`.
- **Harmony-точки:**
  - [public] `SplintLimb.#ctor()` -> `void` — Returns `void`.
  - [public] `SplintLimb.OnDismember()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SplintLimb.Start()` -> `void` — Returns `void`.
  - [public] `SplintLimb.TakeOff()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SplintLimb.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Limb`, `WoundView`, `WoundView+LimbCondition`

### `StableModifier` (`StableModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `StableModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `StableModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `StableModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `StalactiteDropper` (`StalactiteDropper.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 7, properties: 0, methods: 6.
- **Поля:**
  - [public] `behaviour` (`int`, `StalactiteDropper.behaviour`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `StalactiteDropper.build`) — Field of type `BuildingEntity`.
  - [non-public, reflection/Harmony only] `countTime` (`float`, `StalactiteDropper.countTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `counting` (`bool`, `StalactiteDropper.counting`) — Field of type `bool`.
  - [public] `dropMass` (`float`, `StalactiteDropper.dropMass`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `dropped` (`bool`, `StalactiteDropper.dropped`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `lastVel` (`float`, `StalactiteDropper.lastVel`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `StalactiteDropper.#ctor()` -> `void` — Returns `void`.
  - [public] `StalactiteDropper.CheckSeating()` -> `void` — Returns `void`.
  - [public] `StalactiteDropper.Drop()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `StalactiteDropper.OnCollisionEnter2D(Collision2D)` -> `void` — Returns `void` (Collision2D collision).
  - [public] `StalactiteDropper.OnWillRenderObject()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `StalactiteDropper.Start()` -> `void` — Returns `void`.
- **Связи:** `BuildingEntity`, `Locale`, `Sound`, `WorldGeneration`

### `SteamManager` (`SteamManager.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 8.
- **Поля:**
  - [public static] `disableAchievements` (`bool`, `SteamManager.disableAchievements`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `initialized` (`bool`, `SteamManager.initialized`) — Field of type `bool`.
  - [public static] `instance` (`SteamManager`, `SteamManager.instance`) — Field of type `SteamManager`.
  - [non-public, reflection/Harmony only] `unlockedAchievements` (`HashSet<string>`, `SteamManager.unlockedAchievements`) — Field of type `HashSet<string>`.
- **Harmony-точки:**
  - [public] `SteamManager.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SteamManager.Awake()` -> `void` — Returns `void`.
  - [public static] `SteamManager.CheckInstance()` -> `void` — Returns `void`.
  - [public] `SteamManager.HasAchievement(string)` -> `bool` — Returns `bool` (string name).
  - [non-public, reflection/Harmony only] `SteamManager.OnDestroy()` -> `void` — Returns `void`.
  - [public static] `SteamManager.TryUnlockAchievement(string,bool)` -> `void` — Returns `void` (string type, bool force).
  - [non-public, reflection/Harmony only] `SteamManager.UnlockAchievement(string)` -> `void` — Returns `void` (string type).
  - [non-public, reflection/Harmony only] `SteamManager.Update()` -> `void` — Returns `void`.

### `SterileModifier` (`SterileModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `SterileModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `SterileModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `SterileModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `PlayerCamera`, `WorldGeneration`

### `SurgicalDeviceBehavior` (`SurgicalDeviceBehavior.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `SurgicalDeviceBehavior.#ctor()` -> `void` — Returns `void`.
  - [public] `SurgicalDeviceBehavior.OnUse()` -> `void` — Returns `void`.
- **Связи:** `CargoMinigame`, `EndLabScript`, `MinigameBase`, `PlayerCamera`

### `SurvivorNote` (`SurvivorNote.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 4, properties: 0, methods: 5.
- **Поля:**
  - [non-public, reflection/Harmony only] `fontAsset` (`TMPro.TMP_FontAsset`, `SurvivorNote.fontAsset`) — Field of type `TMP_FontAsset`.
  - [public] `fonts` (`TMPro.TMP_FontAsset[]`, `SurvivorNote.fonts`) — Field of type `TMP_FontAsset[]`.
  - [non-public, reflection/Harmony only] `loreSprite` (`Sprite`, `SurvivorNote.loreSprite`) — Field of type `Sprite`.
  - [non-public, reflection/Harmony only] `loreString` (`string`, `SurvivorNote.loreString`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `SurvivorNote.#ctor()` -> `void` — Returns `void`.
  - [public static] `SurvivorNote.ChangeTimeScaleWhenFinishedReading(string)` -> `IEnumerator` — Returns `IEnumerator` (string alertwhenend).
  - [public] `SurvivorNote.Clicked()` -> `void` — Returns `void`.
  - [public] `SurvivorNote.OnUse()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `SurvivorNote.Start()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Locale`, `PlayerCamera`, `ScrollableText`

### `SyringeMinigame` (`SyringeMinigame.cs`) [public]
- **Роль:** Class (: `Minigame`); fields: 12, properties: 0, methods: 7.
- **Поля:**
  - [public] `OnUse` (`SyringeMinigame.OnSyringeUse`, `SyringeMinigame.OnUse`) — Field of type `SyringeMinigame.OnSyringeUse`.
  - [non-public, reflection/Harmony only] `clr` (`Color`, `SyringeMinigame.clr`) — Field of type `Color`.
  - [non-public, reflection/Harmony only] `holdingSyringe` (`bool`, `SyringeMinigame.holdingSyringe`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `injectSource` (`AudioSource`, `SyringeMinigame.injectSource`) — Field of type `AudioSource`.
  - [non-public, reflection/Harmony only] `lastXPos` (`float`, `SyringeMinigame.lastXPos`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `SyringeMinigame.limb`) — Field of type `Limb`.
  - [public] `syringe` (`RectTransform`, `SyringeMinigame.syringe`) — Field of type `RectTransform`.
  - [public] `syringeFill` (`UnityEngine.UI.Image`, `SyringeMinigame.syringeFill`) — Field of type `Image`.
  - [non-public, reflection/Harmony only] `syringeHoldOffset` (`Vector2`, `SyringeMinigame.syringeHoldOffset`) — Field of type `Vector2`.
  - [public static] `syringeInjectEndHeight` (`float`, `SyringeMinigame.syringeInjectEndHeight`) — Field of type `float`.
  - [public static] `syringeInjectStartHeight` (`float`, `SyringeMinigame.syringeInjectStartHeight`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `wasInjectingBefore` (`bool`, `SyringeMinigame.wasInjectingBefore`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `SyringeMinigame.#ctor(SyringeMinigame.OnSyringeUse,Limb,Color?)` -> `void` — Returns `void` (SyringeMinigame.OnSyringeUse onUse, Limb limb, Color? color).
  - [public] `SyringeMinigame.GuideLocaleString()` -> `string` — Returns `string`.
  - [public] `SyringeMinigame.HandRotOffset()` -> `float` — Returns `float`.
  - [public] `SyringeMinigame.HandType()` -> `Minigame.HandSpriteType` — Returns `Minigame.HandSpriteType`.
  - [public] `SyringeMinigame.NeedsItem()` -> `bool` — Returns `bool`.
  - [public] `SyringeMinigame.Start()` -> `void` — Returns `void`.
  - [public] `SyringeMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` -> `void` — Возвращает `void` (List<UnityEngine.EventSystems.RaycastResult> uiCasts).
- **Связи:** `Body`, `Limb`, `Minigame`, `MinigameBase`, `Sound`, `SyringeMinigame+OnSyringeUse`, `WoundView`

### `SyringeMinigame+OnSyringeUse` (`SyringeMinigame.cs`) [public]
- **Роль:** Delegate (: `MulticastDelegate`); fields: 0, properties: 0, methods: 4.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `SyringeMinigame+OnSyringeUse.#ctor(object,IntPtr)` -> `void` — Returns `void` (object object, IntPtr method).
  - [public] `SyringeMinigame+OnSyringeUse.BeginInvoke(float,AsyncCallback,object)` -> `IAsyncResult` — Returns `IAsyncResult` (float speedMult, AsyncCallback callback, object object).
  - [public] `SyringeMinigame+OnSyringeUse.EndInvoke(IAsyncResult)` -> `void` — Returns `void` (IAsyncResult result).
  - [public] `SyringeMinigame+OnSyringeUse.Invoke(float)` -> `void` — Returns `void` (float speedMult).

### `TailScript` (`TailScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `body` (`Body`, `TailScript.body`) — Field of type `Body`.
  - [non-public, reflection/Harmony only] `lastPos` (`Vector2`, `TailScript.lastPos`) — Field of type `Vector2`.
- **Harmony-точки:**
  - [public] `TailScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TailScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TailScript.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`

### `Talker` (`Talker.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 16, properties: 3, methods: 25.
- **Поля:**
  - [public] `body` (`Body`, `Talker.body`) — Field of type `Body`.
  - [public] `brainDamaged` (`bool { get; }`, `Talker.brainDamaged`) — Property of type `bool`.
  - [public] `clampedUnscaledDeltaTime` (`float { get; }`, `Talker.clampedUnscaledDeltaTime`) — Property of type `float`.
  - [non-public, reflection/Harmony only] `currentString` (`string`, `Talker.currentString`) — Field of type `string`.
  - [public static] `fullMouthChars` (`char[]`, `Talker.fullMouthChars`) — Field of type `char[]`.
  - [public] `impairedSpeech` (`bool { get; }`, `Talker.impairedSpeech`) — Property of type `bool`.
  - [public] `isSoundGlobal` (`bool`, `Talker.isSoundGlobal`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `lastLineType` (`string`, `Talker.lastLineType`) — Field of type `string`.
  - [public] `lastStringProgress` (`int`, `Talker.lastStringProgress`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `newTalkTime` (`float`, `Talker.newTalkTime`) — Field of type `float`.
  - [public] `talkSoundCustom` (`AudioClip`, `Talker.talkSoundCustom`) — Field of type `AudioClip`.
  - [public] `talkTimeMult` (`float`, `Talker.talkTimeMult`) — Field of type `float`.
  - [public] `text` (`TMPro.TextMeshPro`, `Talker.text`) — Field of type `TextMeshPro`.
  - [public] `textPrefab` (`GameObject`, `Talker.textPrefab`) — Field of type `GameObject`.
  - [non-public, reflection/Harmony only] `timeSinceTalked` (`float`, `Talker.timeSinceTalked`) — Field of type `float`.
  - [public] `trader` (`TraderScript`, `Talker.trader`) — Field of type `TraderScript`.
  - [public static] `underwaterChars` (`char[]`, `Talker.underwaterChars`) — Field of type `char[]`.
  - [public static] `updatedChars` (`bool`, `Talker.updatedChars`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `wasConscious` (`bool`, `Talker.wasConscious`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `Talker.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Talker.DoTalkDelayed(Talker.DelayTalkInfo)` -> `IEnumerator` — Returns `IEnumerator` (Talker.DelayTalkInfo info).
  - [public] `Talker.EatBad()` -> `void` — Returns `void`.
  - [public] `Talker.EatGood()` -> `void` — Returns `void`.
  - [public] `Talker.EatMediocre()` -> `void` — Returns `void`.
  - [public] `Talker.FinishedTalking()` -> `bool` — Returns `bool`.
  - [non-public, reflection/Harmony only] `Talker.LateUpdate()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Talker.OnDestroy()` -> `void` — Returns `void`.
  - [public] `Talker.PromptTalk()` -> `void` — Returns `void`.
  - [public] `Talker.PromptTraderResponse(string)` -> `void` — Returns `void` (string textType).
  - [public] `Talker.RefuseEat()` -> `void` — Returns `void`.
  - [public] `Talker.SayWakeUp()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `Talker.Skip()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Talker.Start()` -> `void` — Returns `void`.
  - [public] `Talker.Talk(List<string>,Limb,bool,bool)` -> `void` — Returns `void` (List<string> lines, Limb limb, bool force, bool resetTalkTimer).
  - [public] `Talker.Talk(string,Limb,bool,bool)` -> `void` — Returns `void` (string text, Limb limb, bool force, bool resetTalkTimer).
  - [public] `Talker.TalkDelayed(float,List<string>,Limb,bool,bool,int)` -> `void` — Returns `void` (float delay, List<string> lines, Limb limb, bool force, bool resetTalkTimer, int layerRestrict).
  - [public] `Talker.TalkDelayed(float,string,Limb,bool,bool,int)` -> `void` — Returns `void` (float delay, string text, Limb limb, bool force, bool resetTalkTimer, int layerRestrict).
  - [public] `Talker.TalkGlass()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `Talker.Update()` -> `void` — Returns `void`.
  - [public] `Talker.Vomit()` -> `void` — Returns `void`.
  - [public] `Talker.VomitBlood()` -> `void` — Returns `void`.
  - [public] `Talker.get_brainDamaged()` -> `bool` — Returns `bool`.
  - [public] `Talker.get_clampedUnscaledDeltaTime()` -> `float` — Returns `float`.
  - [public] `Talker.get_impairedSpeech()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `EndLabScript`, `Limb`, `Locale`, `PlayerCamera`, `Sound`, `TraderScript`, `Utils`

### `Talker+DelayTalkInfo` (`Talker.cs`) [non-public, reflection/Harmony only]
- **Роль:** Struct; fields: 6, properties: 0, methods: 0.
- **Поля:**
  - [public] `delay` (`float`, `Talker+DelayTalkInfo.delay`) — Field of type `float`.
  - [public] `force` (`bool`, `Talker+DelayTalkInfo.force`) — Field of type `bool`.
  - [public] `layerRestrict` (`int`, `Talker+DelayTalkInfo.layerRestrict`) — Field of type `int`.
  - [public] `limb` (`Limb`, `Talker+DelayTalkInfo.limb`) — Field of type `Limb`.
  - [public] `resetTalkTimer` (`bool`, `Talker+DelayTalkInfo.resetTalkTimer`) — Field of type `bool`.
  - [public] `text` (`string`, `Talker+DelayTalkInfo.text`) — Field of type `string`.
- **Harmony-точки:** нет.
- **Связи:** `Limb`

### `TechballScript` (`TechballScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 3.
- **Поля:**
  - [non-public, reflection/Harmony only] `rb` (`Rigidbody2D`, `TechballScript.rb`) — Field of type `Rigidbody2D`.
  - [non-public, reflection/Harmony only] `timeBeforeJump` (`float`, `TechballScript.timeBeforeJump`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `TechballScript.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TechballScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TechballScript.Update()` -> `void` — Returns `void`.
- **Связи:** `PlayerCamera`, `Sound`

### `TerminalScript` (`TerminalScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 2.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `TerminalScript.#ctor()` -> `void` — Returns `void`.
  - [public] `TerminalScript.OnUse()` -> `void` — Returns `void`.
- **Связи:** `ConsoleScript`

### `TourniquetScript` (`TourniquetScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 5, properties: 0, methods: 6.
- **Поля:**
  - [public] `affectedLimbs` (`List<Limb>`, `TourniquetScript.affectedLimbs`) — Field of type `List<Limb>`.
  - [public] `condition` (`float`, `TourniquetScript.condition`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `img` (`UnityEngine.UI.Image`, `TourniquetScript.img`) — Field of type `Image`.
  - [non-public, reflection/Harmony only] `limb` (`Limb`, `TourniquetScript.limb`) — Field of type `Limb`.
  - [public] `timeApplied` (`float`, `TourniquetScript.timeApplied`) — Field of type `float`.
- **Harmony-точки:**
  - [public] `TourniquetScript.#ctor()` -> `void` — Returns `void`.
  - [public static] `TourniquetScript.GetLowerLimbs(Limb,List<Limb>)` -> `List<Limb>` — Returns `List<Limb>` (Limb lm, List<Limb> limbs).
  - [public] `TourniquetScript.OnDismember()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TourniquetScript.Start()` -> `void` — Returns `void`.
  - [public] `TourniquetScript.TakeOff()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TourniquetScript.Update()` -> `void` — Returns `void`.
- **Связи:** `Body`, `Limb`, `WoundView`, `WoundView+LimbCondition`

### `TraderItem` (`TraderItem.cs`) [public]
- **Роль:** Class (: `object`); fields: 4, properties: 1, methods: 2.
- **Поля:**
  - [public] `bought` (`bool`, `TraderItem.bought`) — Field of type `bool`.
  - [public] `id` (`string`, `TraderItem.id`) — Field of type `string`.
  - [public] `info` (`ItemInfo { get; }`, `TraderItem.info`) — Property of type `ItemInfo`.
  - [public] `preference` (`TraderScript.TraderItemPreference`, `TraderItem.preference`) — Field of type `TraderScript.TraderItemPreference`.
  - [public] `value` (`int`, `TraderItem.value`) — Field of type `int`.
- **Harmony-точки:**
  - [public] `TraderItem.#ctor()` -> `void` — Returns `void`.
  - [public] `TraderItem.get_info()` -> `ItemInfo` — Returns `ItemInfo`.
- **Связи:** `Item`, `ItemInfo`

### `TraderScript` (`TraderScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 55, properties: 3, methods: 34.
- **Поля:**
  - [public static] `HostilityRepThreshold` (`float`, `TraderScript.HostilityRepThreshold`) — Field of type `float`.
  - [public static] `MAX_VALUE_GIVEN` (`int`, `TraderScript.MAX_VALUE_GIVEN`) — Field of type `int`.
  - [public] `MoveRange` (`RangeF`, `TraderScript.MoveRange`) — Field of type `RangeF`.
  - [public static] `WantsKeepPriceMult` (`float`, `TraderScript.WantsKeepPriceMult`) — Field of type `float`.
  - [public static] `WantsTradePriceMult` (`float`, `TraderScript.WantsTradePriceMult`) — Field of type `float`.
  - [public] `actualReputation` (`float { get; }`, `TraderScript.actualReputation`) — Property of type `float`.
  - [public] `attackAnimation` (`GameObject`, `TraderScript.attackAnimation`) — Field of type `GameObject`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `TraderScript.body`) — Property of type `Body`.
  - [non-public, reflection/Harmony only] `bonusArmRot` (`float[]`, `TraderScript.bonusArmRot`) — Field of type `float[]`.
  - [public] `bonusRot` (`float`, `TraderScript.bonusRot`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `TraderScript.build`) — Field of type `BuildingEntity`.
  - [public] `character` (`int`, `TraderScript.character`) — Field of type `int`.
  - [public] `collapsedCategories` (`List<TraderScript.TraderItemPreference>`, `TraderScript.collapsedCategories`) — Field of type `List<TraderScript.TraderItemPreference>`.
  - [non-public, reflection/Harmony only] `desiredPos` (`Vector2`, `TraderScript.desiredPos`) — Field of type `Vector2`.
  - [non-public, reflection/Harmony only] `didDeathMoodDebuff` (`bool`, `TraderScript.didDeathMoodDebuff`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `didHug` (`bool`, `TraderScript.didHug`) — Field of type `bool`.
  - [public] `didMove` (`bool`, `TraderScript.didMove`) — Field of type `bool`.
  - [public] `eyeSprites` (`Sprite[]`, `TraderScript.eyeSprites`) — Field of type `Sprite[]`.
  - [public] `eyes` (`SpriteRenderer`, `TraderScript.eyes`) — Field of type `SpriteRenderer`.
  - [public] `farEnoughToMove` (`bool`, `TraderScript.farEnoughToMove`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `freeAmount` (`int`, `TraderScript.freeAmount`) — Field of type `int`.
  - [non-public, reflection/Harmony only] `freeDressing` (`bool`, `TraderScript.freeDressing`) — Field of type `bool`.
  - [public] `haggleAmount` (`float`, `TraderScript.haggleAmount`) — Field of type `float`.
  - [public] `head` (`Transform`, `TraderScript.head`) — Field of type `Transform`.
  - [public] `headRender` (`SpriteRenderer`, `TraderScript.headRender`) — Field of type `SpriteRenderer`.
  - [public] `headSprites` (`Sprite[]`, `TraderScript.headSprites`) — Field of type `Sprite[]`.
  - [public] `heightMult` (`float`, `TraderScript.heightMult`) — Field of type `float`.
  - [public] `hostile` (`bool { get; }`, `TraderScript.hostile`) — Property of type `bool`.
  - [non-public, reflection/Harmony only] `hostileLineTime` (`int`, `TraderScript.hostileLineTime`) — Field of type `int`.
  - [public] `hostility` (`float`, `TraderScript.hostility`) — Field of type `float`.
  - [public] `hurtPitch` (`float`, `TraderScript.hurtPitch`) — Field of type `float`.
  - [public] `items` (`List<TraderItem>`, `TraderScript.items`) — Field of type `List<TraderItem>`.
  - [public] `lArm` (`Transform`, `TraderScript.lArm`) — Field of type `Transform`.
  - [public] `lFoot` (`Transform`, `TraderScript.lFoot`) — Field of type `Transform`.
  - [public] `lThigh` (`Transform`, `TraderScript.lThigh`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `lastAttackTime` (`float`, `TraderScript.lastAttackTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `lastSlept` (`bool`, `TraderScript.lastSlept`) — Field of type `bool`.
  - [public] `lerptrans` (`Transform[]`, `TraderScript.lerptrans`) — Field of type `Transform[]`.
  - [non-public, reflection/Harmony only] `mat` (`Material`, `TraderScript.mat`) — Field of type `Material`.
  - [public] `minHugReputation` (`float`, `TraderScript.minHugReputation`) — Field of type `float`.
  - [public] `painSounds` (`AudioClip[]`, `TraderScript.painSounds`) — Field of type `AudioClip[]`.
  - [public] `rArm` (`Transform`, `TraderScript.rArm`) — Field of type `Transform`.
  - [public] `rFoot` (`Transform`, `TraderScript.rFoot`) — Field of type `Transform`.
  - [public] `rThigh` (`Transform`, `TraderScript.rThigh`) — Field of type `Transform`.
  - [public] `reputation` (`float`, `TraderScript.reputation`) — Field of type `float`.
  - [public] `rotatePoint` (`Transform`, `TraderScript.rotatePoint`) — Field of type `Transform`.
  - [public] `shiftface` (`bool`, `TraderScript.shiftface`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `sitTime` (`float`, `TraderScript.sitTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `standAmount` (`float`, `TraderScript.standAmount`) — Field of type `float`.
  - [public] `standTarget` (`float`, `TraderScript.standTarget`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `standVelocity` (`float`, `TraderScript.standVelocity`) — Field of type `float`.
  - [public] `startedConvo` (`bool`, `TraderScript.startedConvo`) — Field of type `bool`.
  - [public] `talkTime` (`float`, `TraderScript.talkTime`) — Field of type `float`.
  - [public] `talker` (`Talker`, `TraderScript.talker`) — Field of type `Talker`.
  - [public] `torso` (`Transform`, `TraderScript.torso`) — Field of type `Transform`.
  - [public] `totalValueGiven` (`int`, `TraderScript.totalValueGiven`) — Field of type `int`.
  - [public] `valueGiven` (`int`, `TraderScript.valueGiven`) — Field of type `int`.
  - [public] `valueMultiplierCurve` (`AnimationCurve`, `TraderScript.valueMultiplierCurve`) — Field of type `AnimationCurve`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `TraderScript.#cctor()` -> `void` — Returns `void`.
  - [public] `TraderScript.#ctor()` -> `void` — Returns `void`.
  - [public] `TraderScript.AnimalDeath()` -> `void` — Returns `void`.
  - [public] `TraderScript.AnimalHit()` -> `void` — Returns `void`.
  - [public] `TraderScript.AskToMove()` -> `bool` — Returns `bool`.
  - [non-public, reflection/Harmony only] `TraderScript.Awake()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TraderScript.Convo()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `TraderScript.DelayedTalk(string)` -> `IEnumerator` — Returns `IEnumerator` (string text).
  - [public] `TraderScript.DoRest()` -> `void` — Returns `void`.
  - [public] `TraderScript.DoWakeUpGreet()` -> `void` — Returns `void`.
  - [public] `TraderScript.DropInventory()` -> `void` — Returns `void`.
  - [public] `TraderScript.GenerateInventory()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TraderScript.GenerateSingleItemList(TraderScript.TraderItemPreference)` -> `List<TraderItem>` — Returns `List<TraderItem>` (TraderScript.TraderItemPreference pref).
  - [public] `TraderScript.GiveItem(Item)` -> `void` — Returns `void` (Item item).
  - [public] `TraderScript.ItemPrice(TraderItem)` -> `int` — Returns `int` (TraderItem item).
  - [public] `TraderScript.LightBroken()` -> `void` — Returns `void`.
  - [public] `TraderScript.MeetPlayer()` -> `void` — Returns `void`.
  - [public] `TraderScript.OnUse()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TraderScript.OnWillRenderObject()` -> `void` — Returns `void`.
  - [public static] `TraderScript.PrefToColor(TraderScript.TraderItemPreference)` -> `Color` — Returns `Color` (TraderScript.TraderItemPreference pref).
  - [public] `TraderScript.PromptResponse(string)` -> `void` — Returns `void` (string type).
  - [non-public, reflection/Harmony only] `TraderScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TraderScript.Swing()` -> `void` — Returns `void`.
  - [public] `TraderScript.Threaten()` -> `void` — Returns `void`.
  - [public] `TraderScript.TryHaggle()` -> `void` — Returns `void`.
  - [public] `TraderScript.TryHug()` -> `void` — Returns `void`.
  - [public] `TraderScript.TryPurchase(TraderItem)` -> `void` — Returns `void` (TraderItem item).
  - [non-public, reflection/Harmony only] `TraderScript.Update()` -> `void` — Returns `void`.
  - [public] `TraderScript.UpdateScreen()` -> `void` — Returns `void`.
  - [public] `TraderScript.ValueMultiplier()` -> `float` — Returns `float`.
  - [non-public, reflection/Harmony only] `TraderScript.WakeUpGreet()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public] `TraderScript.get_actualReputation()` -> `float` — Returns `float`.
  - [non-public, reflection/Harmony only] `TraderScript.get_body()` -> `Body` — Returns `Body`.
  - [public] `TraderScript.get_hostile()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `BuildingEntity`, `Container`, `FluidManager`, `Item`, `ItemInfo`, `ItemLootPool`, `Limb`, `Locale`, `PlayerCamera`

### `TraderScript+TraderItemPreference` (`TraderScript.cs`) [public]
- **Роль:** Enum; fields: 3, properties: 0, methods: 0.
- **Поля:**
  - [public static] `Indifferent` (`TraderScript.TraderItemPreference`, `TraderScript+TraderItemPreference.Indifferent`) — Field of type `TraderScript.TraderItemPreference`.
  - [public static] `WantsKeep` (`TraderScript.TraderItemPreference`, `TraderScript+TraderItemPreference.WantsKeep`) — Field of type `TraderScript.TraderItemPreference`.
  - [public static] `WantsTrade` (`TraderScript.TraderItemPreference`, `TraderScript+TraderItemPreference.WantsTrade`) — Field of type `TraderScript.TraderItemPreference`.
- **Harmony-точки:** нет.

### `TurbulentModifier` (`TurbulentModifier.cs`) [public]
- **Роль:** Class (: `LayerModifier`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `TurbulentModifier.#ctor(int)` -> `void` — Returns `void` (int index).
  - [public] `TurbulentModifier.Disable(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
  - [public] `TurbulentModifier.Initialize(WorldGeneration)` -> `void` — Returns `void` (WorldGeneration world).
- **Связи:** `LayerModifier`, `WorldGeneration`

### `TurretScript` (`TurretScript.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 14, properties: 1, methods: 6.
- **Поля:**
  - [public] `barrel` (`Transform`, `TurretScript.barrel`) — Field of type `Transform`.
  - [non-public, reflection/Harmony only] `beepTime` (`float`, `TurretScript.beepTime`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `build` (`BuildingEntity`, `TurretScript.build`) — Field of type `BuildingEntity`.
  - [public] `didBeep` (`bool`, `TurretScript.didBeep`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `didShoot` (`bool`, `TurretScript.didShoot`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `didcountsound` (`bool`, `TurretScript.didcountsound`) — Field of type `bool`.
  - [non-public, reflection/Harmony only] `explodeCount` (`float`, `TurretScript.explodeCount`) — Field of type `float`.
  - [public] `fireLight` (`UnityEngine.Rendering.Universal.Light2D`, `TurretScript.fireLight`) — Field of type `Light2D`.
  - [public] `fireSprite` (`Sprite`, `TurretScript.fireSprite`) — Field of type `Sprite`.
  - [public] `lightSprite` (`SpriteRenderer`, `TurretScript.lightSprite`) — Field of type `SpriteRenderer`.
  - [public] `normSprite` (`Sprite`, `TurretScript.normSprite`) — Field of type `Sprite`.
  - [public] `shotPowerMultiplier` (`float`, `TurretScript.shotPowerMultiplier`) — Field of type `float`.
  - [public] `shotSoundOverride` (`string`, `TurretScript.shotSoundOverride`) — Field of type `string`.
  - [non-public, reflection/Harmony only] `spr` (`SpriteRenderer`, `TurretScript.spr`) — Field of type `SpriteRenderer`.
  - [public] `timeSinceFired` (`float { get; set; }`, `TurretScript.timeSinceFired`) — Property of type `float`.
- **Harmony-точки:**
  - [public] `TurretScript.#ctor()` -> `void` — Returns `void`.
  - [public static] `TurretScript.Shoot(FireInfo)` -> `void` — Returns `void` (FireInfo info).
  - [non-public, reflection/Harmony only] `TurretScript.Start()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TurretScript.Update()` -> `void` — Returns `void`.
  - [public] `TurretScript.get_timeSinceFired()` -> `float` — Returns `float`.
  - [non-public, reflection/Harmony only] `TurretScript.set_timeSinceFired(float)` -> `void` — Returns `void` (float value).
- **Связи:** `Body`, `BuildingEntity`, `EndLabScript`, `ExplosionParams`, `FireInfo`, `Limb`, `Locale`, `PlayerCamera`, `RangeF`, `Shaker`

### `TutorialCourse` (`TutorialCourse.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 2, methods: 8.
- **Поля:**
  - [public static] `body` (`Body { get; }`, `TutorialCourse.body`) — Property of type `Body`.
  - [public static] `tutorial` (`TutorialHandler { get; }`, `TutorialCourse.tutorial`) — Property of type `TutorialHandler`.
- **Harmony-точки:**
  - [non-public, reflection/Harmony only] `TutorialCourse.#ctor()` -> `void` — Returns `void`.
  - [public] `TutorialCourse.GiveItemToBody(string)` -> `IEnumerator` — Returns `IEnumerator` (string item).
  - [public] `TutorialCourse.LocaleName()` -> `string` — Returns `string`.
  - [public] `TutorialCourse.PlaceObjectAt(string,Vector2)` -> `IEnumerator` — Returns `IEnumerator` (string obj, Vector2 pos).
  - [public] `TutorialCourse.PourLiquidAt(byte,Vector2)` -> `IEnumerator` — Returns `IEnumerator` (byte id, Vector2 pos).
  - [public] `TutorialCourse.Sequence()` -> `IEnumerator` — Returns `IEnumerator`.
  - [public static] `TutorialCourse.get_body()` -> `Body` — Returns `Body`.
  - [public static] `TutorialCourse.get_tutorial()` -> `TutorialHandler` — Returns `TutorialHandler`.
- **Связи:** `Body`, `PlayerCamera`, `TutorialHandler`

### `TutorialCraftButtonBehaviour` (`TutorialCraftButtonBehaviour.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 1, properties: 0, methods: 3.
- **Поля:**
  - [public] `onReset` (`UnityEngine.Events.UnityEvent`, `TutorialCraftButtonBehaviour.onReset`) — Field of type `UnityEvent`.
- **Harmony-точки:**
  - [public] `TutorialCraftButtonBehaviour.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TutorialCraftButtonBehaviour.Awake()` -> `void` — Returns `void`.
  - [public] `TutorialCraftButtonBehaviour.OnUse()` -> `void` — Returns `void`.
- **Связи:** `PlayerCamera`

### `TutorialHandler` (`TutorialHandler.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 41, properties: 3, methods: 31.
- **Поля:**
  - [public] `activeCourse` (`TutorialCourse`, `TutorialHandler.activeCourse`) — Field of type `TutorialCourse`.
  - [public] `armKnifeSpriteOverride` (`bool`, `TutorialHandler.armKnifeSpriteOverride`) — Field of type `bool`.
  - [public] `armSpeedMultiplier` (`float`, `TutorialHandler.armSpeedMultiplier`) — Field of type `float`.
  - [public static] `availableCourses` (`List<ValueTuple<string,int,Type>>`, `TutorialHandler.availableCourses`) — Field of type `List<ValueTuple<string,int,Type>>`.
  - [non-public, reflection/Harmony only] `blockPlaceQueue` (`List<TutorialHandler.BlockPlaceQuery>`, `TutorialHandler.blockPlaceQueue`) — Field of type `List<TutorialHandler.BlockPlaceQuery>`.
  - [public] `blockQueueEmpty` (`bool { get; }`, `TutorialHandler.blockQueueEmpty`) — Property of type `bool`.
  - [non-public, reflection/Harmony only] `body` (`Body { get; }`, `TutorialHandler.body`) — Property of type `Body`.
  - [public] `checkForEscape` (`bool`, `TutorialHandler.checkForEscape`) — Field of type `bool`.
  - [public] `clawArm` (`IKHandle`, `TutorialHandler.clawArm`) — Field of type `IKHandle`.
  - [public] `clawArmClosed` (`Material`, `TutorialHandler.clawArmClosed`) — Field of type `Material`.
  - [public] `clawArmKnife` (`Material`, `TutorialHandler.clawArmKnife`) — Field of type `Material`.
  - [public] `clawArmOpen` (`Material`, `TutorialHandler.clawArmOpen`) — Field of type `Material`.
  - [public] `clawArmPlace` (`Material`, `TutorialHandler.clawArmPlace`) — Field of type `Material`.
  - [public] `clawArmSound` (`AudioSource`, `TutorialHandler.clawArmSound`) — Field of type `AudioSource`.
  - [public] `courseSelectScreen` (`GameObject`, `TutorialHandler.courseSelectScreen`) — Field of type `GameObject`.
  - [public] `courseText` (`TMPro.TextMeshPro`, `TutorialHandler.courseText`) — Field of type `TextMeshPro`.
  - [public] `courseTextPrefab` (`GameObject`, `TutorialHandler.courseTextPrefab`) — Field of type `GameObject`.
  - [non-public, reflection/Harmony only] `courseTexts` (`List<TMPro.TextMeshProUGUI>`, `TutorialHandler.courseTexts`) — Field of type `List<TextMeshProUGUI>`.
  - [public] `customHighlight` (`UnityEngine.UI.Image`, `TutorialHandler.customHighlight`) — Field of type `Image`.
  - [public] `doorAnimator` (`Animator`, `TutorialHandler.doorAnimator`) — Field of type `Animator`.
  - [non-public, reflection/Harmony only] `escapeSequenceActive` (`bool`, `TutorialHandler.escapeSequenceActive`) — Field of type `bool`.
  - [public] `finishedTalking` (`bool { get; }`, `TutorialHandler.finishedTalking`) — Property of type `bool`.
  - [public] `forcePlayerAlive` (`bool`, `TutorialHandler.forcePlayerAlive`) — Field of type `bool`.
  - [public] `grabInfo` (`ValueTuple<Transform,int>`, `TutorialHandler.grabInfo`) — Field of type `ValueTuple<Transform,int>`.
  - [public] `handPos` (`Vector2`, `TutorialHandler.handPos`) — Field of type `Vector2`.
  - [public] `handPosCurrent` (`Vector2`, `TutorialHandler.handPosCurrent`) — Field of type `Vector2`.
  - [public] `healthPanelHighlight` (`UnityEngine.UI.Image`, `TutorialHandler.healthPanelHighlight`) — Field of type `Image`.
  - [public] `lastSpawnedObject` (`GameObject`, `TutorialHandler.lastSpawnedObject`) — Field of type `GameObject`.
  - [public] `leftButton` (`UnityEngine.UI.Button`, `TutorialHandler.leftButton`) — Field of type `Button`.
  - [public static] `main` (`TutorialHandler`, `TutorialHandler.main`) — Field of type `TutorialHandler`.
  - [public] `objectToCreate` (`string`, `TutorialHandler.objectToCreate`) — Field of type `string`.
  - [non-public, reflection/Harmony only] `placedBlockHistory` (`List<Vector2>`, `TutorialHandler.placedBlockHistory`) — Field of type `List<Vector2>`.
  - [public] `rightButton` (`UnityEngine.UI.Button`, `TutorialHandler.rightButton`) — Field of type `Button`.
  - [public] `selectedCourse` (`int`, `TutorialHandler.selectedCourse`) — Field of type `int`.
  - [public] `selectedCourseSmooth` (`float`, `TutorialHandler.selectedCourseSmooth`) — Field of type `float`.
  - [non-public, reflection/Harmony only] `sequenceCoroutine` (`Coroutine`, `TutorialHandler.sequenceCoroutine`) — Field of type `Coroutine`.
  - [public] `showHealthPanelHighlight` (`bool`, `TutorialHandler.showHealthPanelHighlight`) — Field of type `bool`.
  - [public] `showUiHighlight` (`bool`, `TutorialHandler.showUiHighlight`) — Field of type `bool`.
  - [public] `speakerTalker` (`Talker`, `TutorialHandler.speakerTalker`) — Field of type `Talker`.
  - [public] `speakerUI` (`TMPro.TextMeshProUGUI`, `TutorialHandler.speakerUI`) — Field of type `TextMeshProUGUI`.
  - [public] `turrets` (`TurretScript[]`, `TutorialHandler.turrets`) — Field of type `TurretScript[]`.
  - [non-public, reflection/Harmony only] `tutorialBounds` (`Rect`, `TutorialHandler.tutorialBounds`) — Field of type `Rect`.
  - [public] `tutorialMusic` (`AudioClip[]`, `TutorialHandler.tutorialMusic`) — Field of type `AudioClip[]`.
  - [public] `unlockRequirement` (`TMPro.TextMeshProUGUI`, `TutorialHandler.unlockRequirement`) — Field of type `TextMeshProUGUI`.
- **Harmony-точки:**
  - [non-public static, reflection/Harmony only] `TutorialHandler.#cctor()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.#ctor()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.AddBlockQuery(Vector2,ushort)` -> `void` — Returns `void` (Vector2 pos, ushort blockType).
  - [public] `TutorialHandler.AddBlockQuery(float,float,ushort)` -> `void` — Returns `void` (float x, float y, ushort blockType).
  - [public] `TutorialHandler.AddBlockQuery(int,int,ushort)` -> `void` — Returns `void` (int x, int y, ushort blockType).
  - [non-public, reflection/Harmony only] `TutorialHandler.Awake()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.ChangeSelectedCourse(int)` -> `void` — Returns `void` (int change).
  - [public] `TutorialHandler.ClawAt(Vector2)` -> `bool` — Returns `bool` (Vector2 pos).
  - [public] `TutorialHandler.ClawDistance(Vector2)` -> `float` — Returns `float` (Vector2 pos).
  - [public] `TutorialHandler.ClearAllPlacedBlocks()` -> `void` — Returns `void`.
  - [public static] `TutorialHandler.CompleteTut(int)` -> `void` — Returns `void` (int index).
  - [public] `TutorialHandler.EndCourse()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TutorialHandler.FixedUpdate()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.Grab(Transform)` -> `void` — Returns `void` (Transform transform).
  - [public] `TutorialHandler.HandleCourseSelect()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.PreventFromDying()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.SetHighlightAnchor(float,float,float,float)` -> `void` — Returns `void` (float min1, float min2, float max1, float max2).
  - [public] `TutorialHandler.SetHighlightPosition(Vector2)` -> `void` — Returns `void` (Vector2 pos).
  - [public] `TutorialHandler.SetHighlightPosition(float,float)` -> `void` — Returns `void` (float x, float y).
  - [public] `TutorialHandler.SetHighlightSize(float,float)` -> `void` — Returns `void` (float width, float height).
  - [public] `TutorialHandler.Speak(string)` -> `void` — Returns `void` (string text).
  - [non-public, reflection/Harmony only] `TutorialHandler.Start()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.StartCourse()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.StartCourse(Type)` -> `void` — Returns `void` (Type type).
  - [public] `TutorialHandler.StartSelectedCourse()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.Ungrab()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TutorialHandler.Update()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `TutorialHandler.UpdateHighlights()` -> `void` — Returns `void`.
  - [public] `TutorialHandler.get_blockQueueEmpty()` -> `bool` — Returns `bool`.
  - [non-public, reflection/Harmony only] `TutorialHandler.get_body()` -> `Body` — Returns `Body`.
  - [public] `TutorialHandler.get_finishedTalking()` -> `bool` — Returns `bool`.
- **Связи:** `Body`, `IKHandle`, `Item`, `KeyBinds`, `Locale`, `PlayerCamera`, `Sound`, `SteamManager`, `Talker`, `TurretScript`

### `TutorialHandler+BlockPlaceQuery` (`TutorialHandler.cs`) [non-public, reflection/Harmony only]
- **Роль:** Struct; fields: 2, properties: 0, methods: 0.
- **Поля:**
  - [public] `blockType` (`ushort`, `TutorialHandler+BlockPlaceQuery.blockType`) — Field of type `ushort`.
  - [public] `position` (`Vector2`, `TutorialHandler+BlockPlaceQuery.position`) — Field of type `Vector2`.
- **Harmony-точки:** нет.

### `UIHoverDescription` (`UIHoverDescription.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 0, properties: 0, methods: 3.
- **Поля:** нет.
- **Harmony-точки:**
  - [public] `UIHoverDescription.#ctor()` -> `void` — Returns `void`.
  - [public] `UIHoverDescription.OnPointerEnter(UnityEngine.EventSystems.PointerEventData)` -> `void` — Возвращает `void` (UnityEngine.EventSystems.PointerEventData pointerEventData).
  - [public] `UIHoverDescription.OnPointerExit(UnityEngine.EventSystems.PointerEventData)` -> `void` — Возвращает `void` (UnityEngine.EventSystems.PointerEventData pointerEventData).

### `UILocalizer` (`UILocalizer.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 2, properties: 0, methods: 2.
- **Поля:**
  - [public] `key` (`string`, `UILocalizer.key`) — Field of type `string`.
  - [public] `upper` (`bool`, `UILocalizer.upper`) — Field of type `bool`.
- **Harmony-точки:**
  - [public] `UILocalizer.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `UILocalizer.Start()` -> `void` — Returns `void`.
- **Связи:** `Locale`

### `UITooltip` (`UITooltip.cs`) [public]
- **Роль:** Class (: `MonoBehaviour`); fields: 5, properties: 0, methods: 2.
- **Поля:**
  - [public] `localeDesc` (`string`, `UITooltip.localeDesc`) — Field of type `string`.
  - [public] `localeName` (`string`, `UITooltip.localeName`) — Field of type `string`.
  - [public] `skipLocale` (`bool`, `UITooltip.skipLocale`) — Field of type `bool`.
  - [public] `tipDesc` (`string`, `UITooltip.tipDesc`) — Field of type `string`.
  - [public] `tipName` (`string`, `UITooltip.tipName`) — Field of type `string`.
- **Harmony-точки:**
  - [public] `UITooltip.#ctor()` -> `void` — Returns `void`.
  - [non-public, reflection/Harmony only] `UITooltip.Start()` -> `void` — Returns `void`.
- **Связи:** `Locale`
