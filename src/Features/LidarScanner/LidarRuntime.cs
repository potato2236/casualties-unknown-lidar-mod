using UnityEngine;
using UnityEngine.SceneManagement;

namespace CU_LiDAR_Blackout.Features.LidarScanner
{
    /// <summary>
    /// Persistent helper that advances the gradual sweep, handles the F7 debug blackout/vision
    /// toggle, and drops all marks, beams, wave queue entries, and running sweeps when the scene
    /// or world layer changes.
    /// </summary>
    public static class LidarRuntime
    {
        private static LidarRuntimeBehaviour _instance;

        public static void Ensure()
        {
            LidarOverlay.Ensure();
            LidarProprioception.Ensure();

            if (_instance != null)
                return;

            var go = new GameObject("CU_LiDAR_Blackout_LidarRuntime");
            Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            _instance = go.AddComponent<LidarRuntimeBehaviour>();
        }
    }

    internal sealed class LidarRuntimeBehaviour : MonoBehaviour
    {
        private int _sceneHandle = int.MinValue;
        private int _biome = int.MinValue;
        private WorldGeneration _world;
        private bool _wasGenerating;

        private void Update()
        {
            if (Input.GetKeyDown(LidarSettings.DebugBlackoutKey))
                LidarGameMode.ToggleDebugVision();

            LidarSweep.Tick(Time.deltaTime);
            LidarWaveQueue.Tick();
        }

        private void LateUpdate()
        {
            // Run after all game scripts to prevent them from overriding blackout
            LidarBlackout.Maintain();
            LidarProprioception.Tick();

            Scene scene = SceneManager.GetActiveScene();
            WorldGeneration world = WorldGeneration.world;
            int biome = world != null ? world.biomeDepth : int.MinValue;
            bool generating = world != null && world.generatingWorld;

            bool changed = scene.handle != _sceneHandle ||
                           biome != _biome ||
                           !ReferenceEquals(world, _world);
            bool startedGenerating = generating && !_wasGenerating;

            _sceneHandle = scene.handle;
            _biome = biome;
            _world = world;
            _wasGenerating = generating;

            if (changed || startedGenerating)
            {
                LidarWaveQueue.Clear();
                LidarScannerService.ClearAll();
            }
        }
    }
}
