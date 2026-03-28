using OmniumLessons.AudioSystem;
using OmniumLessons.EffectsSystem;
using UnityEngine;

namespace OmniumLessons
{
    public class CharacterAttackComponent : IAttackComponent, IUpdatableComponent
    {
        private float _lockDamageTime = 0;

        private WeaponData _currentWeaponData;
        private Character _character;
        private CharacterData _characterData;
        private AudioController _audioController;
        private AudioClip _fireClip;

        public int Damage => _currentWeaponData.WeaponDamage;
        public float AttackRange => _currentWeaponData.AttackRange;


        public void Initialize(Character character)
        {
            _character = character;
            _characterData = character.CharacterData;
            _currentWeaponData = character.CharacterData.StarterWeaponData;
            _lockDamageTime = 0f;
            _fireClip = character.CharacterData.FireSound;

            if (GameManager.Instance != null && GameManager.Instance.AudioSystem != null)
            {
                var audioSource = GameManager.Instance.AudioSystem.CreateAudioSource(
                    character.gameObject,
                    AudioSystemType.Sounds);
                _audioController = new AudioController(audioSource);
            }
        }

        public void MakeAttack()
        {
            if (_lockDamageTime > 0 || _character.CharacterTarget == null)
                return;

            var characterTransform = _character.CharacterData.CharacterTransform;
            var targetTransform = _character.CharacterTarget.CharacterData.CharacterTransform;

            float distance = Vector3.Distance(characterTransform.position, targetTransform.position);
            if (distance > _currentWeaponData.AttackRange)
                return;

            if (_character == null || _character.LiveComponent == null)
                return;

            if (!_character.LiveComponent.IsAlive)
                return;

            _character.AnimationComponent.SetTrigger("AttackTrigger");
            _lockDamageTime = _currentWeaponData.TimeBetweenAttack;
            _audioController?.PlayOneShotSound(_fireClip);

            var projectile = GameManager.Instance.EffectsFactory.GetProjectile(_currentWeaponData.ProjectileTypeEffect);
            projectile.transform.position = characterTransform.position + characterTransform.forward + Vector3.up;
            projectile.transform.rotation = characterTransform.rotation;
            projectile.Initialize(
                _character,
                Damage,
                1000,
                (targetTransform.position - characterTransform.position).normalized);
        }

        public void OnUpdate()
        {
            if (_lockDamageTime > 0)
                _lockDamageTime -= Time.deltaTime;
        }
    }
}
