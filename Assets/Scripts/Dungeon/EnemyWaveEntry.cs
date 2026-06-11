using System;
using RoguelikeArena.Enemies;
using UnityEngine;

namespace RoguelikeArena.Dungeon
{
    [Serializable]
    public struct EnemyWaveEntry
    {
        [SerializeField] private EnemyType enemyType;
        [SerializeField, Min(1)] private int count;

        public EnemyWaveEntry(EnemyType type, int enemyCount)
        {
            enemyType = type;
            count = Mathf.Max(1, enemyCount);
        }

        public EnemyType EnemyType => enemyType;
        public int Count => count;
    }
}
