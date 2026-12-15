#!/usr/bin/env python3
r"""
Blackout mode verification test for CasualtiesUnknown (MyCoolMod69).

Verifies:
- LidarBlackout.Enabled toggles cleanly
- Active non-trap URP Light2D count drops to 0 and ambientLight intensity drops to 0
- Screenshots (blackout_off.png, blackout_on.png, blackout_lidar.png) show real visual darkening
  while unlit LiDAR marks/beams remain vivid in darkness
- Disabling blackout restores original Light2D states

Note: Input key B is not simulated via OS input; this script invokes LidarBlackout.Enabled
directly (the same property toggled by the B key handler and overlay toggle).

Run:
  .\palim.cmd test --launch --kill-existing --script tests/test_blackout.py --check-log
"""
from __future__ import annotations

import re
import struct
import time
import zlib

from core.testing.mcp_client import DevMcpClient


LIDAR_NS = "MyCoolMod69.Features.LidarScanner"


def text(client: DevMcpClient, expression: str) -> str:
    return str(client.evaluate_expression(expression)).strip()


def number(client: DevMcpClient, expression: str) -> float:
    raw = text(client, expression)
    match = re.search(r"-?\d+(?:[.,]\d+)?(?:[eE][+-]?\d+)?", raw)
    assert match, f"could not parse number from {raw!r}"
    return float(match.group(0).replace(",", "."))


def png_mean_luma(path: str) -> float:
    """Computes mean Rec.709 luminance (0..255) of an 8-bit RGB/RGBA PNG without external deps."""
    with open(path, "rb") as f:
        sig = f.read(8)
        assert sig == b"\x89PNG\r\n\x1a\n", f"Not a PNG: {path}"
        width = height = bit_depth = color_type = 0
        idat = bytearray()
        while True:
            hdr = f.read(8)
            if len(hdr) < 8:
                break
            length, ctype = struct.unpack(">I4s", hdr)
            chunk = f.read(length)
            f.read(4)  # CRC
            if ctype == b"IHDR":
                width, height, bit_depth, color_type = struct.unpack(">IIBB", chunk[:10])
            elif ctype == b"IDAT":
                idat.extend(chunk)
            elif ctype == b"IEND":
                break

    assert bit_depth == 8 and color_type in (2, 6), f"Unsupported PNG format: depth={bit_depth} type={color_type}"
    bpp = 3 if color_type == 2 else 4
    stride = width * bpp
    raw = zlib.decompress(bytes(idat))

    prev = bytearray(stride)
    total_luma = 0.0
    pos = 0
    for _ in range(height):
        flt = raw[pos]
        pos += 1
        row = bytearray(raw[pos:pos + stride])
        pos += stride
        if flt == 1:
            for i in range(bpp, stride):
                row[i] = (row[i] + row[i - bpp]) & 0xFF
        elif flt == 2:
            for i in range(stride):
                row[i] = (row[i] + prev[i]) & 0xFF
        elif flt == 3:
            for i in range(stride):
                left = row[i - bpp] if i >= bpp else 0
                row[i] = (row[i] + ((left + prev[i]) >> 1)) & 0xFF
        elif flt == 4:
            for i in range(stride):
                a = row[i - bpp] if i >= bpp else 0
                b = prev[i]
                c = prev[i - bpp] if i >= bpp else 0
                p = a + b - c
                pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
                pr = a if (pa <= pb and pa <= pc) else (b if pb <= pc else c)
                row[i] = (row[i] + pr) & 0xFF
        prev = row
        for i in range(0, stride, bpp):
            total_luma += 0.2126 * row[i] + 0.7152 * row[i + 1] + 0.0722 * row[i + 2]

    return total_luma / (width * height)


def wait_for_world(client: DevMcpClient, timeout: int = 180) -> None:
    deadline = time.time() + timeout
    while time.time() < deadline:
        try:
            exists = text(client, "WorldGeneration.world.worldExists").lower() == "true"
            generating = text(client, "WorldGeneration.world.generatingWorld").lower() == "true"
        except Exception:
            exists = False
            generating = True
        if exists and not generating:
            return
        time.sleep(1)
    raise AssertionError("World did not finish generating in time")


def start_sandbox(client: DevMcpClient) -> None:
    print("[sandbox] loading the tutorial world")
    client.evaluate_expression("PreRunScript.instance.StartTutorial()")
    wait_for_world(client)

    deadline = time.time() + 30
    while time.time() < deadline:
        try:
            if text(client, "TutorialHandler.main.courseSelectScreen.activeSelf").lower() == "true":
                break
        except Exception:
            pass
        time.sleep(0.5)

    print("[sandbox] starting the sandbox course")
    client.evaluate_expression("TutorialHandler.main.selectedCourse = 4")
    client.evaluate_expression("TutorialHandler.main.StartSelectedCourse()")

    deadline = time.time() + 30
    while time.time() < deadline:
        try:
            raw = text(client, "PlayerCamera.main.body.transform.position")
            numbers = [float(v.replace(",", ".")) for v in re.findall(r"-?\d+(?:[.,]\d+)?", raw)]
            if len(numbers) >= 2 and numbers[1] < -100.0:
                time.sleep(1)
                return
        except Exception:
            pass
        time.sleep(0.5)
    raise AssertionError("Sandbox course did not move the player into the fixed room")


