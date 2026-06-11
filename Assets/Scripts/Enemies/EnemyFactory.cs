using RoguelikeArena.Combat;
using UnityEngine;

namespace RoguelikeArena.Enemies
{
    public static class EnemyFactory
    {
        private readonly struct EnemyConfig
        {
            public EnemyConfig(
                string name,
                Vector3 scale,
                Color color,
                float maxHealth,
                float moveSpeed,
                float damage,
                float attackCooldown,
                float attackRange,
                float attackRadius,
                float preferredDistance,
                float mass)
            {
                Name = name;
                Scale = scale;
                Color = color;
                MaxHealth = maxHealth;
                MoveSpeed = moveSpeed;
                Damage = damage;
                AttackCooldown = attackCooldown;
                AttackRange = attackRange;
                AttackRadius = attackRadius;
                PreferredDistance = preferredDistance;
                Mass = mass;
            }

            public string Name { get; }
            public Vector3 Scale { get; }
            public Color Color { get; }
            public float MaxHealth { get; }
            public float MoveSpeed { get; }
            public float Damage { get; }
            public float AttackCooldown { get; }
            public float AttackRange { get; }
            public float AttackRadius { get; }
            public float PreferredDistance { get; }
            public float Mass { get; }
        }

        public static GameObject CreateEnemy(EnemyType enemyType, Vector3 position, Transform target, Transform parent = null)
        {
            var config = GetConfig(enemyType);
            var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = config.Name;
            enemy.transform.position = position;
            enemy.transform.localScale = config.Scale;

            if (parent != null)
            {
                enemy.transform.SetParent(parent);
            }

            if (enemy.TryGetComponent<Renderer>(out var renderer))
            {
                renderer.sharedMaterial = CreateMaterial($"{config.Name} Material", config.Color);
            }

            var body = enemy.AddComponent<Rigidbody>();
            body.mass = config.Mass;
            body.linearDamping = 0f;
            body.angularDamping = 0.05f;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            var health = enemy.AddComponent<Health>();
            health.Configure(config.MaxHealth, true, shouldDestroyOnDeath: true, shouldLogDamage: true);

            var stats = enemy.AddComponent<EnemyStats>();
            stats.Configure(
                enemyType,
                config.MaxHealth,
                config.MoveSpeed,
                config.Damage,
                config.AttackCooldown,
                config.AttackRange,
                config.AttackRadius,
                config.PreferredDistance);

            var attackOrigin = CreateChild(enemy.transform, "Attack Origin", Vector3.zero);
            var projectileSpawnPoint = CreateChild(enemy.transform, "Projectile Spawn Point", new Vector3(0f, 0.35f, 0.75f));

            var weapon = enemy.AddComponent<MeleeWeapon>();
            weapon.Configure(attackOrigin, enemy.transform, ~0, "Player");

            var ai = enemy.AddComponent<EnemyAI>();
            ai.Configure(target, weapon, projectileSpawnPoint);

            return enemy;
        }

        private static Transform CreateChild(Transform parent, string childName, Vector3 localPosition)
        {
            var child = new GameObject(childName);
            child.transform.SetParent(parent);
            child.transform.localPosition = localPosition;
            child.transform.localRotation = Quaternion.identity;
            return child.transform;
        }

        private static EnemyConfig GetConfig(EnemyType enemyType)
        {
            switch (enemyType)
            {
                case EnemyType.Ranged:
                    return new EnemyConfig(
                        "Ranged Enemy",
                        Vector3.one * 0.9f,
                        new Color(0.65f, 0.25f, 0.95f),
                        maxHealth: 45f,
                        moveSpeed: 3.0f,
                        damage: 8f,
                        attackCooldown: 1.35f,
                        attackRange: 10f,
                        attackRadius: 0.75f,
                        preferredDistance: 6f,
                        mass: 1.5f);

                case EnemyType.Tank:
                    return new EnemyConfig(
                        "Tank Enemy",
                        new Vector3(1.25f, 1.25f, 1.25f),
                        new Color(0.25f, 0.85f, 0.35f),
                        maxHealth: 140f,
                        moveSpeed: 2.1f,
                        damage: 18f,
                        attackCooldown: 1.45f,
                        attackRange: 1.8f,
                        attackRadius: 1.05f,
                        preferredDistance: 0f,
                        mass: 4f);

                default:
                    return new EnemyConfig(
                        "Melee Enemy",
                        Vector3.one,
                        new Color(0.95f, 0.45f, 0.15f),
                        maxHealth: 60f,
                        moveSpeed: 3.6f,
                        damage: 10f,
                        attackCooldown: 1.0f,
                        attackRange: 1.5f,
                        attackRadius: 0.9f,
                        preferredDistance: 0f,
                        mass: 1.5f);
            }
        }

        private static Material CreateMaterial(string materialName, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = materialName,
                color = color
            };

            return material;
        }
    }
}
