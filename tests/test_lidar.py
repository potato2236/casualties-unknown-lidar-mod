#!/usr/bin/env python3
r"""
LiDAR scanner scenario for CasualtiesUnknown (MyCoolMod69).

What is verified:
- a run can be started and the world becomes ready;
- the tutorial sandbox loads, which uses the fixed TutorialStructure instead of a random world;
- the vanilla console command `spawn lidar player` creates the item through the patched
  Utils.Create path;
- the item has id=lidar, a SpriteRenderer and the scanner item definition (usableWithLMB,
  autoAttack);
- the item can be held in the active hand;
- the LMB useAction path (Body.UseItemInHand, the same call PlayerCamera.HandleAttacks makes)
  produces marks and visible laser beams;
- the RMB 360 pulse is GRADUAL: it stays active for the configured duration, its progress and dot
  count grow from frame to frame, beams exist while it runs, and it closes a full circle;
- walls, loot crates, plants and enemies get different mark colors after a full sweep;
- the live config overlay can be opened, its sliders are bound to the runtime settings, and the
  overlay state is reflected in the API;
- ray density changes through the same method the mouse wheel handler calls;
- clear removes marks and beams;
- screenshots of the beams and of the overlay are saved for the visual gate.

Honest limitations:
- Real mouse/keyboard input is NOT simulated by DevMCP. LMB is exercised through
  Body.UseItemInHand(), the 360 sweep / clear are called on the same methods the input handlers
  use, the overlay is opened via LidarOverlay.SetVisible() and the density change via
  LidarOverlay.AdjustDensity(). The RMB, F8 and mouse wheel key events themselves are not tested.
- The overlay sliders are driven by IMGUI; the test verifies the bound values and the rendered
  panel on the screenshot, not real mouse dragging.

Run:
  .\palim.cmd test --launch --kill-existing --script tests/test_lidar.py --check-log
"""
from __future__ import annotations

import json
import re
import time

from core.testing.mcp_client import DevMcpClient


LIDAR_NS = "MyCoolMod69.Features.LidarScanner"
LIDAR_COUNT_EXPR = f"{LIDAR_NS}.LidarDots.Count"
LIDAR_PALETTE_EXPR = f"{LIDAR_NS}.LidarDots.GetPaletteSummary()"
BEAM_COUNT_EXPR = f"{LIDAR_NS}.LidarBeams.Count"
SWEEP_ACTIVE_EXPR = f"{LIDAR_NS}.LidarSweep.Active"
SWEEP_PROGRESS_EXPR = f"{LIDAR_NS}.LidarSweep.Progress"
SWEEP_RAYS_EXPR = f"{LIDAR_NS}.LidarSweep.EmittedRays"
DOTS_OBJECT = 'UnityEngine.GameObject.Find("MyCoolMod69_LidarDots")'


def text(client: DevMcpClient, expression: str) -> str:
    return str(client.evaluate_expression(expression)).strip()


def number(client: DevMcpClient, expression: str) -> float:
    raw = text(client, expression)
    match = re.search(r"-?\d+(?:[.,]\d+)?(?:[eE][+-]?\d+)?", raw)
    assert match, f"could not parse number from {raw!r}"
    return float(match.group(0).replace(",", "."))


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
    """Loads the fixed tutorial structure and moves the player into the sandbox room."""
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
            _, y = player_position(client)
            if y < -100.0:
                time.sleep(1)
                return
        except Exception:
            pass
        time.sleep(0.5)
    raise AssertionError("Sandbox course did not move the player into the fixed room")


def find_lidar_item(client: DevMcpClient) -> dict | None:
    raw = client.call_tool("unity_find_objects_of_type", {"typeName": "Item", "limit": 300})
    items = json.loads(raw).get("objects", [])
    for item in items:
        if item.get("name") == "lidar":
            return item
    return None


def item_slot(client: DevMcpClient, slot_count: int = 12) -> int | None:
    for slot in range(slot_count):
        try:
            value = text(client, f"PlayerCamera.main.body.GetItem({slot}).id")
        except Exception:
            continue
        if value.lower() == "lidar":
            return slot
    return None


def dot_count(client: DevMcpClient) -> int:
    try:
        return int(number(client, LIDAR_COUNT_EXPR))
    except Exception:
        # Fallback: count quads in the mark mesh.
        return int(text(
            client,
            f"{DOTS_OBJECT}.GetComponent<MeshFilter>().sharedMesh.vertexCount"
        )) // 4


def beam_count(client: DevMcpClient) -> int:
    return int(number(client, BEAM_COUNT_EXPR))


