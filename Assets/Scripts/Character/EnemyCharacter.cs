using UnityEngine;

namespace OmniumLessons
{
    public class EnemyCharacter : Character
    {
        [SerializeField] private AiState _aiState;

        public override Character CharacterTarget => GameManager.Instance.CharacterFactory.Player;

        public override void Initialize()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            base.Initialize();

            LiveComponent = new EnemyLiveComponent();
            LiveComponent.Initialize(this);

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(this);
            _updateComponents.Add((IUpdatableComponent)AttackComponent);
        }

        public override void Update()
        {
            if (!LiveComponent.IsAlive || !GameManager.Instance.IsGameActive || CharacterTarget == null)
                return;

            switch (_aiState)
            {
                case AiState.None:
                    return;
                case AiState.MoveToTarget:
                    Move();
                    break;
                case AiState.Attack:
                    Attack();
                    break;
            }

            base.Update();
        }

        private void Move()
        {
            Vector3 direction = CharacterTarget.transform.position - _characterData.CharacterTransform.transform.position;
            direction.Normalize();

            MovementComponent.Move(direction);
            MovementComponent.Rotation(direction);

            if (Vector3.Distance(
                    CharacterTarget.transform.position,
                    _characterData.CharacterController.transform.position) <= AttackComponent.AttackRange * 0.85f)
            {
                MovementComponent.Move(Vector3.zero);
                _aiState = AiState.Attack;
            }
        }

        private void Attack()
        {
            AttackComponent.MakeAttack();

            Vector3 direction = CharacterTarget.transform.position - _characterData.CharacterTransform.transform.position;
            direction.Normalize();
            MovementComponent.Rotation(direction);

            if (Vector3.Distance(
                    CharacterTarget.transform.position,
                    _characterData.CharacterController.transform.position) > AttackComponent.AttackRange)
            {
                _aiState = AiState.MoveToTarget;
            }
        }
    }
}
