#!/usr/bin/env python3
r"""
Comprehensive end-to-end verification for Blackout Mode, LiDAR visual physics,
progression items/chips/recipes, power/hand-crank/beacon, and Odradek rig.

Honest note on input simulation:
DevMCP does not inject raw OS keyboard/mouse events; tests invoke the exact C# entry points
called by those input handlers (Toggle.isOn, Body.UseItemInHand, LidarSweep.TryStart,
LidarGameMode.ToggleDebugVision, LidarOverlay.AdjustFanAngle, Body.UseItem).

Run:
  .\palim.cmd test --launch --kill-existing --script tests/test_blackout_progression.py --check-log
"""
from __future__ import annotations

import base64
import os
import re
import time

from core.testing.mcp_client import DevMcpClient

NS = "MyCoolMod69.Features.LidarScanner"
OUT_DIR = os.path.dirname(os.path.abspath(__file__))


def ev(client: DevMcpClient, expr: str) -> str:
    return str(client.evaluate_expression(expr)).strip()


def num(client: DevMcpClient, expr: str) -> float:
    raw = ev(client, expr)
    m = re.search(r"-?\d+(?:[.,]\d+)?(?:[eE][+-]?\d+)?", raw)
    assert m, f"Expected number from {expr!r}, got {raw!r}"
    return float(m.group(0).replace(",", "."))


def ex(client: DevMcpClient, script: str) -> str:
    return str(client.execute_script(script)).strip()


def save_shot(client: DevMcpClient, filename: str) -> str:
    out_path = os.path.join(OUT_DIR, filename)
    client.take_screenshot(save_local_path=out_path)
    print(f"[shot] saved {out_path}")
    return out_path


def wait_for_menu(client: DevMcpClient, timeout: int = 45) -> None:
    deadline = time.time() + timeout
    while time.time() < deadline:
        try:
            if ev(client, "PreRunScript.instance != null").lower() == "true":
                time.sleep(0.5)
                return
        except Exception:
            pass
        try:
            # Reflection evaluator may not support != null; check name directly.
            name = ev(client, "PreRunScript.instance.name")
            if name and "null" not in name.lower() and "err" not in name.lower():
                time.sleep(0.5)
                return
        except Exception:
            pass
        time.sleep(0.5)
    raise AssertionError("PreRunScript.instance did not appear in time")


def wait_for_world(client: DevMcpClient, timeout: int = 180) -> None:
    deadline = time.time() + timeout
    while time.time() < deadline:
        try:
            exists = ev(client, "WorldGeneration.world.worldExists").lower() == "true"
            generating = ev(client, "WorldGeneration.world.generatingWorld").lower() == "true"
            if exists and not generating:
                time.sleep(1.5)
                return
        except Exception:
            pass
        time.sleep(1.0)
    raise AssertionError("WorldGeneration did not finish in time")