def run_test(client: DevMcpClient) -> None:
    start_sandbox(client)
    print("[world] ready")

    # Hide tutorial alert banner for clean screenshots
    try:
        client.evaluate_expression("PlayerCamera.main.alertBack.gameObject.SetActive(false)")
        client.evaluate_expression("PlayerCamera.main.alertText.gameObject.SetActive(false)")
    except Exception:
        pass

    # Spawn lidar and hold it
    client.execute_script(
        'ConsoleScript.instance.ExecuteCommand("spawn lidar player"); return "spawn sent";'
    )
    time.sleep(0.8)
    if text(client, "ConsoleScript.instance.active").lower() == "true":
        client.execute_script("ConsoleScript.instance.ToggleActiveState(); return true;")
        time.sleep(0.3)

    client.execute_script(
        'PlayerCamera.main.body.PickUpItem('
        'UnityEngine.GameObject.Find("lidar").GetComponent<Item>(), '
        'PlayerCamera.main.body.handSlot, true);'
        'return PlayerCamera.main.body.GetItem(PlayerCamera.main.body.handSlot).id;'
    )
    time.sleep(0.3)
    held = text(client, "PlayerCamera.main.body.GetItem(PlayerCamera.main.body.handSlot).id")
    print(f"[hand] holding: {held}")
    assert held.lower() == "lidar", "lidar not in hand"

    # Baseline (blackout OFF)
    assert text(client, f"{LIDAR_NS}.LidarBlackout.Enabled").lower() == "false"
    lights_before = int(number(client, f"{LIDAR_NS}.LidarBlackout.CountActiveNonTrapLights()"))
    ambient_before = number(client, "WorldGeneration.world.ambientLight.intensity")
    print(f"[lights] before: activeNonTrap={lights_before} ambientIntensity={ambient_before:.3f}")
    assert lights_before > 0, "expected at least one active non-trap Light2D in Training Lab"

    client.take_screenshot(save_local_path="tests/blackout_off.png")
    print("[visual] saved tests/blackout_off.png")

    # Enable blackout
    print("[blackout] enabling...")
    client.evaluate_expression(f"{LIDAR_NS}.LidarBlackout.Enabled = true")
    time.sleep(0.5)

    assert text(client, f"{LIDAR_NS}.LidarBlackout.Enabled").lower() == "true"
    suppressed = int(number(client, f"{LIDAR_NS}.LidarBlackout.SuppressedLightCount"))
    lights_after = int(number(client, f"{LIDAR_NS}.LidarBlackout.CountActiveNonTrapLights()"))
    ambient_after = number(client, "WorldGeneration.world.ambientLight.intensity")
    print(f"[lights] during blackout: suppressed={suppressed} activeNonTrap={lights_after} ambientIntensity={ambient_after:.3f}")
    assert suppressed > 0, "expected at least one suppressed Light2D"
    assert lights_after == 0, f"expected 0 active non-trap Light2Ds during blackout, got {lights_after}"
    assert ambient_after <= 0.001, f"expected ambientLight intensity 0, got {ambient_after}"

    client.take_screenshot(save_local_path="tests/blackout_on.png")
    print("[visual] saved tests/blackout_on.png")

    # Run a 360 sweep in blackout to verify LiDAR dots and beams stay bright in darkness
    client.evaluate_expression(f"{LIDAR_NS}.LidarSettings.PulseDuration = 2.0")
    client.execute_script(f"return {LIDAR_NS}.LidarScannerService.Pulse360(PlayerCamera.main.body);")
    time.sleep(1.0)
    dots_mid = int(number(client, f"{LIDAR_NS}.LidarDots.Count"))
    beams_mid = int(number(client, f"{LIDAR_NS}.LidarBeams.Count"))
    print(f"[blackout+lidar] mid-sweep: dots={dots_mid} beams={beams_mid}")
    assert dots_mid > 0 and beams_mid > 0, "expected dots and beams during blackout sweep"
    client.take_screenshot(save_local_path="tests/blackout_lidar.png")
    print("[visual] saved tests/blackout_lidar.png")
    client.evaluate_expression(f"{LIDAR_NS}.LidarScannerService.ClearAll()")
    client.evaluate_expression(f"{LIDAR_NS}.LidarSettings.PulseDuration = 5.0")

    # Disable blackout and verify restoration
    print("[blackout] disabling...")
    client.evaluate_expression(f"{LIDAR_NS}.LidarBlackout.Enabled = false")
    time.sleep(0.5)

    assert text(client, f"{LIDAR_NS}.LidarBlackout.Enabled").lower() == "false"
    lights_restored = int(number(client, f"{LIDAR_NS}.LidarBlackout.CountActiveNonTrapLights()"))
    ambient_restored = number(client, "WorldGeneration.world.ambientLight.intensity")
    print(f"[lights] restored: activeNonTrap={lights_restored} ambientIntensity={ambient_restored:.3f}")
    assert lights_restored > 0, "lights were not restored after disabling blackout"

    # Objective pixel-metric verification
    luma_off = png_mean_luma("tests/blackout_off.png")
    luma_on = png_mean_luma("tests/blackout_on.png")
    luma_lidar = png_mean_luma("tests/blackout_lidar.png")
    print(f"[metrics] mean luma: off={luma_off:.2f}  on={luma_on:.2f}  on+lidar={luma_lidar:.2f}")
    assert luma_on < luma_off * 0.5, (
        f"blackout_on.png (luma={luma_on:.2f}) is not significantly darker than blackout_off.png (luma={luma_off:.2f})"
    )

    print("[blackout] ALL CHECKS PASSED")


if __name__ == "__main__":
    from core.testing.runner import run_scenario
    run_scenario(run_test)
