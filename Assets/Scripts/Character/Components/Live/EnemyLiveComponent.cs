using System;
using System.Collections;
using System.Collections.Generic;
using OmniumLessons;
using UnityEngine;

namespace OmniumLessons
{
    public class EnemyLiveComponent : ILiveComponent
    {
        public event Action<Character>  OnCharacterDeath;
        public event Action<Character> OnCharacterHealthChange;

        private Character _characterOwner;

        private float _health;

        
        public bool IsAlive => Health > 0;
        public int MaxHealth => 10;
        public float Health
        {
            get => _health;
            private set
            {
                _health = value;
                // В свойствах можно выполнять дополнительные расчеты...
                if (_health > MaxHealth)
                    _health = MaxHealth;
                if (_health <= 0)
                {
                    _health = 0;
                    // ... или даже вызывать методы и обращаться к другим свойствам
                    OnCharacterDeath?.Invoke(_characterOwner);
                }
                // Альтернатива: Mathf.Clamp(_health, 0, MaxHealth);
            }
        } 
        
        public void Initialize(Character character)
        {
            _characterOwner = character;
            _health = MaxHealth;        
        }
        
        public void GetDamage(int damage)
        {
            // Пусть враги в нашем примере получают тысячекратный урон в отличие от игрока.
            Health -= damage * 1000;
            OnCharacterHealthChange?.Invoke(_characterOwner);
        }
    }
}