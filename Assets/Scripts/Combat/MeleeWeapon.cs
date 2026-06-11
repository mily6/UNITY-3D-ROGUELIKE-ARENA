using System.Collections.Generic;
using UnityEngine;

namespace RoguelikeArena.Combat
{
    public sealed class MeleeWeapon : MonoBehaviour
    {
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private Transform ownerRoot;
        [SerializeField] private LayerMask targetLayerMask = ~0;
        [SerializeField] private string requiredTargetTag;
        [SerializeField, Min(1)] private int maxHits = 16;

        private Collider[] hitBuffer;
        private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

        private void Awake()
        {
            if (attackOrigin == null)
            {
                attackOrigin = transform;
            }

            if (ownerRoot == null)
            {
                ownerRoot = transform.root;
            }

            hitBuffer = new Collider[maxHits];
        }

        public void Configure(Transform origin, Transform owner, LayerMask targets, string targetTag = null)
        {
            attackOrigin = origin != null ? origin : transform;
            ownerRoot = owner != null ? owner : transform.root;
            targetLayerMask = targets;
            requiredTargetTag = targetTag;
        }

        public bool Attack(float damage, float range, float radius, float knockback, GameObject source)
        {
            var origin = attackOrigin.position;
            var direction = attackOrigin.forward;
            var center = origin + direction * range;
            var hitCount = Physics.OverlapSphereNonAlloc(center, radius, hitBuffer, targetLayerMask, QueryTriggerInteraction.Collide);

            damagedTargets.Clear();
            var hitAnyTarget = false;

            for (var i = 0; i < hitCount; i++)
            {
                var hit = hitBuffer[i];

                if (hit == null || IsOwnerCollider(hit) || !MatchesRequiredTag(hit))
                {
                    continue;
                }

                var damageable = FindDamageable(hit);
                if (damageable == null || !damageable.IsAlive || damagedTargets.Contains(damageable))
                {
                    continue;
                }

                var hitDirection = hit.transform.position - origin;
                hitDirection.y = 0f;

                if (hitDirection.sqrMagnitude < 0.001f)
                {
                    hitDirection = direction;
                }

                var damagePoint = hit.ClosestPoint(center);
                damageable.TakeDamage(new DamageInfo(damage, source, damagePoint, hitDirection, knockback));

                damagedTargets.Add(damageable);
                hitAnyTarget = true;
            }

            return hitAnyTarget;
        }

        private bool IsOwnerCollider(Collider hit)
        {
            if (ownerRoot == null)
            {
                return hit.transform.root == transform.root;
            }

            return hit.transform == ownerRoot || hit.transform.IsChildOf(ownerRoot);
        }

        private bool MatchesRequiredTag(Collider hit)
        {
            if (string.IsNullOrWhiteSpace(requiredTargetTag))
            {
                return true;
            }

            return hit.CompareTag(requiredTargetTag) || hit.transform.root.CompareTag(requiredTargetTag);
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
