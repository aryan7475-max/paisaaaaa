// ---------------------------------------------------------------------------
// LevelManager.cs
// ---------------------------------------------------------------------------
// Manages level progression, objectives (KillAll, ReachPoint, SurviveTime, Defend),
// score calculation, and difficulty scaling.
// ---------------------------------------------------------------------------

using System;
using UnityEngine;

namespace GameCore
{
    public enum ObjectiveType
    {
        KillAll,
        ReachPoint,
        SurviveTime,
        Defend
    }

    public enum ObjectiveStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Failed
    }

    public enum DifficultyLevel
    {
        Easy,
        Normal,
        Hard,
        Nightmare
    }

    [System.Serializable]
    public struct DifficultyModifiers
    {
        public float EnemyHealthMultiplier;
        public float EnemyDamageMultiplier;
        public float EnemyAIAggressionMultiplier;
        public float ScoreMultiplier;
    }

    [DisallowMultipleComponent]
    public sealed class LevelManager : MonoBehaviour
    {
        private static LevelManager _instance;
        public static LevelManager Instance => _instance;

        [Header("Objective Settings")]
        [SerializeField] private ObjectiveType _objectiveType = ObjectiveType.KillAll;
        [SerializeField] private int _targetKills = 10;
        [SerializeField] private float _targetSurvivalTime = 60f;
        [SerializeField] private float _defendHealthMax = 100f;

        [Header("Difficulty")]
        [SerializeField] private DifficultyLevel _difficulty = DifficultyLevel.Normal;

        private ObjectiveStatus _objectiveStatus = ObjectiveStatus.NotStarted;
        private int _currentKills;
        private float _elapsedTime;
        private float _remainingSurvivalTime;
        private float _currentDefendHealth;

        // Score tracking
        private int _scoreKills;
        private int _scoreSecretsFound;
        private float _accuracyPercentage = 1f;
        private float _completionTime;

        public ObjectiveType ObjectiveType => _objectiveType;
        public ObjectiveStatus ObjectiveStatus => _objectiveStatus;
        public DifficultyLevel Difficulty => _difficulty;
        public int CurrentKills => _currentKills;
        public int TargetKills => _targetKills;
        public float RemainingSurvivalTime => _remainingSurvivalTime;

        public event Action<ObjectiveStatus> OnObjectiveStatusChanged;
        public event Action<int, int> OnKillsUpdated;
        public event Action<float> OnSurvivalTimerUpdated;
        public event Action<float> OnDefendHealthUpdated;
        public event Action<int> OnLevelCompleted;
        public event Action OnLevelFailed;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void Start()
        {
            StartLevel();
        }

        public void StartLevel()
        {
            _currentKills = 0;
            _elapsedTime = 0f;
            _remainingSurvivalTime = _targetSurvivalTime;
            _currentDefendHealth = _defendHealthMax;
            _objectiveStatus = ObjectiveStatus.InProgress;

            OnObjectiveStatusChanged?.Invoke(_objectiveStatus);
            OnKillsUpdated?.Invoke(_currentKills, _targetKills);
        }

        private void Update()
        {
            if (_objectiveStatus != ObjectiveStatus.InProgress) return;

            _elapsedTime += Time.deltaTime;

            if (_objectiveType == ObjectiveType.SurviveTime)
            {
                _remainingSurvivalTime = Mathf.Max(0f, _remainingSurvivalTime - Time.deltaTime);
                OnSurvivalTimerUpdated?.Invoke(_remainingSurvivalTime);

                if (_remainingSurvivalTime <= 0f)
                {
                    CompleteObjective();
                }
            }
        }

        public void RegisterKill()
        {
            if (_objectiveStatus != ObjectiveStatus.InProgress) return;

            _currentKills++;
            _scoreKills++;
            OnKillsUpdated?.Invoke(_currentKills, _targetKills);

            if (_objectiveType == ObjectiveType.KillAll && _currentKills >= _targetKills)
            {
                CompleteObjective();
            }
        }

        public void ReachTargetPoint()
        {
            if (_objectiveStatus != ObjectiveStatus.InProgress) return;

            if (_objectiveType == ObjectiveType.ReachPoint)
            {
                CompleteObjective();
            }
        }

        public void TakeDefendDamage(float amount)
        {
            if (_objectiveStatus != ObjectiveStatus.InProgress) return;
            if (_objectiveType != ObjectiveType.Defend) return;

            _currentDefendHealth = Mathf.Max(0f, _currentDefendHealth - amount);
            OnDefendHealthUpdated?.Invoke(_currentDefendHealth);

            if (_currentDefendHealth <= 0f)
            {
                FailObjective();
            }
        }

        public void RegisterSecretFound()
        {
            _scoreSecretsFound++;
        }

        public void SetAccuracy(float accuracy)
        {
            _accuracyPercentage = Mathf.Clamp01(accuracy);
        }

        public void SetDifficulty(DifficultyLevel difficulty)
        {
            _difficulty = difficulty;
        }

        public DifficultyModifiers GetDifficultyModifiers()
        {
            switch (_difficulty)
            {
                case DifficultyLevel.Easy:
                    return new DifficultyModifiers { EnemyHealthMultiplier = 0.75f, EnemyDamageMultiplier = 0.5f, EnemyAIAggressionMultiplier = 0.7f, ScoreMultiplier = 0.8f };
                case DifficultyLevel.Hard:
                    return new DifficultyModifiers { EnemyHealthMultiplier = 1.25f, EnemyDamageMultiplier = 1.5f, EnemyAIAggressionMultiplier = 1.3f, ScoreMultiplier = 1.5f };
                case DifficultyLevel.Nightmare:
                    return new DifficultyModifiers { EnemyHealthMultiplier = 1.5f, EnemyDamageMultiplier = 2.0f, EnemyAIAggressionMultiplier = 1.6f, ScoreMultiplier = 2.0f };
                case DifficultyLevel.Normal:
                default:
                    return new DifficultyModifiers { EnemyHealthMultiplier = 1.0f, EnemyDamageMultiplier = 1.0f, EnemyAIAggressionMultiplier = 1.0f, ScoreMultiplier = 1.0f };
            }
        }

        public int CalculateFinalScore()
        {
            _completionTime = _elapsedTime;
            DifficultyModifiers mods = GetDifficultyModifiers();

            float baseScore = (_scoreKills * 100) + (_scoreSecretsFound * 500);
            float accuracyBonus = _accuracyPercentage * 1000f;
            float timeBonus = Mathf.Max(0f, 3000f - (_completionTime * 10f));

            int finalScore = Mathf.RoundToInt((baseScore + accuracyBonus + timeBonus) * mods.ScoreMultiplier);
            return Mathf.Max(0, finalScore);
        }

        private void CompleteObjective()
        {
            _objectiveStatus = ObjectiveStatus.Completed;
            OnObjectiveStatusChanged?.Invoke(_objectiveStatus);

            int finalScore = CalculateFinalScore();
            OnLevelCompleted?.Invoke(finalScore);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerVictory();
            }
        }

        public void FailObjective()
        {
            _objectiveStatus = ObjectiveStatus.Failed;
            OnObjectiveStatusChanged?.Invoke(_objectiveStatus);
            OnLevelFailed?.Invoke();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }
    }
}
