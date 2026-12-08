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
        [SerializeField] private int maxLevelUpsPerMatch = 2;
        [SerializeField] private float matchDurationSeconds = 60f;
        [SerializeField] private int victoryCoinBonus = 150;
        [SerializeField] private int baseXpToLevel = 8;
        [SerializeField] private int xpStepPerLevel = 6;

        public bool IsRogueliteEnabled => enableInMatchRoguelite;
        public int LevelUpsUsedThisMatch { get; private set; }
        public int MaxLevelUpsPerMatch => maxLevelUpsPerMatch;
        public RunState State { get; private set; } = RunState.Ready;
        public int Score { get; private set; }
        public int MatchCoins { get; private set; }
        public int VictoryBonusAwarded { get; private set; }
        public float SurvivalTimeRemaining { get; private set; }
        public float MatchDuration => matchDurationSeconds;
        public int Level { get; private set; } = 1;
        public int CurrentXp { get; private set; }
        public int XpToNextLevel { get; private set; }
        public int WaveIndex { get; private set; }
        public int TotalWaves { get; private set; } = 3;
        public bool BossActive { get; private set; }

        public event Action<RunState> StateChanged;
        public event Action<int> ScoreChanged;
        public event Action<int> MatchCoinsChanged;
        public event Action<float> TimerChanged;
        public event Action<int, int, int> XpChanged; // level, current, required
        public event Action<int, int> WaveChanged;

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
            _rewardsGranted = false;
            Level = 1;
            CurrentXp = 0;
            LevelUpsUsedThisMatch = 0;
            XpToNextLevel = baseXpToLevel;
            SurvivalTimeRemaining = matchDurationSeconds;
            WaveIndex = 0;
            BossActive = false;
            Time.timeScale = 1f;
            SetState(RunState.Running);
            ScoreChanged?.Invoke(Score);
            MatchCoinsChanged?.Invoke(MatchCoins);
            TimerChanged?.Invoke(SurvivalTimeRemaining);
            XpChanged?.Invoke(Level, CurrentXp, XpToNextLevel);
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

        public void SetWave(int wave, int total, bool isBoss = false)
        {
            WaveIndex = wave;
            TotalWaves = total;
            BossActive = isBoss;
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
            VictoryBonusAwarded = won ? victoryCoinBonus : 0;
            PlayerProfile.AddCoins(MatchCoins + VictoryBonusAwarded);
            if (won)
            {
                PlayerProfile.MarkStageCompleted(PlayerProfile.SelectedStage, Score);
            }
        }

        public void RestartRun()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void SetState(RunState next)
        {
            State = next;
            StateChanged?.Invoke(next);
        }
    }
}
