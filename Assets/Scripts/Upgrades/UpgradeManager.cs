using System;
using System.Collections.Generic;
using RoguelikeArena.Combat;
using RoguelikeArena.Player;
using UnityEngine;

namespace RoguelikeArena.Upgrades
{
    public sealed class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private Health playerHealth;
        [SerializeField] private UpgradeSelectionUI selectionUI;
        [SerializeField] private List<UpgradeData> availableUpgrades = new List<UpgradeData>();
        [SerializeField, Min(1)] private int optionsPerSelection = 3;
        [SerializeField] private bool pauseGameWhileChoosing = true;

        private readonly List<UpgradeData> rolledOptions = new List<UpgradeData>();
        private float previousTimeScale = 1f;
        private bool isChoosing;

        public event Action<UpgradeData> UpgradeSelected;

        public bool IsChoosing => isChoosing;

        private void Awake()
        {
            if (playerStats == null)
            {
                playerStats = FindFirstObjectByType<PlayerStats>();
            }

            if (playerHealth == null && playerStats != null)
            {
                playerHealth = playerStats.GetComponent<Health>();
            }

            if (selectionUI == null)
            {
                selectionUI = FindFirstObjectByType<UpgradeSelectionUI>();
            }
        }

        public void Configure(PlayerStats stats, Health health, IReadOnlyList<UpgradeData> upgrades, UpgradeSelectionUI ui)
        {
            playerStats = stats;
            playerHealth = health;
            selectionUI = ui;
            availableUpgrades = new List<UpgradeData>(upgrades);
        }

        public void ShowUpgradeSelection()
        {
            if (isChoosing || availableUpgrades.Count == 0 || selectionUI == null)
            {
                return;
            }

            RollOptions();

            if (rolledOptions.Count == 0)
            {
                return;
            }

            isChoosing = true;

            if (pauseGameWhileChoosing)
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }

            selectionUI.Show(rolledOptions, SelectUpgrade);
        }

        private void RollOptions()
        {
            rolledOptions.Clear();

            var pool = new List<UpgradeData>();
            for (var i = 0; i < availableUpgrades.Count; i++)
            {
                if (availableUpgrades[i] != null)
                {
                    pool.Add(availableUpgrades[i]);
                }
            }

            var optionCount = Mathf.Min(optionsPerSelection, pool.Count);
            for (var i = 0; i < optionCount; i++)
            {
                var index = Random.Range(0, pool.Count);
                rolledOptions.Add(pool[index]);
                pool.RemoveAt(index);
            }
        }

        private void SelectUpgrade(UpgradeData upgrade)
        {
            if (upgrade != null)
            {
                upgrade.Apply(playerStats, playerHealth);
                Debug.Log($"Selected upgrade: {upgrade.DisplayName}", this);
            }

            selectionUI.Hide();

            if (pauseGameWhileChoosing)
            {
                Time.timeScale = previousTimeScale;
            }

            isChoosing = false;

            if (upgrade != null)
            {
                UpgradeSelected?.Invoke(upgrade);
            }
        }
    }
}
