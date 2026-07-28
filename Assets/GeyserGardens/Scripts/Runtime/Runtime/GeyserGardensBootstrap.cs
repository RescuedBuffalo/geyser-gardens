using UnityEngine;
using UnityEngine.SceneManagement;

namespace GeyserGardens.Runtime
{
    public static class GeyserGardensBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneBootstrap()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateBisonBasin()
        {
            if (Object.FindAnyObjectByType<ParkWorld>() != null)
            {
                return;
            }

            GameObject root = new GameObject("Geyser Gardens - Bison Basin");
            root.AddComponent<ParkWorld>();
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CreateBisonBasin();
        }
    }
}
