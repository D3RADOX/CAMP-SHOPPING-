using UnityEngine;

namespace VegasPinball
{
    public static class AutoInitializeGame
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateGameRoot()
        {
            if (Object.FindObjectOfType<PinballBootstrap>() != null)
                return;

            var root = new GameObject("VegasPinball_Root");
            root.AddComponent<PinballBootstrap>();
        }
    }
}
