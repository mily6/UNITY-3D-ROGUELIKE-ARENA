using RoguelikeArena.Combat;
using UnityEngine;

namespace RoguelikeArena.Enemies
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(EnemyStats))]
    public sealed class EnemyAI : MonoBehaviour
    {
        private enum EnemyState
        {
            Idle,
            Chase,
            Retreat,
            Attack
        }

        [SerializeField] private Transform target;
        [SerializeField] private MeleeWeapon meleeWeapon;
        [SerializeField] private Transform projectileSpawnPoint;

        private Rigidbody body;
        private Health health;
        private EnemyStats stats;
        private EnemyState currentState;
        private float nextAttackTime;

        public string CurrentStateName => currentState.ToString();

        public void Configure(Transform targetTransform, MeleeWeapon weapon, Transform spawnPoint)
        {
            target = targetTransform;
            meleeWeapon = weapon;
            projectileSpawnPoint = spawnPoint;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            health = GetComponent<Health>();
            stats = GetComponent<EnemyStats>();

            if (meleeWeapon == null)
            {
                meleeWeapon = GetComponent<MeleeWeapon>();
            }

            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            health.SetMaxHealth(stats.MaxHealth, true);
        }

        private void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }

        private void FixedUpdate()
        {
            if (target == null || !health.IsAlive)
            {
                StopMoving();
                return;
            }

            var toTarget = target.position - transform.position;
            toTarget.y = 0f;

            var distance = toTarget.magnitude;
            if (distance > stats.DetectionRange)
            {
                currentState = EnemyState.Idle;
                StopMoving();
                return;
            }

            var directionToTarget = distance > 0.001f ? toTarget / distance : transform.forward;
            RotateTowards(directionToTarget);

            if (stats.EnemyType == EnemyType.Ranged)
            {
                TickRanged(distance, directionToTarget);
            }
            else
            {
                TickMelee(distance, directionToTarget);
            }
        }

        private void TickMelee(float distance, Vector3 directionToTarget)
        {
            if (distance > stats.AttackRange)
            {
                currentState = EnemyState.Chase;
                Move(directionToTarget);
                return;
            }

            currentState = EnemyState.Attack;
            StopMoving();
            TryMeleeAttack();
        }

        private void TickRanged(float distance, Vector3 directionToTarget)
        {
            var retreatDistance = stats.PreferredDistance * 0.65f;

            if (distance < retreatDistance)
            {
                currentState = EnemyState.Retreat;
                Move(-directionToTarget);
                TryRangedAttack(directionToTarget);
                return;
            }

            if (distance > stats.AttackRange)
            {
                currentState = EnemyState.Chase;
                Move(directionToTarget);
                return;
            }

            currentState = EnemyState.Attack;
            StopMoving();
            TryRangedAttack(directionToTarget);
        }

        private void TryMeleeAttack()
        {
            if (meleeWeapon == null || Time.time < nextAttackTime)
            {
                return;
            }

            nextAttackTime = Time.time + stats.AttackCooldown;
            meleeWeapon.Attack(stats.Damage, stats.AttackRange, stats.AttackRadius, stats.Knockback, gameObject);
        }

        private void TryRangedAttack(Vector3 directionToTarget)
        {
            if (Time.time < nextAttackTime)
            {
                return;
            }

            nextAttackTime = Time.time + stats.AttackCooldown;
            SpawnProjectile(directionToTarget);
        }

        private void SpawnProjectile(Vector3 direction)
        {
            var spawnTransform = projectileSpawnPoint != null ? projectileSpawnPoint : transform;
            var projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = $"{name} Projectile";
            projectile.transform.position = spawnTransform.position + direction * 0.75f;
            projectile.transform.localScale = Vector3.one * (stats.ProjectileRadius * 2f);

            if (projectile.TryGetComponent<SphereCollider>(out var sphereCollider))
            {
                sphereCollider.isTrigger = true;
            }

            var projectileBody = projectile.AddComponent<Rigidbody>();
            projectileBody.useGravity = false;
            projectileBody.isKinematic = true;

            var projectileScript = projectile.AddComponent<Projectile>();
            projectileScript.Initialize(gameObject, direction, stats.ProjectileSpeed, stats.Damage, stats.Knockback, stats.ProjectileLifetime, "Player");
        }

        private void Move(Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            var velocity = direction * stats.MoveSpeed;
            body.linearVelocity = new Vector3(velocity.x, body.linearVelocity.y, velocity.z);
        }

        private void StopMoving()
        {
            body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
        }

        private void RotateTowards(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            var targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            var t = 1f - Mathf.Exp(-stats.RotationSharpness * Time.fixedDeltaTime);
            body.MoveRotation(Quaternion.Slerp(body.rotation, targetRotation, t));
        }
    }
}
