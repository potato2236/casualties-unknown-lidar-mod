#!/usr/bin/env python3
r"""
Basic smoke scenario for CasualtiesUnknown (MyCoolMod69).

Important:
- A smoke run checks ONLY DevMCP availability and scene loading, but does NOT prove
  the mod mechanics work. For real tests use explicit `assert`s
  and check logs via `--check-log` (any `ERR:` and Exception must fail the test).
- For changes to camera, rendering, shaders, vignette, lighting, UI overlays and chunk
  visibility pass `--screenshot tests/shot.png` (or call `client.take_screenshot(...)`)
  and always open the saved PNG for visual assessment; without viewing the PNG
  the final status must honestly state "not visually verified".

Run:
  .\palim.cmd test --launch --kill-existing --script tests/test_smoke_example.py --screenshot tests/shot.png --check-log
"""

from __future__ import annotations

from core.testing.mcp_client import DevMcpClient


def run_test(client: DevMcpClient) -> None:
    """Checks that the game is running and DevMCP responds to basic requests."""
    game_info = client.get_game_info()
    scene_info = client.call_tool("unity_get_scene_info")
    assert isinstance(game_info, dict) and game_info, "unity_get_game_info returned empty payload"
    assert scene_info, "unity_get_scene_info returned empty payload"
    print(f"[smoke] Game: {game_info}")
    print(f"[smoke] Scene: {scene_info}")
    # For render/camera tests uncomment or pass --screenshot to palim-unity test:
    # client.take_screenshot(save_local_path="tests/shot.png")
