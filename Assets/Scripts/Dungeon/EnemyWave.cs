using System;
using System.Collections.Generic;
using RoguelikeArena.Enemies;
using UnityEngine;

namespace RoguelikeArena.Dungeon
{
    [Serializable]
    public sealed class EnemyWave
    {
        [SerializeField] private string waveName = "Wave";
        [SerializeField, Min(0f)] private float spawnInterval = 0.35f;
        [SerializeField] private List<EnemyWaveEntry> enemies = new List<EnemyWaveEntry>();

        public EnemyWave()
        {
        }

        public EnemyWave(string name, float interval, params EnemyWaveEntry[] entries)
        {
            waveName = name;
            spawnInterval = Mathf.Max(0f, interval);
            enemies = new List<EnemyWaveEntry>(entries);
        }

        public string WaveName => waveName;
        public float SpawnInterval => spawnInterval;
        public IReadOnlyList<EnemyWaveEntry> Enemies => enemies;
    }
}
