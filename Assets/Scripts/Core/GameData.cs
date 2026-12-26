using System;
using System.IO;
using UnityEngine;

namespace GoneFishing
{
    public enum GameMode { Fishing, BossFight, Victory, Defeat }
    public enum FishingStage { Ready, Waiting, Bite, Reeling }
    public enum FishRarity { Common, Uncommon, Rare, Legendary }

    [Serializable]
    public class FishDefinition
    {
        public string name;
        public FishRarity rarity;
        public int sellValue;
        public float weight;
        public bool isBoss;
        public int bossHealth;
        public int bossReward;
        public Color color;

        public FishDefinition(string name, FishRarity rarity, int value, float weight, Color color,
            bool boss = false, int health = 0, int reward = 0)
        {
            this.name = name; this.rarity = rarity; sellValue = value; this.weight = weight;
            this.color = color; isBoss = boss; bossHealth = health; bossReward = reward;
        }
    }

    [Serializable]
    public sealed class ProgressData
    {
        public int coins;
        public int ordinaryCatches;
        public int bossWins;
        public int blasterLevel = 1;
        public string[] journal = Array.Empty<string>();

        public int UpgradeCost => blasterLevel * 50;
        public int Damage => 22 + (blasterLevel - 1) * 7;

        public void Record(string fish)
        {
            if (journal == null) journal = Array.Empty<string>();
            if (Array.IndexOf(journal, fish) >= 0) return;
            Array.Resize(ref journal, journal.Length + 1);
            journal[journal.Length - 1] = fish;
        }
    }

    public static class ProgressStore
    {
        static string FilePath => Path.Combine(Application.persistentDataPath, "gone-fishing-save-v1.json");

        public static ProgressData Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var value = JsonUtility.FromJson<ProgressData>(File.ReadAllText(FilePath));
                    if (value != null)
                    {
                        value.blasterLevel = Mathf.Clamp(value.blasterLevel, 1, 10);
                        value.coins = Mathf.Max(0, value.coins);
                        value.ordinaryCatches = Mathf.Max(0, value.ordinaryCatches);
                        value.bossWins = Mathf.Max(0, value.bossWins);
                        if (value.journal == null) value.journal = Array.Empty<string>();
                        return value;
                    }
                }
            }
            catch (Exception e) { Debug.LogWarning("Save could not load: " + e.Message); }
            return new ProgressData();
        }

        public static void Save(ProgressData value)
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(FilePath + ".tmp", JsonUtility.ToJson(value, true));
                if (File.Exists(FilePath)) File.Delete(FilePath);
                File.Move(FilePath + ".tmp", FilePath);
            }
            catch (Exception e) { Debug.LogWarning("Save could not write: " + e.Message); }
        }
    }
}
