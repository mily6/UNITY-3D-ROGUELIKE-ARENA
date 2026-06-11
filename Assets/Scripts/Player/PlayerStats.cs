using UnityEngine;

namespace RoguelikeArena.Player
{
    public sealed class PlayerStats : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [SerializeField, Min(0f)] private float rotationSharpness = 18f;

        [Header("Dash")]
        [SerializeField, Min(0f)] private float dashSpeed = 16f;
        [SerializeField, Min(0.01f)] private float dashDuration = 0.16f;
        [SerializeField, Min(0f)] private float dashCooldown = 0.8f;

        [Header("Combat")]
        [SerializeField, Min(0f)] private float damage = 20f;
        [SerializeField, Min(0.05f)] private float attackCooldown = 0.45f;
        [SerializeField, Min(0f)] private float attackRange = 1.6f;
        [SerializeField, Min(0.05f)] private float attackRadius = 0.9f;
        [SerializeField, Min(0f)] private float knockback = 4f;

        public float MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float RotationSharpness => rotationSharpness;
        public float DashSpeed => dashSpeed;
        public float DashDuration => dashDuration;
        public float DashCooldown => dashCooldown;
        public float Damage => damage;
        public float AttackCooldown => attackCooldown;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
        public float Knockback => knockback;

        public void AddMaxHealth(float amount)
        {
            maxHealth = Mathf.Max(1f, maxHealth + amount);
        }

        public void AddMoveSpeed(float amount)
        {
            moveSpeed = Mathf.Max(0f, moveSpeed + amount);
        }

        public void AddDashSpeed(float amount)
        {
            dashSpeed = Mathf.Max(0f, dashSpeed + amount);
        }

        public void AddDashCooldown(float amount)
        {
            dashCooldown = Mathf.Max(0f, dashCooldown + amount);
        }

        public void AddDamage(float amount)
        {
            damage = Mathf.Max(0f, damage + amount);
        }

        public void AddAttackCooldown(float amount)
        {
            attackCooldown = Mathf.Max(0.05f, attackCooldown + amount);
        }

        public void AddAttackRange(float amount)
        {
            attackRange = Mathf.Max(0f, attackRange + amount);
        }

        public void AddKnockback(float amount)
        {
            knockback = Mathf.Max(0f, knockback + amount);
        }
    }
}
