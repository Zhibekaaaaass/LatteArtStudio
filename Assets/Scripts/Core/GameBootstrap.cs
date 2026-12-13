using UnityEngine;

namespace LatteArt
{
    /// <summary>Starts the whole game in ANY scene (even an empty one). No manual scene setup needed.</summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var go = new GameObject("LatteArtStudio");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<GameController>();
        }
    }
}
