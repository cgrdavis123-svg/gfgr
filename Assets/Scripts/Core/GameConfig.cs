using UnityEngine;

namespace GoneFishing
{
    [CreateAssetMenu(menuName = "Gone Fishing/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        public FishDefinition[] fish;
        [Min(1)] public int tutorialOrdinaryCatches = 2;
        [Header("Optional partner-supplied assets")]
        public GameObject bossPrefab;
        public GameObject fishingRodPrefab;
        public GameObject blasterPrefab;
        public AudioClip fishingAmbience;
        public AudioClip bossMusic;
        public AudioClip biteSound;
        public AudioClip catchSound;
        public AudioClip fireSound;
        public AudioClip hitSound;
        public AudioClip warningSound;
        public AudioClip victorySound;

        public static GameConfig CreateDefaults()
        {
            var config = CreateInstance<GameConfig>();
            config.fish = new[]
            {
                new FishDefinition("Pocket Perch", FishRarity.Common, 15, 50, new Color(0.65f, .78f, .47f)),
                new FishDefinition("Sunset Minnow", FishRarity.Common, 20, 27, new Color(1f, .63f, .24f)),
                new FishDefinition("Moonfin", FishRarity.Uncommon, 35, 15, new Color(.49f, .78f, .92f)),
                new FishDefinition("Goldfred, Devourer of Ponds", FishRarity.Rare, 0, 7,
                    new Color(1f, .48f, .08f), true, 660, 125),
                new FishDefinition("The Old King of the Deep", FishRarity.Legendary, 0, 1,
                    new Color(.55f, .25f, .8f), true, 980, 240)
            };
            return config;
        }

        public FishDefinition Roll(int ordinaryCatches, int victories)
        {
            if (fish == null || fish.Length == 0) fish = CreateDefaults().fish;
            // Deliberate first encounter: exactly two ordinary catches, then Goldfred.
            if (victories == 0 && ordinaryCatches >= tutorialOrdinaryCatches)
            {
                foreach (var item in fish) if (item != null && item.isBoss) return item;
            }
            bool allowBoss = ordinaryCatches >= tutorialOrdinaryCatches;
            float total = 0;
            foreach (var item in fish)
                if (item != null && (allowBoss || !item.isBoss)) total += Mathf.Max(0, item.weight);
            float roll = UnityEngine.Random.Range(0f, total);
            foreach (var item in fish)
            {
                if (item == null || (!allowBoss && item.isBoss)) continue;
                roll -= Mathf.Max(0, item.weight);
                if (roll <= 0 && item.weight > 0) return item;
            }
            foreach (var item in fish) if (item != null && !item.isBoss) return item;
            return CreateDefaults().fish[0];
        }
    }

}
