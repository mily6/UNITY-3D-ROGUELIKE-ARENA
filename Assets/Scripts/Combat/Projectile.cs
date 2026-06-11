using UnityEngine;

namespace RoguelikeArena.Combat
{
    public sealed class Projectile : MonoBehaviour
    {
        private GameObject source;
        private Transform ownerRoot;
        private Vector3 direction;
        private float speed;
        private float damage;
        private float knockback;
        private string requiredTargetTag;
        private bool initialized;

        public void Initialize(GameObject sourceObject, Vector3 fireDirection, float projectileSpeed, float damageAmount, float knockbackForce, float lifetime, string targetTag = null)
        {
            source = sourceObject;
            ownerRoot = sourceObject != null ? sourceObject.transform.root : null;
            direction = fireDirection.sqrMagnitude > 0.001f ? fireDirection.normalized : transform.forward;
            speed = Mathf.Max(0f, projectileSpeed);
            damage = Mathf.Max(0f, damageAmount);
            knockback = Mathf.Max(0f, knockbackForce);
            requiredTargetTag = targetTag;
            initialized = true;

            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            Destroy(gameObject, Mathf.Max(0.05f, lifetime));
        }

        private void Update()
        {
            if (!initialized)
            {
                return;
            }

            transform.position += direction * (speed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!initialized || IsOwnerCollider(other))
            {
                return;
            }

            var damageable = MatchesRequiredTag(other) ? FindDamageable(other) : null;
            if (damageable != null && damageable.IsAlive)
            {
                var hitDirection = other.transform.position - transform.position;
                hitDirection.y = 0f;

                if (hitDirection.sqrMagnitude < 0.001f)
                {
                    hitDirection = direction;
                }

                damageable.TakeDamage(new DamageInfo(damage, source, transform.position, hitDirection, knockback));
            }

            Destroy(gameObject);
        }

        private bool IsOwnerCollider(Collider other)
        {
            if (ownerRoot == null)
            {
                return false;
            }

            return other.transform == ownerRoot || other.transform.IsChildOf(ownerRoot);
        }

        private bool MatchesRequiredTag(Collider other)
        {
            if (string.IsNullOrWhiteSpace(requiredTargetTag))
            {
                return true;
            }

            return other.CompareTag(requiredTargetTag) || other.transform.root.CompareTag(requiredTargetTag);
        }

        private static IDamageable FindDamageable(Collider hit)
        {
            var behaviours = hit.GetComponentsInParent<MonoBehaviour>();

            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IDamageable damageable)
                {
                    return damageable;
                }
            }

            return null;
        }
    }
}
