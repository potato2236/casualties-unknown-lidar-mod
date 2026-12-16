using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Per-item behaviour for handheld LiDAR scanners: ticks the dropped emergency beacon even
    /// when unequipped, and while held in the active hand handles mouse-wheel fan angle, MMB 360
    /// pulse, F clear, standalone B blackout toggle, and LMB fan audio.
    /// </summary>
    public sealed class LidarItemBehaviour : MonoBehaviour
    {
        private Item _item;
        private float _nextBeaconTime;
        private bool _wasFanActive;

        private void Awake()
        {
            _item = GetComponent<Item>();
        }

        private void Start()
        {
            LidarPower.EnsureBuiltInBattery(_item);
        }

        private void Update()
        {
            if (_item == null)
                return;

            // Always tick dropped beacon so a loose scanner pulses even at 0% charge.
            LidarPower.TickDroppedBeacon(_item, ref _nextBeaconTime);

            var playerCamera = PlayerCamera.main;
            if (playerCamera == null)
                return;

            Body body = playerCamera.body;
            if (body == null || !body.conscious || !body.HoldingItem(body.handSlot) || body.GetItem(body.handSlot) != _item)
            {
                StopFanHumIfActive();
                return;
            }

            if (LidarOverlay.Visible || IsInputBlocked(playerCamera))
            {
                StopFanHumIfActive();
                return;
            }

            bool odradekActiveOnBack = IsOdradekWorn(body);
            if (!odradekActiveOnBack)
                HandleSharedInput(body);

            bool hasCharge = _item.battery != null ? _item.battery.hasCharge : _item.condition > 0f;
            bool fanActive = Input.GetMouseButton(0) && !LidarSweep.Active && hasCharge;
            LidarAudio.UpdateFanHum(fanActive);
            _wasFanActive = fanActive;
        }

        private void OnDisable()
        {
            StopFanHumIfActive();
        }

        private void StopFanHumIfActive()
        {
            if (!_wasFanActive)
                return;

            LidarAudio.UpdateFanHum(false);
            _wasFanActive = false;
        }

        private static bool IsOdradekWorn(Body body)
        {
            Item back = body.GetWearableBySlotID("back");
            return back != null && LidarCapabilities.GetTier(back.id) == LidarTier.Odradek;
        }

        internal static void HandleSharedInput(Body body)
        {
            LidarCapabilities caps = LidarCapabilities.Resolve(body);

            float wheel = Input.GetAxis("Mouse ScrollWheel");
            if (caps.Tier >= LidarTier.Upgraded && Mathf.Abs(wheel) > 0.0001f)
            {
                LidarOverlay.AdjustFanAngle(wheel);
                LidarAudio.PlayDensityTick(wheel > 0f);
            }

            if (Input.GetKeyDown(LidarSettings.PulseKey))
                LidarSweep.TryStart(body);

            if (Input.GetKeyDown(KeyCode.F))
            {
                LidarScannerService.ClearAll();
                LidarAudio.PlayClear();
            }

            if (!LidarGameMode.IsBlackoutRunActive && Input.GetKeyDown(KeyCode.B))
                LidarBlackout.Toggle();
        }

        internal static bool IsInputBlocked(PlayerCamera playerCamera)
        {
            if (PauseHandler.paused)
                return true;
            if (MinigameBase.main != null && MinigameBase.main.currentMinigame != null)
                return true;
            if (LiquidTransfer.instance != null)
                return true;
            if (playerCamera.woundView != null && playerCamera.woundView.activeSelf)
                return true;
            if (ConsoleScript.instance != null && ConsoleScript.instance.active)
                return true;
            if (UIUtil.IsPointerOverUIElement())
                return true;
            return false;
        }
    }
}
