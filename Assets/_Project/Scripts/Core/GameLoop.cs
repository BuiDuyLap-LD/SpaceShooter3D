using System;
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
        [SerializeField] private bool enableInMatchRoguelite = false;
        [SerializeField] private int baseXpToLevel = 5;
        [SerializeField] private int xpStepPerLevel = 4;

        public bool IsRogueliteEnabled => enableInMatchRoguelite;
        public RunState State { get; private set; } = RunState.Ready;
        public int Score { get; private set; }
        public int Level { get; private set; } = 1;
        public int CurrentXp { get; private set; }
        public int XpToNextLevel { get; private set; }
        public int WaveIndex { get; private set; }
        public int TotalWaves { get; private set; } = 3;
        public bool BossActive { get; private set; }

        public event Action<RunState> StateChanged;
        public event Action<int> ScoreChanged;
        public event Action<int, int, int> XpChanged; // level, current, required
        public event Action<int, int> WaveChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            XpToNextLevel = baseXpToLevel;
            Time.timeScale = 1f;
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
            Level = 1;
            CurrentXp = 0;
            XpToNextLevel = baseXpToLevel;
            WaveIndex = 0;
            BossActive = false;
            Time.timeScale = 1f;
            SetState(RunState.Running);
            ScoreChanged?.Invoke(Score);
            XpChanged?.Invoke(Level, CurrentXp, XpToNextLevel);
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

            CurrentXp += amount;
            if (CurrentXp >= XpToNextLevel)
            {
                CurrentXp -= XpToNextLevel;
                Level++;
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
                SetState(RunState.Won);
            }
        }

        public void Lose()
        {
            if (State == RunState.Running || State == RunState.LevelUp)
            {
                Time.timeScale = 1f;
                SetState(RunState.Lost);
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
