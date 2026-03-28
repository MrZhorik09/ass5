using UnityEngine;

namespace OmniumLessons
{
    // создаем отдельный класс атаки для врагов
    public class EnemyHandedAttackComponent : IAttackComponent
    {
        private const float ATTACK_DURATION_MAX = 1f;


        private Character _character;
        private CharacterData _characterData;
        private float _attackDuration;


        public int Damage => _characterData.BaseDamage;
        public float AttackRange => 2.6f;


        public void MakeAttack()
        {
            if (_character.CharacterTarget == null
                || !_character.CharacterTarget.LiveComponent.IsAlive
                || _attackDuration > 0)
                return;

            float targetDistance = Vector3.Distance(
                _character.CharacterTarget.MovementComponent.Position,
                _characterData.CharacterTransform.position);

            if (targetDistance > AttackRange)
                return;

            _character.AnimationComponent.SetTrigger("AttackTrigger");
            _character.CharacterTarget.LiveComponent.GetDamage((int)Damage);
            _attackDuration = ATTACK_DURATION_MAX;
        }

        public void OnUpdate()
        {
            if (_attackDuration > 0)
            {
                _attackDuration -= Time.deltaTime;
            }
        }

        public void Initialize(Character character)
        {
            _character = character;
            _characterData = character.CharacterData;
        }
    }
}