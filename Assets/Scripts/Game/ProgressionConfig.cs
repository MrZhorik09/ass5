using System;
using System.Collections.Generic;
using UnityEngine;

namespace OmniumLessons
{
    [CreateAssetMenu(fileName = "ProgressionConfig", menuName = "Omnium Lessons/Progression Config")]
    public class ProgressionConfig : ScriptableObject
    {
        [SerializeField] private List<LevelProgressionData> _levels = new List<LevelProgressionData>()
        {
            new LevelProgressionData(1, 0),
            new LevelProgressionData(2, 10),
            new LevelProgressionData(3, 30),
            new LevelProgressionData(4, 60),
        };

        public IReadOnlyList<LevelProgressionData> Levels => _levels;
        public int StartingLevel => _levels.Count > 0 ? _levels[0].Level : 1;
        public int MaxLevel => _levels.Count > 0 ? _levels[_levels.Count - 1].Level : 1;
        public int MaxTotalExperience => _levels.Count > 0 ? _levels[_levels.Count - 1].RequiredTotalExperience : 0;
        public bool HasLevels => _levels.Count > 0;

        public int GetRequiredTotalExperienceForLevel(int level)
        {
            if (_levels.Count == 0)
                return 0;

            if (level <= StartingLevel)
                return _levels[0].RequiredTotalExperience;

            for (int i = 0; i < _levels.Count; i++)
            {
                if (_levels[i].Level == level)
                    return _levels[i].RequiredTotalExperience;
            }

            return _levels[_levels.Count - 1].RequiredTotalExperience;
        }

        public bool HasLevel(int level)
        {
            for (int i = 0; i < _levels.Count; i++)
            {
                if (_levels[i].Level == level)
                    return true;
            }

            return false;
        }

        private void OnValidate()
        {
            if (_levels == null)
                _levels = new List<LevelProgressionData>();

            if (_levels.Count == 0)
            {
                _levels.Add(new LevelProgressionData(1, 0));
            }

            _levels.Sort((left, right) => left.Level.CompareTo(right.Level));
            RemoveDuplicateLevels();

            for (int i = 0; i < _levels.Count; i++)
            {
                LevelProgressionData level = _levels[i];
                if (level.Level < 1)
                    level.Level = 1;

                if (i == 0)
                    level.RequiredTotalExperience = 0;
                else if (level.RequiredTotalExperience < _levels[i - 1].RequiredTotalExperience)
                    level.RequiredTotalExperience = _levels[i - 1].RequiredTotalExperience;

                _levels[i] = level;
            }

            if (_levels[0].Level != 1)
            {
                _levels.Insert(0, new LevelProgressionData(1, 0));
            }
            else
            {
                LevelProgressionData firstLevel = _levels[0];
                firstLevel.RequiredTotalExperience = 0;
                _levels[0] = firstLevel;
            }
        }

        private void RemoveDuplicateLevels()
        {
            for (int i = _levels.Count - 1; i > 0; i--)
            {
                if (_levels[i].Level == _levels[i - 1].Level)
                {
                    _levels.RemoveAt(i);
                }
            }
        }

        [Serializable]
        public struct LevelProgressionData
        {
            [SerializeField] private int _level;
            [SerializeField] private int _requiredTotalExperience;

            public int Level
            {
                get => _level;
                set => _level = value;
            }

            public int RequiredTotalExperience
            {
                get => _requiredTotalExperience;
                set => _requiredTotalExperience = value;
            }

            public LevelProgressionData(int level, int requiredTotalExperience)
            {
                _level = level;
                _requiredTotalExperience = requiredTotalExperience;
            }
        }
    }
}
