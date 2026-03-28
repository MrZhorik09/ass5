using UnityEngine;

namespace OmniumLessons
{
    public class PlayerCharacter : Character
    {
        public override Character CharacterTarget
        {
            get
            {
                Character target = null;
                float nearest = float.MaxValue;
                var activePool = GameManager.Instance.CharacterFactory.ActiveCharacters;

                foreach (var activeCharacter in activePool)
                {
                    if (activeCharacter.CharacterType == CharacterType.DefaultPlayer)
                        continue;

                    if (!activeCharacter.LiveComponent.IsAlive)
                        continue;

                    float distance = Vector3.Distance(activeCharacter.transform.position, transform.position);
                    if (distance < nearest)
                    {
                        nearest = distance;
                        target = activeCharacter;
                    }
                }

                return target;
            }
        }

        public override void Initialize()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            base.Initialize();

            LiveComponent = new PlayerLiveComponent();
            LiveComponent.Initialize(this);

            AttackComponent = new CharacterAttackComponent();
            AttackComponent.Initialize(this);
            _updateComponents.Add(AttackComponent);
        }

        public override void Update()
        {
            if (!LiveComponent.IsAlive || !GameManager.Instance.IsGameActive)
                return;

            Vector2 inputVector = StickMover.Instance != null
                ? StickMover.Instance.InputVector
                : new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

            Vector3 movementVector = new Vector3(inputVector.x, 0.0f, inputVector.y);
            movementVector = Vector3.ClampMagnitude(movementVector, 1f);

            MovementComponent.Move(movementVector);

            if (movementVector != Vector3.zero)
            {
                MovementComponent.Rotation(movementVector);
            }
            else if (CharacterTarget != null)
            {
                Vector3 directionToTarget = CharacterTarget.transform.position - transform.position;
                directionToTarget.Normalize();
                MovementComponent.Rotation(directionToTarget);
            }

            if (CharacterTarget != null && Input.GetButtonDown("Jump"))
                AttackComponent.MakeAttack();

            base.Update();
        }
    }
}
