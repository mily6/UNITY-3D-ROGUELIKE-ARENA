using System;
using UnityEngine;

namespace RoguelikeArena.Combat
{
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnDeath = true;
        [SerializeField] private bool logDamage;

        public event Action<float, float> HealthChanged;
        public event Action<DamageInfo> Damaged;
        public event Action<DamageInfo> Died;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsAlive => CurrentHealth > 0f;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void SetMaxHealth(float value, bool refill)
        {
            maxHealth = Mathf.Max(1f, value);

            if (refill)
            {
                CurrentHealth = maxHealth;
            }
            else
            {
                CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
            }

            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void Configure(float maxHealthValue, bool refill, bool shouldDestroyOnDeath, bool shouldLogDamage)
        {
            destroyOnDeath = shouldDestroyOnDeath;
            logDamage = shouldLogDamage;
            SetMaxHealth(maxHealthValue, refill);
        }

        public void TakeDamage(DamageInfo damageInfo)
        {
            if (!IsAlive || damageInfo.Amount <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - damageInfo.Amount);
            ApplyKnockback(damageInfo);

            Damaged?.Invoke(damageInfo);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (logDamage)
            {
                Debug.Log($"{name} HP: {CurrentHealth:0}/{maxHealth:0}", this);
            }

            if (CurrentHealth <= 0f)
            {
                Die(damageInfo);
            }
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private void ApplyKnockback(DamageInfo damageInfo)
        {
            if (damageInfo.Knockback <= 0f || damageInfo.Direction == Vector3.zero)
            {
                return;
            }

            if (TryGetComponent<Rigidbody>(out var body))
            {
                body.AddForce(damageInfo.Direction * damageInfo.Knockback, ForceMode.Impulse);
            }
        }

        private void Die(DamageInfo damageInfo)
        {
            Died?.Invoke(damageInfo);

            if (logDamage)
            {
                Debug.Log($"{name} died.", this);
            }

            if (destroyOnDeath)
            {
                Destroy(gameObject);
            }
        }
    }
}
