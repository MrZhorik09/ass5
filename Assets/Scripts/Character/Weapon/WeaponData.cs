using OmniumLessons.EffectsSystem;
using UnityEngine;

namespace OmniumLessons
{
    public abstract class WeaponData : ScriptableObject
    {
        [SerializeField] private int weaponDamage;
        [SerializeField] private float timeBetweenAttack;
        [SerializeField] private float attackRange;
        [SerializeField] private EffectType projectileTypeEffect;


        public int WeaponDamage => weaponDamage;
        public float TimeBetweenAttack => timeBetweenAttack;
        public float AttackRange => attackRange;
        public EffectType ProjectileTypeEffect => projectileTypeEffect;
    }
}