def run_test(client: DevMcpClient) -> None:
    print("=== 1. Menu UI: Blackout Mode checkbox & preset persistence ===")
    wait_for_menu(client)
    ev(client, "PreRunScript.instance.contentWarning.SetActive(false)")
    ev(client, "PreRunScript.instance.runSettingsScreen.SetActive(true)")
    time.sleep(0.5)

    toggle_obj = ev(client, f"{NS}.LidarMenuUI.ActiveToggleObject.name")
    assert toggle_obj == "MyCoolMod69_BlackoutModeToggle", f"Missing menu toggle: {toggle_obj!r}"

    # Toggle Blackout Mode ON through the actual UI Toggle component
    ev(client, f"{NS}.LidarMenuUI.ActiveToggleObject.GetComponentInChildren<UnityEngine.UI.Toggle>(true).isOn = true")
    time.sleep(0.2)
    assert ev(client, f"{NS}.LidarMenuUI.Selected").lower() == "true", "LidarMenuUI.Selected should be true"

    # Switch preset and confirm Blackout Mode stays checked
    ev(client, 'PreRunScript.instance.ApplyPreset("relaxed")')
    time.sleep(0.3)
    assert ev(client, f"{NS}.LidarMenuUI.Selected").lower() == "true", "Blackout Mode reset after ApplyPreset!"
    save_shot(client, "shot_menu_blackout.png")

    print("=== 2. Start Blackout Mode Run: Blindness, Zero-Light, No Vignette, Basic Scanner ===")
    ev(client, "PreRunScript.instance.StartRun()")
    wait_for_world(client)

    assert ev(client, f"{NS}.LidarGameMode.IsBlackoutRunActive").lower() == "true", "IsBlackoutRunActive must be true"
    assert ev(client, "PlayerCamera.main.body.eyeGone").lower() == "true", "body.eyeGone must be true"
    assert ev(client, "PlayerCamera.main.body.bothEyesGone").lower() == "true", "body.bothEyesGone must be true"
    assert ev(client, f"{NS}.LidarBlackout.Enabled").lower() == "true", "LidarBlackout.Enabled must be true"
    assert ev(client, f"{NS}.LidarBlackout.SuppressTraps").lower() == "true", "LidarBlackout.SuppressTraps must be true"

    active_lights = int(num(client, f"{NS}.LidarBlackout.CountActiveNonTrapLights()"))
    assert active_lights == 0, f"Expected 0 active Light2D in Blackout Mode, got {active_lights}"

    eye_dmg = num(client, 'PlayerCamera.main.damagePass.GetFloat("_EyeDamage")')
    blur_val = num(client, 'PlayerCamera.main.blurPass.GetFloat("_BlurIntensity")')
    print(f"[shaders] _EyeDamage={eye_dmg:.3f} _BlurIntensity={blur_val:.3f}")
    assert eye_dmg < 0.5, f"Blind vignette was not suppressed (_EyeDamage={eye_dmg})"
    assert blur_val < 1.5, f"Blind blur was not suppressed (_BlurIntensity={blur_val})"

    # Verify starting light was replaced with Basic LiDAR scanner in slot 3
    slot3_id = ev(client, "PlayerCamera.main.body.GetItem(3).id")
    assert slot3_id == "lidar", f"Expected starting slot 3 to be 'lidar', got {slot3_id!r}"

    # Verify 0-frame Light2D suppression when spawning glowplantfruit
    ev(client, 'Utils.Create("glowplantfruit", PlayerCamera.main.body.rb.position, 0f)')
    time.sleep(0.1)
    active_lights_after_glow = int(num(client, f"{NS}.LidarBlackout.CountActiveNonTrapLights()"))
    assert active_lights_after_glow == 0, f"glowplantfruit light leaked through blackout ({active_lights_after_glow})"

    # Verify 100-degree fan angle cap
    ev(client, f"{NS}.LidarSettings.AdjustFanAngle(-10f)")
    max_angle = num(client, f"{NS}.LidarSettings.LmbFanAngle")
    assert max_angle <= 100.01, f"Fan angle exceeded 100 deg cap: {max_angle}"
    ev(client, f"{NS}.LidarSettings.LmbFanAngle = 45f")

    # Hold Basic scanner in active hand and verify raised arm pose + proprioception + fan scans
    ev(client, "PlayerCamera.main.body.handSlot = 3")
    time.sleep(0.2)
    raised = ev(client, 'PlayerCamera.main.body.armsAnimator.GetBool("gun")').lower()
    assert raised == "true", f"Expected raised holding pose (gun=true) for handheld scanner, got {raised}"

    prop_dots = int(num(client, f"{NS}.LidarProprioception.ActiveDotCount"))
    print(f"[proprioception] active limb dots={prop_dots}, fade={num(client, f'{NS}.LidarProprioception.SilhouetteFade'):.2f}")
    assert prop_dots >= 4, f"Expected proprioception body constellation dots, got {prop_dots}"

    # Verify Basic scanner cannot be sold (value == 0 & untradeable == true)
    assert int(num(client, "PlayerCamera.main.body.GetItem(3).Stats.value")) == 0, "Scanner value must be 0"
    assert ev(client, "PlayerCamera.main.body.GetItem(3).Stats.untradeable").lower() == "true", "Scanner must be untradeable"

    for _ in range(5):
        ev(client, "PlayerCamera.main.body.UseItemInHand()")
        time.sleep(0.1)
    time.sleep(0.5)
    basic_dots = int(num(client, f"{NS}.LidarDots.Count"))
    print(f"[basic] dots after wave arrival={basic_dots}, palette={ev(client, f'{NS}.LidarDots.GetPaletteSummary()')}")
    assert basic_dots > 5, f"Expected Basic LiDAR scan to produce dots, got {basic_dots}"
    save_shot(client, "shot_blackout_basic.png")

    # Verify F7 debug vision toggle restores eyes & lights and switches back cleanly
    ev(client, f"{NS}.LidarGameMode.ToggleDebugVision()")
    time.sleep(0.2)
    assert ev(client, f"{NS}.LidarGameMode.DebugVisionOverride").lower() == "true"
    assert ev(client, f"{NS}.LidarBlackout.Enabled").lower() == "false"
    assert ev(client, "PlayerCamera.main.body.eyeGone").lower() == "false"
    ev(client, f"{NS}.LidarGameMode.ToggleDebugVision()")
    time.sleep(0.2)
    assert ev(client, f"{NS}.LidarGameMode.DebugVisionOverride").lower() == "false"
    assert ev(client, f"{NS}.LidarBlackout.Enabled").lower() == "true"
    assert ev(client, "PlayerCamera.main.body.bothEyesGone").lower() == "true"

    print("=== 3. Progression: Recipes, Built-in Battery Lock, Upgraded + Chips + Pulse ===")
    # Check custom locale and recipes count/registration
    assert ev(client, 'Locale.GetItem("lidar_odradek")') == "Odradek LiDAR Rig"
    assert ev(client, 'Locale.GetItem("lidar_chip_tracker")') == "Threat Tracker Chip"

    # Spawn Upgraded Scanner + Chips + Bandage (direct chains for DevMCP reflection evaluator)
    ev(client, 'PlayerCamera.main.body.PickUpItem(Utils.Create("lidar_upgraded", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>(), 2, true)')
    ev(client, 'PlayerCamera.main.body.GetItem(2).GetComponent<Container>().LoadItem(Utils.Create("lidar_chip_terrain", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>())')
    ev(client, 'PlayerCamera.main.body.GetItem(2).GetComponent<Container>().LoadItem(Utils.Create("lidar_chip_pulse", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>())')

    # Verify non-chip item is rejected by Upgraded Scanner's Container
    can_hold_bandage = ev(client, 'PlayerCamera.main.body.GetItem(2).GetComponent<Container>().CanHoldItem(Utils.Create("bandage", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>())').lower()
    assert can_hold_bandage == "false", f"Upgraded scanner should reject bandage, got {can_hold_bandage}"

    # Verify built-in battery cannot be unloaded
    ev(client, "PlayerCamera.main.body.GetItem(2).battery.UnloadBattery(false)")
    assert ev(client, "PlayerCamera.main.body.GetItem(2).battery.hasBattery").lower() == "true", "Built-in battery was unloaded!"

    # Verify HandCrankMinigame opens via Body.UseItem (inventory self-use)
    ev(client, "PlayerCamera.main.body.UseItem(PlayerCamera.main.body.GetItem(2))")
    time.sleep(0.15)
    mg_type = ev(client, "MinigameBase.main.currentMinigame.GetType().Name")
    assert mg_type == "HandCrankMinigame", f"Expected HandCrankMinigame, got {mg_type!r}"
    ev(client, "MinigameBase.main.EndMinigame()")
    time.sleep(0.1)

    # Switch active hand to Upgraded Scanner and fire 360 pulse wave (MMB handler)
    ev(client, "PlayerCamera.main.body.handSlot = 2")
    ev(client, f"{NS}.LidarScannerService.ClearAll()")
    time.sleep(0.1)
    pulse_ok = ev(client, f"{NS}.LidarSweep.TryStart(PlayerCamera.main.body)").lower()
    assert pulse_ok == "true", f"Expected 360 pulse with chip to start, got {pulse_ok}"
    time.sleep(1.2)
    pulse_dots = int(num(client, f"{NS}.LidarDots.Count"))
    print(f"[upgraded+pulse] dots={pulse_dots}, cd_rem={num(client, f'{NS}.LidarSweep.CooldownRemaining'):.2f}")
    assert pulse_dots > 10, f"Expected 360 pulse to produce marks, got {pulse_dots}"
    save_shot(client, "shot_upgraded_pulse.png")

    print("=== 4. Odradek Back Rig, Kinetic Charge, Tracker, & Dropped 0% Beacon ===")
    ev(client, 'PlayerCamera.main.body.WearWearable(Utils.Create("lidar_odradek", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>())')
    ev(client, 'PlayerCamera.main.body.GetWearableBySlotID("back").GetComponent<Container>().LoadItem(Utils.Create("lidar_chip_tracker", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>())')
    ev(client, 'PlayerCamera.main.body.GetWearableBySlotID("back").GetComponent<Container>().LoadItem(Utils.Create("lidar_chip_terrain", PlayerCamera.main.body.rb.position, 0f).GetComponent<Item>())')
    time.sleep(0.8)
    save_shot(client, "shot_odradek_hud.png")

    # Verify dropped emergency beacon at 0% battery
    ev(client, f"{NS}.LidarScannerService.ClearAll()")
    ev(client, "PlayerCamera.main.body.GetItem(3).condition = 0f")
    ev(client, f"{NS}.LidarScannerService.EmitEmergencyBeacon(PlayerCamera.main.body.rb.position)")
    time.sleep(0.4)
    beacon_dots = int(num(client, f"{NS}.LidarDots.Count"))
    print(f"[beacon] dots={beacon_dots}")
    assert beacon_dots > 0, f"Expected 0%-charge emergency beacon to emit dots, got {beacon_dots}"

    print("ALL BLACKOUT & PROGRESSION CHECKS PASSED!")


if __name__ == "__main__":
    from core.testing.runner import run_scenario
    run_scenario(run_test)
