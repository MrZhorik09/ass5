namespace OmniumLessons {
    // наследоваться можно от нескольких интерфейсов
    // и интерфейсы также могут наследоваться от других интерфейсов
    public interface IAttackComponent : ICharacterComponent, IUpdatableComponent {
        public int Damage { get; }
        public float AttackRange { get; }
        
        public void MakeAttack();

        public void OnUpdate();
    }
}
