using RoguelikeArena.Combat;
using UnityEngine;

namespace RoguelikeArena.Player
{
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(MeleeWeapon))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private MeleeWeapon weapon;
        [SerializeField] private int attackMouseButton = 0;

        private PlayerStats stats;
        private float nextAttackTime;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();

            if (weapon == null)
            {
                weapon = GetComponent<MeleeWeapon>();
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(attackMouseButton))
            {
                TryAttack();
            }
        }

        public bool TryAttack()
        {
            if (weapon == null || Time.time < nextAttackTime)
            {
                return false;
            }

            nextAttackTime = Time.time + stats.AttackCooldown;
            return weapon.Attack(stats.Damage, stats.AttackRange, stats.AttackRadius, stats.Knockback, gameObject);
        }
    }
}
