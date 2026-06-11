using UnityEngine;

namespace RoguelikeArena.Enemies
{
    public sealed class EnemyStats : MonoBehaviour
    {
        [Header("Type")]
        [SerializeField] private EnemyType enemyType = EnemyType.Melee;

        [Header("Health")]
        [SerializeField, Min(1f)] private float maxHealth = 60f;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 3.5f;
        [SerializeField, Min(0f)] private float rotationSharpness = 12f;
        [SerializeField, Min(0f)] private float detectionRange = 18f;
        [SerializeField, Min(0f)] private float preferredDistance = 6f;

        [Header("Combat")]
        [SerializeField, Min(0f)] private float damage = 12f;
        [SerializeField, Min(0.05f)] private float attackCooldown = 1.1f;
        [SerializeField, Min(0f)] private float attackRange = 1.4f;
        [SerializeField, Min(0.05f)] private float attackRadius = 0.9f;
        [SerializeField, Min(0f)] private float knockback = 3f;

        [Header("Projectile")]
        [SerializeField, Min(0f)] private float projectileSpeed = 9f;
        [SerializeField, Min(0.05f)] private float projectileLifetime = 4f;
        [SerializeField, Min(0.05f)] private float projectileRadius = 0.25f;

        public EnemyType EnemyType => enemyType;
        public float MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float RotationSharpness => rotationSharpness;
        public float DetectionRange => detectionRange;
        public float PreferredDistance => preferredDistance;
        public float Damage => damage;
        public float AttackCooldown => attackCooldown;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
        public float Knockback => knockback;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileLifetime => projectileLifetime;
        public float ProjectileRadius => projectileRadius;

        public void Configure(
            EnemyType type,
            float health,
            float speed,
            float attackDamage,
            float cooldown,
            float range,
            float radius,
            float preferredRange)
        {
            enemyType = type;
            maxHealth = Mathf.Max(1f, health);
            moveSpeed = Mathf.Max(0f, speed);
            damage = Mathf.Max(0f, attackDamage);
            attackCooldown = Mathf.Max(0.05f, cooldown);
            attackRange = Mathf.Max(0f, range);
            attackRadius = Mathf.Max(0.05f, radius);
            preferredDistance = Mathf.Max(0f, preferredRange);
        }
    }
}
