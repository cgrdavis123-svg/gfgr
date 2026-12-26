using UnityEngine;

namespace GoneFishing
{
    public sealed class GameDirector : MonoBehaviour
    {
        public GameMode Mode { get; private set; } = GameMode.Fishing;
        public GameConfig Config { get; private set; }
        public ProgressData Progress { get; private set; }
        public PlayerController Player { get; private set; }
        public FishingController Fishing { get; private set; }
        public BossController Boss { get; private set; }
        public bool Paused { get; private set; }
        public bool JournalOpen { get; private set; }
        public string Notice { get; private set; } = "";
        public string ResultTitle { get; private set; } = "";
        public string ResultText { get; private set; } = "";
        float noticeUntil;
        AudioSource ambience, sound;
        FishDefinition currentBoss;

        public void Initialize(GameConfig config)
        {
            Config = config;
            Progress = ProgressStore.Load();
            WorldBuilder.Build(transform);
            var actor = new GameObject("Player");
            actor.transform.SetParent(transform);
            actor.transform.position = new Vector3(0, .05f, 6);
            Player = actor.AddComponent<PlayerController>();
            Player.Initialize(this);
            Fishing = gameObject.AddComponent<FishingController>();
            Fishing.Initialize(this);
            gameObject.AddComponent<PrototypeHud>().Initialize(this);
            ambience = gameObject.AddComponent<AudioSource>();
            ambience.loop = true; ambience.volume = .7f; ambience.playOnAwake = false;
            sound = gameObject.AddComponent<AudioSource>(); sound.playOnAwake = false;
            PlayMusic(config.fishingAmbience);
            SetCursor(true);
            Notify("Welcome to Willowmere. Try your luck at the lake.");
        }

        void Update()
        {
            if (Player == null) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (JournalOpen) { JournalOpen = false; SetCursor(!Paused); }
                else SetPause(!Paused);
            }
            if (Input.GetKeyDown(KeyCode.J) && !Paused && Mode == GameMode.Fishing)
            {
                JournalOpen = !JournalOpen;
                SetCursor(!JournalOpen);
            }
            if (Paused || JournalOpen) return;
            if (Time.unscaledTime > noticeUntil) Notice = "";
            if (Mode == GameMode.Fishing && Input.GetKeyDown(KeyCode.U)) Upgrade();
            if ((Mode == GameMode.Victory || Mode == GameMode.Defeat) && Input.GetKeyDown(KeyCode.Return))
                ReturnToFishing();
        }

        public bool InputAllowed => !Paused && !JournalOpen && (Mode == GameMode.Fishing || Mode == GameMode.BossFight);
        public void Notify(string message, float duration = 4f)
        {
            Notice = message; noticeUntil = Time.unscaledTime + duration;
        }
        public void PlayCue(AudioClip clip) { if (clip && sound) sound.PlayOneShot(clip); }
        void PlayMusic(AudioClip clip)
        {
            if (!ambience) return;
            ambience.Stop(); ambience.clip = clip; if (clip) ambience.Play();
        }
        public void CatchFish(FishDefinition fish)
        {
            if (fish.isBoss) { BeginBoss(fish); return; }
            Progress.ordinaryCatches++;
            Progress.coins += fish.sellValue;
            Progress.Record(fish.name);
            ProgressStore.Save(Progress);
            PlayCue(Config.catchSound);
            Notify($"Caught {fish.name}!  +{fish.sellValue} shells", 5f);
        }

        void BeginBoss(FishDefinition fish)
        {
            currentBoss = fish;
            Mode = GameMode.BossFight;
            Player.EnterCombat();
            // Switch the world palette when the unexpected encounter begins.
            WorldBuilder.SetStorm(true);
            PlayMusic(Config.bossMusic);
            var obj = new GameObject(fish.name);
            obj.transform.SetParent(transform);
            obj.transform.position = new Vector3(0, 1.6f, 17.5f);
            Boss = obj.AddComponent<BossController>();
            Boss.Initialize(this, fish);
            Notify("THAT IS NOT A FISH.  Shoot. Dodge. Survive.", 5f);
        }

        public void WinBoss()
        {
            if (Mode != GameMode.BossFight) return;
            Mode = GameMode.Victory;
            Progress.bossWins++;
            Progress.coins += currentBoss.bossReward;
            Progress.Record(currentBoss.name);
            ProgressStore.Save(Progress);
            ResultTitle = "CATCH OF THE DAY";
            ResultText = $"{currentBoss.name}\n+{currentBoss.bossReward} shells • Trophy recorded";
            PlayCue(Config.victorySound);
            FinishEncounter();
        }

        public void LoseBoss()
        {
            if (Mode != GameMode.BossFight) return;
            Mode = GameMode.Defeat;
            ResultTitle = "THE ONE THAT GOT AWAY";
            ResultText = "Your collection and shells are safe. Try again.";
            FinishEncounter();
        }

        void FinishEncounter()
        {
            if (Boss) { Boss.Shutdown(); Destroy(Boss.gameObject); }
            Boss = null;
            foreach (var shot in FindObjectsByType<EnemyProjectile>(FindObjectsSortMode.None)) Destroy(shot.gameObject);
            foreach (var splash in FindObjectsByType<SplashAttack>(FindObjectsSortMode.None)) Destroy(splash.gameObject);
            SetCursor(false);
        }

        public void ReturnToFishing()
        {
            Mode = GameMode.Fishing;
            WorldBuilder.SetStorm(false);
            Player.ExitCombat();
            Fishing.ResetCast();
            PlayMusic(Config.fishingAmbience);
            SetCursor(true);
            Notify("The lake is quiet again.");
        }
        public void Upgrade()
        {
            if (Progress.blasterLevel >= 10) { Notify("Blaster is fully upgraded."); return; }
            int cost = Progress.UpgradeCost;
            if (Progress.coins < cost) { Notify($"Need {cost} shells for the next upgrade."); return; }
            Progress.coins -= cost; Progress.blasterLevel++;
            ProgressStore.Save(Progress); Notify($"Blaster upgraded to level {Progress.blasterLevel}!");
        }
        public void SetPause(bool paused)
        {
            Paused = paused; Time.timeScale = paused ? 0 : 1;
            if (ambience) { if (paused) ambience.Pause(); else ambience.UnPause(); }
            SetCursor(!paused && !JournalOpen && (Mode == GameMode.Fishing || Mode == GameMode.BossFight));
        }
        public void CloseJournal() { JournalOpen = false; SetCursor(true); }
        public static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
        void OnDestroy()
        {
            Time.timeScale = 1;
            SetCursor(false);
        }
    }
}
