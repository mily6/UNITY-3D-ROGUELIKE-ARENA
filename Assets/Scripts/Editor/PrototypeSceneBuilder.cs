using System.Collections.Generic;
using RoguelikeArena.Game;
using RoguelikeArena.CameraSystem;
using RoguelikeArena.Combat;
using RoguelikeArena.Dungeon;
using RoguelikeArena.Enemies;
using RoguelikeArena.Player;
using RoguelikeArena.UI;
using RoguelikeArena.Upgrades;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RoguelikeArena.EditorTools
{
    public static class PrototypeSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/ArenaPrototype.unity";

        [MenuItem("Tools/Roguelike Arena/Create Prototype Scene")]
        public static void CreatePrototypeScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var floor = CreatePrimitive("Arena Floor", PrimitiveType.Plane, Vector3.zero, new Vector3(2.5f, 1f, 2.5f));
            floor.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Arena Floor Material", new Color(0.18f, 0.2f, 0.22f));

            CreateWall("North Wall", new Vector3(0f, 1f, 12.5f), new Vector3(25f, 2f, 1f));
            CreateWall("South Wall", new Vector3(0f, 1f, -12.5f), new Vector3(25f, 2f, 1f));
            CreateWall("East Wall", new Vector3(12.5f, 1f, 0f), new Vector3(1f, 2f, 25f));
            CreateWall("West Wall", new Vector3(-12.5f, 1f, 0f), new Vector3(1f, 2f, 25f));

            var player = CreatePrimitive("Player", PrimitiveType.Capsule, new Vector3(0f, 1f, 0f), Vector3.one);
            player.tag = "Player";
            player.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Player Material", new Color(0.2f, 0.65f, 1f));

            var body = player.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.linearDamping = 0f;
            body.angularDamping = 0.05f;

            player.AddComponent<PlayerStats>();
            var playerHealth = player.AddComponent<Health>();
            SetBool(playerHealth, "destroyOnDeath", false);
            SetBool(playerHealth, "logDamage", true);
            var playerStats = player.GetComponent<PlayerStats>();

            var attackOrigin = new GameObject("Attack Origin");
            attackOrigin.transform.SetParent(player.transform);
            attackOrigin.transform.localPosition = Vector3.zero;
            attackOrigin.transform.localRotation = Quaternion.identity;

            var weapon = player.AddComponent<MeleeWeapon>();
            SetObjectReference(weapon, "attackOrigin", attackOrigin.transform);
            SetObjectReference(weapon, "ownerRoot", player.transform);

            var combat = player.AddComponent<PlayerCombat>();
            SetObjectReference(combat, "weapon", weapon);

            var movement = player.AddComponent<PlayerMovement>();

            var camera = Camera.main;
            if (camera != null)
            {
                camera.transform.position = new Vector3(0f, 12f, -10f);
                camera.transform.LookAt(player.transform.position);

                var cameraFollow = camera.gameObject.AddComponent<TopDownCameraFollow>();
                SetObjectReference(cameraFollow, "target", player.transform);
                SetObjectReference(movement, "playerCamera", camera);
            }

            var light = Object.FindFirstObjectByType<Light>();
            if (light != null)
            {
                light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                light.intensity = 1.2f;
            }

            var spawnPoints = CreateSpawnPoints();
            CreateTrainingDummies();
            var upgradeUi = CreateUpgradeSelectionUI();
            var upgradeManager = CreateUpgradeManager(playerStats, playerHealth, CreateDefaultUpgradeAssets(), upgradeUi);
            var roomController = CreateRoomEncounter(player.transform, spawnPoints, upgradeManager);
            var runProgress = CreateRunProgress(roomController);
            CreateGameHud(playerHealth, roomController, upgradeManager, runProgress);
            var gameOverScreen = CreateGameOverScreen();
            var victoryScreen = CreateVictoryScreen();
            CreateRunManager(playerHealth, gameOverScreen, victoryScreen, upgradeManager, runProgress);
            SaveScene();
        }

        private static GameObject CreatePrimitive(string objectName, PrimitiveType primitiveType, Vector3 position, Vector3 scale)
        {
            var gameObject = GameObject.CreatePrimitive(primitiveType);
            gameObject.name = objectName;
            gameObject.transform.position = position;
            gameObject.transform.localScale = scale;
            return gameObject;
        }

        private static void CreateWall(string objectName, Vector3 position, Vector3 scale)
        {
            var wall = CreatePrimitive(objectName, PrimitiveType.Cube, position, scale);
            wall.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Arena Wall Material", new Color(0.1f, 0.12f, 0.14f));
        }

        private static Transform[] CreateSpawnPoints()
        {
            var root = new GameObject("Enemy Spawn Points");
            var positions = new[]
            {
                new Vector3(-7f, 1f, 7f),
                new Vector3(7f, 1f, 7f),
                new Vector3(-7f, 1f, -7f),
                new Vector3(7f, 1f, -7f)
            };
            var spawnPoints = new Transform[positions.Length];

            for (var i = 0; i < positions.Length; i++)
            {
                var spawnPoint = new GameObject($"Enemy Spawn Point {i + 1}");
                spawnPoint.transform.SetParent(root.transform);
                spawnPoint.transform.position = positions[i];
                spawnPoints[i] = spawnPoint.transform;
            }

            return spawnPoints;
        }

        private static void CreateTrainingDummies()
        {
            var root = new GameObject("Training Dummies");
            var positions = new[]
            {
                new Vector3(0f, 1f, 5f),
                new Vector3(-3f, 1f, 6.5f),
                new Vector3(3f, 1f, 6.5f)
            };

            for (var i = 0; i < positions.Length; i++)
            {
                var dummy = CreatePrimitive($"Training Dummy {i + 1}", PrimitiveType.Capsule, positions[i], Vector3.one);
                dummy.transform.SetParent(root.transform);
                dummy.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Training Dummy Material", new Color(0.85f, 0.25f, 0.2f));

                var body = dummy.AddComponent<Rigidbody>();
                body.mass = 2f;
                body.constraints = RigidbodyConstraints.FreezeRotation;

                var health = dummy.AddComponent<Health>();
                SetFloat(health, "maxHealth", 40f);
                SetBool(health, "logDamage", true);
            }
        }

        private static RoomController CreateRoomEncounter(Transform player, Transform[] spawnPoints, UpgradeManager upgradeManager)
        {
            var reward = CreatePrimitive("Room Clear Reward", PrimitiveType.Cylinder, new Vector3(0f, 0.15f, 9f), new Vector3(1.4f, 0.2f, 1.4f));
            reward.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Room Clear Reward Material", new Color(1f, 0.82f, 0.18f));
            reward.SetActive(false);

            var controllerObject = new GameObject("Room Controller");
            var controller = controllerObject.AddComponent<RoomController>();
            controller.Configure(
                player,
                spawnPoints,
                new[]
                {
                    new EnemyWave("Wave 1", 0.45f, new EnemyWaveEntry(EnemyType.Melee, 2)),
                    new EnemyWave("Wave 2", 0.45f, new EnemyWaveEntry(EnemyType.Melee, 2), new EnemyWaveEntry(EnemyType.Ranged, 1)),
                    new EnemyWave("Wave 3", 0.35f, new EnemyWaveEntry(EnemyType.Tank, 1), new EnemyWaveEntry(EnemyType.Ranged, 2))
                },
                reward,
                upgradeManager);

            return controller;
        }

        private static RunProgress CreateRunProgress(RoomController roomController)
        {
            var progressObject = new GameObject("Run Progress");
            var progress = progressObject.AddComponent<RunProgress>();
            progress.Configure(roomController);
            return progress;
        }

        private static void CreateGameHud(Health playerHealth, RoomController roomController, UpgradeManager upgradeManager, RunProgress runProgress)
        {
            var hudObject = new GameObject("Game HUD");
            var hud = hudObject.AddComponent<GameHud>();
            hud.Configure(playerHealth, roomController, upgradeManager, runProgress);
        }

        private static GameOverScreenUI CreateGameOverScreen()
        {
            var screenObject = new GameObject("Game Over Screen UI");
            return screenObject.AddComponent<GameOverScreenUI>();
        }

        private static VictoryScreenUI CreateVictoryScreen()
        {
            var screenObject = new GameObject("Victory Screen UI");
            return screenObject.AddComponent<VictoryScreenUI>();
        }

        private static void CreateRunManager(Health playerHealth, GameOverScreenUI gameOverScreen, VictoryScreenUI victoryScreen, UpgradeManager upgradeManager, RunProgress runProgress)
        {
            var managerObject = new GameObject("Run Manager");
            var runManager = managerObject.AddComponent<RunManager>();
            runManager.Configure(playerHealth, gameOverScreen, victoryScreen, upgradeManager, runProgress);
        }

        private static UpgradeSelectionUI CreateUpgradeSelectionUI()
        {
            var uiObject = new GameObject("Upgrade Selection UI");
            return uiObject.AddComponent<UpgradeSelectionUI>();
        }

        private static UpgradeManager CreateUpgradeManager(PlayerStats playerStats, Health playerHealth, UpgradeData[] upgrades, UpgradeSelectionUI upgradeUi)
        {
            var managerObject = new GameObject("Upgrade Manager");
            var manager = managerObject.AddComponent<UpgradeManager>();
            manager.Configure(playerStats, playerHealth, upgrades, upgradeUi);
            return manager;
        }

        private static UpgradeData[] CreateDefaultUpgradeAssets()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Upgrades"))
            {
                AssetDatabase.CreateFolder("Assets", "Upgrades");
            }

            var upgrades = new[]
            {
                CreateUpgradeAsset(
                    "SharpenedBlade",
                    "Sharpened Blade",
                    "+20% damage.",
                    UpgradeStat.Damage,
                    UpgradeValueMode.PercentOfCurrent,
                    0.2f),

                CreateUpgradeAsset(
                    "SwiftBoots",
                    "Swift Boots",
                    "+10% movement speed.",
                    UpgradeStat.MoveSpeed,
                    UpgradeValueMode.PercentOfCurrent,
                    0.1f),

                CreateUpgradeAsset(
                    "QuickHands",
                    "Quick Hands",
                    "-15% attack cooldown.",
                    UpgradeStat.AttackCooldown,
                    UpgradeValueMode.PercentOfCurrent,
                    -0.15f),

                CreateUpgradeAsset(
                    "ReinforcedHeart",
                    "Reinforced Heart",
                    "+25 max health and full heal.",
                    UpgradeStat.MaxHealth,
                    UpgradeValueMode.Additive,
                    25f),

                CreateUpgradeAsset(
                    "LongReach",
                    "Long Reach",
                    "+0.45 melee attack range.",
                    UpgradeStat.AttackRange,
                    UpgradeValueMode.Additive,
                    0.45f),

                CreateUpgradeAsset(
                    "DashMomentum",
                    "Dash Momentum",
                    "+20% dash speed.",
                    UpgradeStat.DashSpeed,
                    UpgradeValueMode.PercentOfCurrent,
                    0.2f),

                CreateUpgradeAsset(
                    "ShortRecovery",
                    "Short Recovery",
                    "-20% dash cooldown.",
                    UpgradeStat.DashCooldown,
                    UpgradeValueMode.PercentOfCurrent,
                    -0.2f)
            };

            AssetDatabase.SaveAssets();
            return upgrades;
        }

        private static UpgradeData CreateUpgradeAsset(
            string fileName,
            string upgradeName,
            string description,
            UpgradeStat stat,
            UpgradeValueMode mode,
            float value)
        {
            var path = $"Assets/Upgrades/{fileName}.asset";
            var upgrade = AssetDatabase.LoadAssetAtPath<UpgradeData>(path);

            if (upgrade == null)
            {
                upgrade = ScriptableObject.CreateInstance<UpgradeData>();
                AssetDatabase.CreateAsset(upgrade, path);
            }

            upgrade.Configure(upgradeName, description, stat, mode, value);
            EditorUtility.SetDirty(upgrade);
            return upgrade;
        }

        private static Material CreateMaterial(string materialName, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader);

            material.name = materialName;
            material.color = color;
            return material;
        }

        private static void SetObjectReference(Object component, string propertyName, Object value)
        {
            var serializedObject = new SerializedObject(component);
            var property = serializedObject.FindProperty(propertyName);

            if (property == null)
            {
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object component, string propertyName, float value)
        {
            var serializedObject = new SerializedObject(component);
            var property = serializedObject.FindProperty(propertyName);

            if (property == null)
            {
                return;
            }

            property.floatValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object component, string propertyName, bool value)
        {
            var serializedObject = new SerializedObject(component);
            var property = serializedObject.FindProperty(propertyName);

            if (property == null)
            {
                return;
            }

            property.boolValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SaveScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
            EnsureSceneInBuildSettings();
            AssetDatabase.Refresh();
        }

        private static void EnsureSceneInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (var i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == ScenePath)
                {
                    scenes[i] = new EditorBuildSettingsScene(ScenePath, true);
                    EditorBuildSettings.scenes = scenes.ToArray();
                    return;
                }
            }

            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