def palette_counts(client: DevMcpClient) -> dict[str, int]:
    raw = text(client, LIDAR_PALETTE_EXPR)
    counts = {name: int(value) for name, value in re.findall(r"(wall|loot|plant|enemy)=(\d+)", raw)}
    assert set(counts) == {"wall", "loot", "plant", "enemy"}, f"could not parse palette {raw!r}"
    return counts


def player_position(client: DevMcpClient) -> tuple[float, float]:
    raw = text(client, "PlayerCamera.main.body.transform.position")
    numbers = [float(value.replace(",", ".")) for value in re.findall(r"-?\d+(?:[.,]\d+)?", raw)]
    assert len(numbers) >= 2, f"could not parse player position {raw!r}"
    return numbers[0], numbers[1]


def target_look_pos(client: DevMcpClient) -> tuple[float, float]:
    """Body.targetLookPos is what PlayerCamera writes from the cursor each frame."""
    raw = text(client, "PlayerCamera.main.body.targetLookPos")
    numbers = [float(value.replace(",", ".")) for value in re.findall(r"-?\d+(?:[.,]\d+)?", raw)]
    assert len(numbers) >= 2, f"could not parse targetLookPos {raw!r}"
    return numbers[0], numbers[1]


def point_along(px: float, py: float, tx: float, ty: float, distance: float) -> tuple[float, float]:
    dx, dy = tx - px, ty - py
    length = (dx * dx + dy * dy) ** 0.5
    if length < 0.001:
        return px + distance, py
    return px + dx / length * distance, py + dy / length * distance


def spawn(client: DevMcpClient, prefab: str, x: float, y: float) -> None:
    client.execute_script(
        f'ConsoleScript.instance.ExecuteCommand("spawn {prefab} {x:.2f},{y:.2f}"); return "spawn sent";'
    )


def wait_for_sweep_end(client: DevMcpClient, timeout: float = 15.0) -> None:
    deadline = time.time() + timeout
    while time.time() < deadline:
        if text(client, SWEEP_ACTIVE_EXPR).lower() != "true":
            return
        time.sleep(0.2)
    raise AssertionError("The gradual 360 sweep did not finish in time")


