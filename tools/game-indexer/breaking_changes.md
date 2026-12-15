# Отчет об обратной несовместимости и изменениях сборки (Breaking Changes)

- **Дата формирования:** `2026-12-12 19:43:05 UTC`
- **Удаленных символов (REMOVED):** `0`
- **Изменившихся символов (STALE):** `43`
- **Новых символов (NEW):** `0`

## Совместимость с Harmony-патчами мода (`src/`)
Активные патчи из `src/` не затронуты изменениями сборки.

## 1. Удаленные символы (`REMOVED`): отсутствуют (0)

## 2. Изменившиеся сигнатуры (`STALE`)
| Ключ символа | Тип | Старый хэш | Новый хэш | Новая сигнатура |
| :--- | :---: | :---: | :---: | :--- |
| `M:AEDMinigame.Update(List<RaycastResult>)` | method | `81bfa974a86382ee` | `dbe60a5e309b8343` | `AEDMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:AmputationMinigame.Update(List<RaycastResult>)` | method | `c1a8f610043a2507` | `ba11b842d2a13dab` | `AmputationMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:BandageMinigame.Update(List<RaycastResult>)` | method | `4f408f1cf7a2ad05` | `d1f19e67e4dffe64` | `BandageMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:CargoMinigame.Update(List<RaycastResult>)` | method | `f086dffd05698d05` | `2ffdfc07f685c52f` | `CargoMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:CoUtils.OnSceneChanged(Scene,Scene)` | method | `9b354908745342d4` | `3bfde00225c5fa32` | `CoUtils.OnSceneChanged(UnityEngine.SceneManagement.Scene,UnityEngine.SceneManagement.Scene)` |
| `M:ConsoleScript.SceneChanged(Scene,Scene)` | method | `02bf84ce0681f95d` | `9166b9ae00e1c0bd` | `ConsoleScript.SceneChanged(UnityEngine.SceneManagement.Scene,UnityEngine.SceneManagement.Scene)` |
| `M:DislocationMinigame.CheckForHit(List<RaycastResult>)` | method | `97b85b70df011c0e` | `2185fb34a3a5ddb8` | `DislocationMinigame.CheckForHit(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:DislocationMinigame.Update(List<RaycastResult>)` | method | `f8bce8bf0345af01` | `2b86cf859fe6d40b` | `DislocationMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:DuneMode.OnSceneLoaded(Scene,LoadSceneMode)` | method | `dd0ef8e54ae69aeb` | `56114c4f187c43cd` | `DuneMode.OnSceneLoaded(UnityEngine.SceneManagement.Scene,UnityEngine.SceneManagement.LoadSceneMode)` |
| `M:HandCrankMinigame.Update(List<RaycastResult>)` | method | `a05e6747d4772356` | `2d732a4858236c86` | `HandCrankMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:InvButton.Overlaps(List<RaycastResult>)` | method | `226f67f32197f45c` | `090978c3414c4597` | `InvButton.Overlaps(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:KeypadMinigame.CheckCasts(List<RaycastResult>)` | method | `7e342f34a0885bff` | `c33c5449c0c952e7` | `KeypadMinigame.CheckCasts(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:KeypadMinigame.Update(List<RaycastResult>)` | method | `724eb159d66ecdc4` | `ae4d84a7694e32ed` | `KeypadMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:LockpingMinigame.Update(List<RaycastResult>)` | method | `5f74d6aa9b407bab` | `c04793fd43278359` | `LockpingMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:ManualDefibMinigame.Update(List<RaycastResult>)` | method | `6dc060a964a30401` | `9d72ad3c0e85caa7` | `ManualDefibMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:Minigame.Update(List<RaycastResult>)` | method | `9f17c28bc625b7b5` | `fcf48ac636b85c78` | `Minigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:PlayerCamera.HandleDragging(List<RaycastResult>,ref UsableObject)` | method | `4c716dea1408bb0f` | `60f068b320db1401` | `PlayerCamera.HandleDragging(List<UnityEngine.EventSystems.RaycastResult>,ref UsableObject)` |
| `M:PlayerCamera.HandleMouseOver(List<RaycastResult>,ref UsableObject)` | method | `b0b8b768b30e9a5c` | `081a6043b61fe014` | `PlayerCamera.HandleMouseOver(List<UnityEngine.EventSystems.RaycastResult>,ref UsableObject)` |
| `M:PlayerCamera.HandleReleaseDragging(List<RaycastResult>)` | method | `92ea0d215cba7e01` | `7d29425c77d2dc02` | `PlayerCamera.HandleReleaseDragging(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:PlayerCamera.HandleStartDragging(List<RaycastResult>,ref UsableObject)` | method | `ef93ae1f2edfdafc` | `79c341057215f203` | `PlayerCamera.HandleStartDragging(List<UnityEngine.EventSystems.RaycastResult>,ref UsableObject)` |
| `M:PlayerCamera.HandleWhileDragging(List<RaycastResult>)` | method | `770f7fa4e0ad47df` | `78ecb324fbe87db7` | `PlayerCamera.HandleWhileDragging(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:PlayerCamera.TryPerformInventoryAction(RaycastResult,List<RaycastResult>)` | method | `67da5c4cc8919d99` | `2b332a51ed9e5bcb` | `PlayerCamera.TryPerformInventoryAction(UnityEngine.EventSystems.RaycastResult,List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:PlayerCamera.TryPerformRadialAction(RaycastResult)` | method | `f9a18b9480cc3b09` | `cb81ef5d1444d8f7` | `PlayerCamera.TryPerformRadialAction(UnityEngine.EventSystems.RaycastResult)` |
| `M:PlayerCamera.TryPerformSpecialUIAction(RaycastResult)` | method | `3de040c95c401bf9` | `85a5fdbe089b4de6` | `PlayerCamera.TryPerformSpecialUIAction(UnityEngine.EventSystems.RaycastResult)` |
| `M:PlayerCamera.TryPerformUIActions(List<RaycastResult>)` | method | `27c22a564bbf56b2` | `bb58c235f1384e44` | `PlayerCamera.TryPerformUIActions(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:PlayerCamera.TryPickupFromUI(List<RaycastResult>)` | method | `849ef3564c846aae` | `6ef4cc2f41a72977` | `PlayerCamera.TryPickupFromUI(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:PlayerCamera.UpdateRadialWhileDragging(List<RaycastResult>)` | method | `a7f6359ab46937cf` | `3b0e072a16b24de2` | `PlayerCamera.UpdateRadialWhileDragging(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:ProsthesisRepairMinigame.Update(List<RaycastResult>)` | method | `385562520ab9442d` | `5338881a2d9b010f` | `ProsthesisRepairMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:ScrollableText.CreateText(string,bool,List<Sprite>,TMP_FontAsset)` | method | `a9d7a1700f3f3282` | `82ed08f2df97d507` | `ScrollableText.CreateText(string,bool,List<Sprite>,TMPro.TMP_FontAsset)` |
| `M:SelfHarmMinigame.Update(List<RaycastResult>)` | method | `5f2f8cd7ccd58f51` | `6ca53d890851b962` | `SelfHarmMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:SettingsMenu.WaitForKeyPress(SettingKeybind,TextMeshProUGUI)` | method | `68925707f9de706f` | `5bf6a8a8f1c1828f` | `SettingsMenu.WaitForKeyPress(SettingKeybind,TMPro.TextMeshProUGUI)` |
| `M:ShrapnelMinigame.Update(List<RaycastResult>)` | method | `3de7da0f85cacef7` | `08e4b1af28883b55` | `ShrapnelMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:SyringeMinigame.Update(List<RaycastResult>)` | method | `4f4ed15d24c28d94` | `eff0c5a28d430cfc` | `SyringeMinigame.Update(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:UIHoverDescription.OnPointerEnter(PointerEventData)` | method | `7e774f63a09e38c8` | `b1554547f68a4ad9` | `UIHoverDescription.OnPointerEnter(UnityEngine.EventSystems.PointerEventData)` |
| `M:UIHoverDescription.OnPointerExit(PointerEventData)` | method | `1dc181d6660d0bd7` | `702c29992d23cc54` | `UIHoverDescription.OnPointerExit(UnityEngine.EventSystems.PointerEventData)` |
| `M:UIUtil.GetUITooltip(List<RaycastResult>)` | method | `765da98429c698df` | `67895e4c0c2b0fed` | `UIUtil.GetUITooltip(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:UIUtil.IsPointerOverUIElement(List<RaycastResult>)` | method | `aa58eeb96738f817` | `f85b03c38f3ed821` | `UIUtil.IsPointerOverUIElement(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:UIUtil.IsPointerOverUIElementContext(List<RaycastResult>)` | method | `95dde15988892d34` | `33be0f0be82b46a9` | `UIUtil.IsPointerOverUIElementContext(List<UnityEngine.EventSystems.RaycastResult>)` |
| `M:WorldGeneration.CreateBackground(string,Tilemap,int,bool)` | method | `c686ed3790fa514e` | `344869acc18ad300` | `WorldGeneration.CreateBackground(string,UnityEngine.Tilemaps.Tilemap,int,bool)` |
| `M:WorldGeneration.GenerateObjectAtPos(Vector2Int,Tilemap,float,bool)` | method | `c1a81dd1d690e139` | `5d080691eda3a1cb` | `WorldGeneration.GenerateObjectAtPos(Vector2Int,UnityEngine.Tilemaps.Tilemap,float,bool)` |
| `M:WorldGeneration.GenerateObjectAtPosFast(Vector2Int,Tilemap)` | method | `288e3632d6bc6b78` | `f781c7b39f866869` | `WorldGeneration.GenerateObjectAtPosFast(Vector2Int,UnityEngine.Tilemaps.Tilemap)` |
| `M:WoundView.FlashText(TextMeshProUGUI,bool)` | method | `05568b57bbe6b4d4` | `1dcbcacc57209f1c` | `WoundView.FlashText(TMPro.TextMeshProUGUI,bool)` |
| `M:WoundViewLimb.OnPointerEnter(PointerEventData)` | method | `27e546cd4e47288f` | `5d681b669cc28922` | `WoundViewLimb.OnPointerEnter(UnityEngine.EventSystems.PointerEventData)` |
