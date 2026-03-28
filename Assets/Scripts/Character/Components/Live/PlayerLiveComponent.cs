using System;
using UnityEngine;

namespace OmniumLessons
{
    public class PlayerLiveComponent : ILiveComponent
    {
        public event Action<Character>  OnCharacterDeath;
        public event Action<Character> OnCharacterHealthChange;

        private Character _characterOwner;
        private float _health;

        public bool IsAlive => Health > 0;
        public int MaxHealth => 50;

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
                    SetDeath();
                }
                // Альтернатива: Mathf.Clamp(_health, 0, MaxHealth);
            }
        }

        
        public void Initialize(Character character)
        {
            _characterOwner = character;
            _health = MaxHealth;
            OnCharacterHealthChange?.Invoke(_characterOwner);
        }

        public void GetDamage(int damage)
        {
            Health -= damage;
            OnCharacterHealthChange?.Invoke(_characterOwner);
            Debug.Log($"I get damage by {damage}. My health is {Health}/{MaxHealth} now!");
        }

        private void SetDeath()
        {
            // Мы просим event "покричать", чтобы те, кто подписался на эту команду, могли приступить к работе
            // Знак вопроса здесь выступает проверкой на пустоту. То есть, крик будет, ЕСЛИ хотя бы один слушатель в наличие.
            OnCharacterDeath?.Invoke(_characterOwner);
        }
    }
}