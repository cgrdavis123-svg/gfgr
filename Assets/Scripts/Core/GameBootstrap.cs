using UnityEngine;

namespace GoneFishing
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        void Awake()
        {
            if (FindAnyObjectByType<GameDirector>() != null) return;
            var root = new GameObject("Gone Fishing • Game");
            root.AddComponent<GameDirector>().Initialize(config != null ? config : GameConfig.CreateDefaults());
        }
    }
}
