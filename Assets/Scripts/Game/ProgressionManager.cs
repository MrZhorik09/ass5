using System;
using UnityEngine;

namespace OmniumLessons
{
    public class ProgressionManager
    {
        private readonly ProgressionConfig _config;

        public event Action OnProgressChanged;

        public int CurrentLevel { get; private set; } = 1;
        public int CurrentExperience { get; private set; }
        public bool IsMaxLevel => _config == null || !_config.HasLevels || CurrentLevel >= MaxLevel;
        public int MaxLevel => _config != null && _config.HasLevels ? _config.MaxLevel : 1;
        public int StartingLevel => _config != null && _config.HasLevels ? _config.StartingLevel : 1;
        public int CurrentLevelStartExperience => _config != null ? _config.GetRequiredTotalExperienceForLevel(CurrentLevel) : 0;
        public int NextLevelRequiredExperience => IsMaxLevel || _config == null
            ? CurrentLevelStartExperience
            : _config.GetRequiredTotalExperienceForLevel(CurrentLevel + 1);
        public int ExperienceIntoCurrentLevel => Mathf.Max(0, CurrentExperience - CurrentLevelStartExperience);
        public int ExperienceRequiredForNextLevel => Mathf.Max(0, NextLevelRequiredExperience - CurrentLevelStartExperience);

        public ProgressionManager(ProgressionConfig config)
        {
            _config = config;
            StartGame();
        }

        public void StartGame()
        {
            CurrentLevel = StartingLevel;
            CurrentExperience = _config != null && _config.HasLevels
                ? _config.GetRequiredTotalExperienceForLevel(CurrentLevel)
                : 0;

            OnProgressChanged?.Invoke();
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0 || _config == null || !_config.HasLevels || IsMaxLevel)
                return;

            long targetExperience = (long)CurrentExperience + amount;
            int maxExperience = _config.MaxTotalExperience;
            CurrentExperience = (int)Math.Min(targetExperience, maxExperience);

            while (CurrentLevel < MaxLevel
                   && CurrentExperience >= _config.GetRequiredTotalExperienceForLevel(CurrentLevel + 1))
            {
                CurrentLevel++;
            }

            OnProgressChanged?.Invoke();
        }
    }
}