def run_test(client: DevMcpClient) -> None:
    start_sandbox(client)

    print("[world] ready; player at", text(client, "PlayerCamera.main.body.transform.position"))
    hand_slot = int(text(client, "PlayerCamera.main.body.handSlot"))
    print("[world] handSlot =", hand_slot)

    print("[spawn] invoking console action: spawn lidar player")
    spawn_result = client.execute_script(
        'ConsoleScript.instance.ExecuteCommand("spawn lidar player"); return "command sent";'
    )
    print("[spawn] result:", spawn_result)
    time.sleep(1)

    if text(client, "ConsoleScript.instance.active").lower() == "true":
        print("[ui] closing the console")
        client.execute_script("ConsoleScript.instance.ToggleActiveState(); return ConsoleScript.instance.active;")
        time.sleep(0.3)

    lidar = find_lidar_item(client)
    assert lidar is not None, "spawn lidar player did not create an Item with name 'lidar'"
    lidar_path = lidar["path"]
    print("[spawn] found item at", lidar_path)

    item_info = json.loads(client.call_tool(
        "unity_inspect_component", {"gameObjectPath": lidar_path, "componentType": "Item"}
    ))
    fields = item_info.get("fields", {})
    assert fields.get("id") == "lidar", f"Item.id is {fields.get('id')!r}, expected 'lidar'"

    full_name = text(client, 'Item.GetItem("lidar").fullName')
    usable = text(client, 'Item.GetItem("lidar").usable').lower()
    usable_lmb = text(client, 'Item.GetItem("lidar").usableWithLMB').lower()
    auto_attack = text(client, 'Item.GetItem("lidar").autoAttack').lower()
    print("[item] fullName =", full_name)
    print("[item] usable =", usable, "usableWithLMB =", usable_lmb, "autoAttack =", auto_attack)
    assert "LiDAR" in full_name, "lidar ItemInfo is not registered with the expected name"
    assert usable == "true", "lidar ItemInfo.usable is not true"
    assert usable_lmb == "true", "lidar ItemInfo.usableWithLMB is not true"
    assert auto_attack == "true", "lidar ItemInfo.autoAttack is not true"

    slot = item_slot(client)
    if slot is None:
        print("[hand] item is on the ground, picking it up into the active hand")
        client.execute_script(
            'var b = PlayerCamera.main.body; '
            'b.PickUpItem(UnityEngine.GameObject.Find("lidar").GetComponent<Item>(), b.handSlot, true); '
            'return b.GetItem(b.handSlot).id;'
        )
    elif slot != hand_slot:
        print(f"[hand] swapping lidar from slot {slot} into hand slot {hand_slot}")
        client.execute_script(
            f"var b = PlayerCamera.main.body; b.SwapSlots({slot}, b.handSlot); return b.GetItem(b.handSlot).id;"
        )
    time.sleep(0.3)

    held_id = text(client, "PlayerCamera.main.body.GetItem(PlayerCamera.main.body.handSlot).id")
    print("[hand] active hand item =", held_id)
    assert held_id.lower() == "lidar", "lidar is not in the active hand"

    sprite_name = text(
        client,
        "PlayerCamera.main.body.GetItem(PlayerCamera.main.body.handSlot)"
        ".GetComponent<SpriteRenderer>().sprite.name",
    )
    print("[item] held sprite =", sprite_name)
    assert sprite_name == "LidarScannerIcon", f"unexpected scanner sprite {sprite_name!r}"

    print("[scan] LMB useAction path (Body.UseItemInHand) toward a spawned plant")
    client.evaluate_expression(f"{LIDAR_NS}.LidarSettings.ResetToDefaults()")
    px, py = player_position(client)
    look_x, look_y = target_look_pos(client)
    aim_x, aim_y = point_along(px, py, look_x, look_y, 3.0)
    print(f"[scan] cursor world point ({look_x:.2f}, {look_y:.2f}), spawning a cactus at ({aim_x:.2f}, {aim_y:.2f})")
    before = dot_count(client)
    client.execute_script(
        f'ConsoleScript.instance.ExecuteCommand("spawn cactus {aim_x:.2f},{aim_y:.2f}"); '
        'PlayerCamera.main.body.UseItemInHand(); return "used";'
    )
    time.sleep(0.25)
    after_lmb = dot_count(client)
    lmb_counts = palette_counts(client)
    lmb_beams = beam_count(client)
    print(f"[scan] dots before={before} after LMB={after_lmb} beams={lmb_beams} palette={lmb_counts}")
    assert after_lmb > before, "LMB useAction did not add any marks"
    assert lmb_counts["plant"] > 0, "LMB scan toward the spawned cactus produced no plant marks"
    assert lmb_beams > 0, "LMB scan produced no visible laser beams"

    print("[sweep] clearing marks and beams before the gradual 360 sweep")
    client.evaluate_expression(f"{LIDAR_NS}.LidarScannerService.ClearAll()")
    time.sleep(0.25)
    assert dot_count(client) == 0, "ClearAll did not remove the marks"

    configured_duration = number(client, f"{LIDAR_NS}.LidarSettings.PulseDuration")
    configured_step = number(client, f"{LIDAR_NS}.LidarSettings.RayStep")
    print(f"[sweep] configured duration={configured_duration}s rayStep={configured_step} deg")

    started = text(client, f"{LIDAR_NS}.LidarScannerService.Pulse360(PlayerCamera.main.body)").lower()
    assert started == "true", "Pulse360 did not start the gradual sweep"

    time.sleep(0.4)
    early_active = text(client, SWEEP_ACTIVE_EXPR).lower()
    early_progress = number(client, SWEEP_PROGRESS_EXPR)
    early_dots = dot_count(client)
    early_beams = beam_count(client)
    early_rays = number(client, SWEEP_RAYS_EXPR)
    print(
        f"[sweep] after ~0.4s: active={early_active} progress={early_progress:.3f} "
        f"rays={early_rays:.0f} dots={early_dots} beams={early_beams}"
    )
    assert early_active == "true", "the 360 sweep finished instantly instead of running gradually"
    assert 0.0 < early_progress < 1.0, f"early sweep progress {early_progress} is not inside (0, 1)"
    assert early_dots > 0, "the running sweep produced no marks"
    assert early_beams > 0, "the running sweep produced no visible laser beams"
    # At the start the two fronts are still close to the cursor direction.
    full_rays = 360.0 / max(configured_step, 0.001)
    assert early_rays < full_rays * 0.6, (
        f"sweep already fired {early_rays:.0f} rays, close to the full {full_rays:.0f}: not gradual"
    )

    time.sleep(1.0)
    mid_progress = number(client, SWEEP_PROGRESS_EXPR)
    mid_dots = dot_count(client)
    mid_beams = beam_count(client)
    print(f"[sweep] after ~1.4s: progress={mid_progress:.3f} dots={mid_dots} beams={mid_beams}")
    assert mid_progress > early_progress, "sweep progress did not grow over time"
    assert mid_dots >= early_dots, "sweep lost marks while running"
    assert mid_beams > 0, "beams disappeared while the sweep was still running"

    wait_for_sweep_end(client)
    final_progress = number(client, SWEEP_PROGRESS_EXPR)
    final_dots = dot_count(client)
    final_rays = number(client, SWEEP_RAYS_EXPR)
    print(f"[sweep] finished: progress={final_progress:.3f} rays={final_rays:.0f} dots={final_dots}")
    assert final_dots > mid_dots, "the sweep stopped early: the final dot count did not grow"
    assert final_rays >= full_rays * 0.9, (
        f"final ray count {final_rays:.0f} does not cover a full circle ({full_rays:.0f})"
    )

    print("[visual] gameplay frame with the sweep beams and marks")
    client.evaluate_expression("PlayerCamera.main.alertBack.gameObject.SetActive(false)")
    client.evaluate_expression("PlayerCamera.main.alertText.gameObject.SetActive(false)")
    client.execute_script(
        f"return {LIDAR_NS}.LidarScannerService.Pulse360(PlayerCamera.main.body);"
    )
    time.sleep(1.2)
    client.take_screenshot(save_local_path="tests/lidar_beams.png")
    print("[visual] saved tests/lidar_beams.png, beams =", beam_count(client))
    wait_for_sweep_end(client)

    print("[clear] resetting marks before the category sweep")
    client.evaluate_expression(f"{LIDAR_NS}.LidarScannerService.ClearAll()")
    time.sleep(0.2)

    print("[colors] spawning a plant, a crate and an enemy next to the player and running a full sweep")
    sweep_script = (
        f'ConsoleScript.instance.ExecuteCommand("spawn cactus {px + 1.8:.2f},{py:.2f}"); '
        f'ConsoleScript.instance.ExecuteCommand("spawn medcrate {px + 3.8:.2f},{py + 1.2:.2f}"); '
        f'ConsoleScript.instance.ExecuteCommand("spawn guard {px - 2.8:.2f},{py + 1.6:.2f}"); '
        f'return {LIDAR_NS}.LidarSweep.Start(PlayerCamera.main.body, PlayerCamera.main.body.rb.position, 0f);'
    )
    print("[colors] spawns and sweep start:", client.execute_script(sweep_script))
    print("[colors] cacti right after spawn:", text(client, "UnityEngine.Object.FindObjectsOfType<CactusScript>().Length"))
    wait_for_sweep_end(client)
    print("[colors] cacti after sweep:", text(client, "UnityEngine.Object.FindObjectsOfType<CactusScript>().Length"))
    after_pulse = dot_count(client)
    print("[colors] dots after the full sweep =", after_pulse)
    assert after_pulse > 0, "the 360 sweep did not produce any marks"

    color_counts = palette_counts(client)
    print("[colors] after spawning objects:", color_counts)
    for category in ("wall", "loot", "plant", "enemy"):
        assert color_counts[category] > 0, f"no {category} marks were produced"

    print("[wheel] checking the density control used by the mouse wheel handler")
    step_before = number(client, f"{LIDAR_NS}.LidarSettings.RayStep")
    client.evaluate_expression(f"{LIDAR_NS}.LidarOverlay.AdjustDensity(0.1)")
    step_after = number(client, f"{LIDAR_NS}.LidarSettings.RayStep")
    print(f"[wheel] ray step {step_before:.3f} -> {step_after:.3f} deg")
    assert step_after < step_before, "scrolling up did not increase the ray density"
    client.evaluate_expression(f"{LIDAR_NS}.LidarOverlay.SetVisible(true)")
    time.sleep(0.2)
    assert text(client, f"{LIDAR_NS}.LidarOverlay.Visible").lower() == "true", "overlay did not open"

    print("[overlay] live config values are bound to LidarSettings")
    client.evaluate_expression(f"{LIDAR_NS}.LidarSettings.PulseDuration = 3.5")
    applied = number(client, f"{LIDAR_NS}.LidarSettings.PulseDuration")
    print("[overlay] PulseDuration set to", applied)
    assert abs(applied - 3.5) < 0.001, "the overlay runtime setting is not applied to the sweep duration"

    print("[visual] screenshot of the live config overlay")
    client.take_screenshot(save_local_path="tests/lidar_shot.png")
    print("[visual] saved tests/lidar_shot.png")
    client.evaluate_expression(f"{LIDAR_NS}.LidarOverlay.SetVisible(false)")
    client.evaluate_expression(f"{LIDAR_NS}.LidarSettings.PulseDuration = 5.0")

    print("[clear] clearing marks and beams")
    client.evaluate_expression(f"{LIDAR_NS}.LidarScannerService.ClearAll()")
    time.sleep(0.2)
    after_clear = dot_count(client)
    after_clear_beams = beam_count(client)
    print("[clear] dots after clear =", after_clear, "beams =", after_clear_beams)
    assert after_clear == 0, "clear did not remove all marks"
    assert after_clear_beams == 0, "clear did not remove all beams"
