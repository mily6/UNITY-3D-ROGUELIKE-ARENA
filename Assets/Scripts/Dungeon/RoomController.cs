using System;
using System.Collections;
using System.Collections.Generic;
using RoguelikeArena.Combat;
using RoguelikeArena.Enemies;
using RoguelikeArena.Upgrades;
using UnityEngine;

namespace RoguelikeArena.Dungeon
{
    public sealed class RoomController : MonoBehaviour
    {
        public enum RoomState
        {
            Waiting,
            Spawning,
            Combat,
            Cleared
        }

        [Header("Room")]
        [SerializeField] private bool startOnPlay = true;
        [SerializeField] private bool logState = true;
        [SerializeField, Min(0f)] private float delayBetweenWaves = 1.25f;

        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
        [SerializeField] private GameObject clearRewardMarker;
        [SerializeField] private UpgradeManager upgradeManager;

        [Header("Waves")]
        [SerializeField] private List<EnemyWave> waves = new List<EnemyWave>();

        private readonly HashSet<Health> aliveEnemies = new HashSet<Health>();
        private Transform spawnedEnemiesRoot;
        private Coroutine encounterRoutine;
        private int currentWaveIndex = -1;

        public event Action<int> WaveStarted;
        public event Action<int> WaveCleared;
        public event Action RoomCleared;

        public RoomState State { get; private set; } = RoomState.Waiting;
        public int AliveEnemyCount => aliveEnemies.Count;
        public int CurrentWaveNumber => currentWaveIndex + 1;
        public int TotalWaveCount => waves.Count;

        private void Awake()
        {
            if (clearRewardMarker != null)
            {
                clearRewardMarker.SetActive(false);
            }
        }

        private void Start()
        {
            if (player == null)
            {
                var playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                {
                    player = playerObject.transform;
                }
            }

            if (startOnPlay)
            {
                StartRoom();
            }
        }

        public void Configure(Transform playerTarget, IReadOnlyList<Transform> points, IReadOnlyList<EnemyWave> enemyWaves, GameObject rewardMarker, UpgradeManager manager)
        {
            player = playerTarget;
            clearRewardMarker = rewardMarker;
            upgradeManager = manager;
            spawnPoints = new List<Transform>(points);
            waves = new List<EnemyWave>(enemyWaves);
        }

        public void StartRoom()
        {
            if (encounterRoutine != null || State != RoomState.Waiting)
            {
                return;
            }

            encounterRoutine = StartCoroutine(RunEncounter());
        }

        private IEnumerator RunEncounter()
        {
            if (player == null || spawnPoints.Count == 0 || waves.Count == 0)
            {
                Log("Room cannot start. Missing player, spawn points, or waves.");
                encounterRoutine = null;
                yield break;
            }

            spawnedEnemiesRoot = new GameObject("Spawned Enemies").transform;
            SetState(RoomState.Spawning);

            for (currentWaveIndex = 0; currentWaveIndex < waves.Count; currentWaveIndex++)
            {
                yield return SpawnWave(waves[currentWaveIndex]);
                SetState(RoomState.Combat);

                yield return new WaitUntil(() => aliveEnemies.Count == 0);
                WaveCleared?.Invoke(currentWaveIndex + 1);
                Log($"Wave {currentWaveIndex + 1}/{waves.Count} cleared.");

                if (currentWaveIndex < waves.Count - 1)
                {
                    yield return new WaitForSeconds(delayBetweenWaves);
                    SetState(RoomState.Spawning);
                }
            }

            SetState(RoomState.Cleared);

            if (clearRewardMarker != null)
            {
                clearRewardMarker.SetActive(true);
            }

            RoomCleared?.Invoke();
            if (upgradeManager != null)
            {
                upgradeManager.ShowUpgradeSelection();
            }

            encounterRoutine = null;
        }

        private IEnumerator SpawnWave(EnemyWave wave)
        {
            WaveStarted?.Invoke(currentWaveIndex + 1);
            Log($"Starting {wave.WaveName} ({currentWaveIndex + 1}/{waves.Count}).");

            var spawnIndex = 0;
            for (var i = 0; i < wave.Enemies.Count; i++)
            {
                var entry = wave.Enemies[i];

                for (var count = 0; count < entry.Count; count++)
                {
                    var spawnPoint = spawnPoints[spawnIndex % spawnPoints.Count];
                    spawnIndex++;

                    SpawnEnemy(entry.EnemyType, spawnPoint.position);

                    if (wave.SpawnInterval > 0f)
                    {
                        yield return new WaitForSeconds(wave.SpawnInterval);
                    }
                }
            }
        }

        private void SpawnEnemy(EnemyType enemyType, Vector3 position)
        {
            var enemy = EnemyFactory.CreateEnemy(enemyType, position, player, spawnedEnemiesRoot);

            if (enemy.TryGetComponent<Health>(out var health))
            {
                aliveEnemies.Add(health);
                health.Died += OnEnemyDied;
            }
        }

        private void OnEnemyDied(DamageInfo damageInfo)
        {
            var deadEnemies = new List<Health>();

            foreach (var enemy in aliveEnemies)
            {
                if (enemy == null || !enemy.IsAlive)
                {
                    deadEnemies.Add(enemy);
                }
            }

            for (var i = 0; i < deadEnemies.Count; i++)
            {
                if (deadEnemies[i] != null)
                {
                    deadEnemies[i].Died -= OnEnemyDied;
                }

                aliveEnemies.Remove(deadEnemies[i]);
            }
        }

        private void SetState(RoomState nextState)
        {
            State = nextState;
            Log($"Room state: {State}. Alive enemies: {aliveEnemies.Count}.");
        }

        private void Log(string message)
        {
            if (logState)
            {
                Debug.Log(message, this);
            }
        }
    }
}
