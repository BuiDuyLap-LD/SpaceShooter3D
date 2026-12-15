using System;
using SpaceShooter3D.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceShooter3D.Core
{
    public enum RunState
    {
        Ready,
        Running,
        LevelUp,
        Won,
        Lost
    }

    /// <summary>
    /// Single owner of the vertical space shooter run state, XP progression, and end states.
    /// </summary>
    public class GameLoop : MonoBehaviour
    {
        public static GameLoop Instance { get; private set; }

        [Header("Run Config")]
        [SerializeField] private bool enableInMatchRoguelite = true;
        [SerializeField] private int maxLevelUpsPerMatch = 4;
        [SerializeField] private float matchDurationSeconds = 240f;
        [SerializeField] private int victoryCoinBonus = 150;
        [SerializeField] private int baseXpToLevel = 10;
        [SerializeField] private int xpStepPerLevel = 8;

        public bool IsRogueliteEnabled => enableInMatchRoguelite;
        public int LevelUpsUsedThisMatch { get; private set; }
        public int MaxLevelUpsPerMatch => maxLevelUpsPerMatch;
        public RunState State { get; private set; } = RunState.Ready;
        public int Score { get; private set; }
        public int MatchCoins { get; private set; }
        public int VictoryBonusAwarded { get; private set; }
        public int StageGemsAwarded { get; private set; }
        public int PlayerXpAwarded { get; private set; }
        public int PlayerLevelsGained { get; private set; }
        public int LevelUpGemsAwarded { get; private set; }
        public float SurvivalTimeRemaining { get; private set; }
        public float MatchDuration => matchDurationSeconds;
        public int Level { get; private set; } = 1;
        public int CurrentXp { get; private set; }
        public int XpToNextLevel { get; private set; }
        public int WaveIndex { get; private set; }
        public int TotalWaves { get; private set; } = 3;
        public bool BossActive { get; private set; }
        public int ActiveBossTier { get; private set; }
        public int MatchStars { get; private set; }

        public event Action<RunState> StateChanged;
        public event Action<int> ScoreChanged;
        public event Action<int> MatchCoinsChanged;
        public event Action<float> TimerChanged;
        public event Action<int, int, int> XpChanged; // level, current, required
        public event Action<int, int> WaveChanged;
        public event Action<int> StarsChanged;

        private bool _rewardsGranted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            XpToNextLevel = baseXpToLevel;
            SurvivalTimeRemaining = matchDurationSeconds;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (State != RunState.Running) return;

            SurvivalTimeRemaining = Mathf.Max(0f, SurvivalTimeRemaining - Time.deltaTime);
            TimerChanged?.Invoke(SurvivalTimeRemaining);

            if (SurvivalTimeRemaining <= 0f)
            {
                Win();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
            Time.timeScale = 1f;
        }

        public void StartRun()
        {
            if (State != RunState.Ready) return;
            Score = 0;
            MatchCoins = 0;
            VictoryBonusAwarded = 0;
            StageGemsAwarded = 0;
            PlayerXpAwarded = 0;
            PlayerLevelsGained = 0;
            LevelUpGemsAwarded = 0;
            _rewardsGranted = false;
            Level = 1;
            CurrentXp = 0;
            LevelUpsUsedThisMatch = 0;
            XpToNextLevel = baseXpToLevel;
            SurvivalTimeRemaining = matchDurationSeconds;
            WaveIndex = 0;
            BossActive = false;
            ActiveBossTier = 0;
            MatchStars = 0;
            Time.timeScale = 1f;
            SetState(RunState.Running);
            ScoreChanged?.Invoke(Score);
            MatchCoinsChanged?.Invoke(MatchCoins);
            TimerChanged?.Invoke(SurvivalTimeRemaining);
            XpChanged?.Invoke(Level, CurrentXp, XpToNextLevel);
            StarsChanged?.Invoke(MatchStars);
        }

        public void AddMatchCoins(int amount)
        {
            if (State != RunState.Running || amount <= 0) return;
            MatchCoins += amount;
            MatchCoinsChanged?.Invoke(MatchCoins);
        }

        public void AddScore(int amount)
        {
            if (State != RunState.Running) return;
            Score += amount;
            ScoreChanged?.Invoke(Score);
        }

        public void AddXp(int amount)
        {
            if (State != RunState.Running) return;
            if (!enableInMatchRoguelite) return;
            if (LevelUpsUsedThisMatch >= maxLevelUpsPerMatch) return;

            CurrentXp += amount;
            if (CurrentXp >= XpToNextLevel)
            {
                CurrentXp -= XpToNextLevel;
                Level++;
                LevelUpsUsedThisMatch++;
                XpToNextLevel = baseXpToLevel + (Level - 1) * xpStepPerLevel;
                XpChanged?.Invoke(Level, CurrentXp, XpToNextLevel);
                Time.timeScale = 0f;
                SetState(RunState.LevelUp);
                return;
            }
            XpChanged?.Invoke(Level, CurrentXp, XpToNextLevel);
        }

        public void ResumeAfterLevelUp()
        {
            if (State != RunState.LevelUp) return;
            Time.timeScale = 1f;
            SetState(RunState.Running);
        }

        public void SetWave(int wave, int total, bool isBoss = false, int bossTier = 0)
        {
            WaveIndex = wave;
            TotalWaves = total;
            BossActive = isBoss;
            ActiveBossTier = isBoss ? bossTier : 0;
            WaveChanged?.Invoke(WaveIndex, TotalWaves);
        }

        public void ClearActiveBoss()
        {
            BossActive = false;
            ActiveBossTier = 0;
            WaveChanged?.Invoke(WaveIndex, TotalWaves);
        }

        public void RegisterBossDefeated(int bossTier)
        {
            BossActive = false;
            ActiveBossTier = 0;
            MatchStars = Mathf.Clamp(Mathf.Max(MatchStars, bossTier), 0, 3);
            StarsChanged?.Invoke(MatchStars);
            WaveChanged?.Invoke(WaveIndex, TotalWaves);
        }

        public void Win()
        {
            if (State == RunState.Running || State == RunState.LevelUp)
            {
                Time.timeScale = 1f;
                GrantMatchRewards(true);
                SetState(RunState.Won);
            }
        }

        public void Lose()
        {
            if (State == RunState.Running || State == RunState.LevelUp)
            {
                Time.timeScale = 1f;
                GrantMatchRewards(false);
                SetState(RunState.Lost);
            }
        }

        private void GrantMatchRewards(bool won)
        {
            if (_rewardsGranted) return;
            _rewardsGranted = true;

            int stageIdx = Mathf.Clamp(PlayerProfile.SelectedStage - 1, 0, PlayerProfile.CampaignStages.Length - 1);
            CampaignStageInfo stageInfo = PlayerProfile.CampaignStages[stageIdx];

            float coinMult = PlayerProfile.GetCoinRewardMultiplier();
            VictoryBonusAwarded = won ? Mathf.RoundToInt(stageInfo.rewardCoins * coinMult) : 0;
            int totalCoins = Mathf.RoundToInt(MatchCoins * coinMult) + VictoryBonusAwarded;
            PlayerProfile.AddCoins(totalCoins);

            StageGemsAwarded = won ? stageInfo.rewardGems : 0;
            if (StageGemsAwarded > 0)
                PlayerProfile.AddGems(StageGemsAwarded);

            PlayerXpAwarded = (won ? 80 : 25) + Mathf.Clamp(Score / 25, 0, 120);
            var (levelsGained, levelGems) = PlayerProfile.AddPlayerXp(PlayerXpAwarded);
            PlayerLevelsGained = levelsGained;
            LevelUpGemsAwarded = levelGems;

            if (won)
            {
                PlayerProfile.MarkStageCompleted(PlayerProfile.SelectedStage, Score, MatchStars);
            }
        }

        /// <summary>
        /// Anti-inflation normalization: scales enemy/boss HP gently with player gear
        /// (0.90x .. 1.85x) so upgrades feel rewarding without trivializing or breaking bosses.
        /// </summary>
        public float GetBalancedEnemyScale()
        {
            const float baseDps = 18f * 5.5f;
            float playerDps = PlayerProfile.GetEffectiveDamage() * PlayerProfile.GetEffectiveFireRateDisplay();
            float powerRatio = playerDps / Mathf.Max(1f, baseDps);
            return Mathf.Clamp(Mathf.Lerp(1f, powerRatio, 0.45f), 0.90f, 1.85f);
        }

        public void RestartRun()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void SetState(RunState next)
        {
            State = next;
            if (next == RunState.Running || next == RunState.LevelUp)
                SpaceAudio.Instance?.SetCombatBgm(true);
            else if (next == RunState.Ready)
                SpaceAudio.Instance?.SetCombatBgm(false);
            StateChanged?.Invoke(next);
        }
    }
}
