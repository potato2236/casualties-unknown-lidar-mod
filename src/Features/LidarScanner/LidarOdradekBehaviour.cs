using UnityEngine;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Attached to <see cref="LidarSettings.OdradekItemId"/>. Ticks the dropped emergency beacon
    /// when loose, and while worn on the player's back drives kinetic charging, hands-free cursor
    /// auto-scanning, Threat Tracker upkeep, and shared scanner controls (wheel, MMB pulse, F clear).
    /// </summary>
    public sealed class LidarOdradekBehaviour : MonoBehaviour
    {
        private const float PowerOffThreshold = 0.001f;
        private const float PowerOnThreshold = 0.15f;
        private const float LowWarnThreshold = 0.20f;
        private const float LowWarnResetThreshold = 0.25f;
        private const float FlickerThreshold = 0.10f;

        private Item _item;
        private float _nextBeaconTime;
        private bool _poweredOn = true;
        private bool _warnedLow20;
        private float _flickerOffUntil;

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

            var playerCamera = PlayerCamera.main;
            Body body = playerCamera != null ? playerCamera.body : null;
            bool isWorn = body != null && body.GetWearableBySlotID("back") == _item;

            if (!isWorn)
            {
                LidarPower.TickDroppedBeacon(_item, ref _nextBeaconTime);
                return;
            }

            if (!body.conscious || PauseHandler.paused)
                return;

            float dt = Time.deltaTime;
            LidarPower.TickKineticCharge(body, _item, dt);

            LidarCapabilities caps = LidarCapabilities.FromItem(_item, isWornOdradek: true);
            if (!caps.IsValid)
                return;

            UpdatePowerState(caps.ChargeFraction, dt);

            if (_poweredOn && caps.HasTrackerModule)
                LidarTracker.Tick(body, caps, dt);

            if (LidarOverlay.Visible || LidarItemBehaviour.IsInputBlocked(playerCamera))
                return;

            LidarItemBehaviour.HandleSharedInput(body);

            if (_poweredOn && caps.HasCharge && !LidarSweep.Active && Time.unscaledTime >= _flickerOffUntil)
                LidarScannerService.ScanFanWithCaps(body, _item.transform.position, caps);
        }

        private void UpdatePowerState(float chargeFraction, float dt)
        {
            if (chargeFraction <= PowerOffThreshold)
            {
                _poweredOn = false;
                _warnedLow20 = false;
                _flickerOffUntil = 0f;
                return;
            }

            if (!_poweredOn)
            {
                if (chargeFraction >= PowerOnThreshold)
                {
                    _poweredOn = true;
                    _warnedLow20 = chargeFraction < LowWarnResetThreshold;
                    _flickerOffUntil = 0f;
                    LidarAudio.PlayPulseReady();
                }
                return;
            }

            if (chargeFraction < LowWarnThreshold && !_warnedLow20)
            {
                _warnedLow20 = true;
                LidarAudio.PlayOdradekLowWarn();
            }
            else if (chargeFraction >= LowWarnResetThreshold)
            {
                _warnedLow20 = false;
            }

            if (chargeFraction < FlickerThreshold && Time.unscaledTime >= _flickerOffUntil)
            {
                float lowT = 1f - Mathf.Clamp01(chargeFraction / FlickerThreshold);
                float stutterRate = Mathf.Lerp(0.8f, 5.5f, lowT);
                float triggerChance = 1f - Mathf.Exp(-stutterRate * Mathf.Max(0f, dt));
                if (UnityEngine.Random.value < triggerChance)
                {
                    float maxPause = Mathf.Lerp(0.11f, 0.22f, lowT);
                    _flickerOffUntil = Time.unscaledTime + UnityEngine.Random.Range(0.06f, maxPause);
                }
            }
        }
    }
}
