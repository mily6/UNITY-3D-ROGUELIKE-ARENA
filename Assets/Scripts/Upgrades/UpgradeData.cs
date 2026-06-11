using RoguelikeArena.Combat;
using RoguelikeArena.Player;
using UnityEngine;

namespace RoguelikeArena.Upgrades
{
    [CreateAssetMenu(menuName = "Roguelike Arena/Upgrade", fileName = "UpgradeData")]
    public sealed class UpgradeData : ScriptableObject
    {
        [SerializeField] private string displayName = "Upgrade";
        [SerializeField, TextArea] private string description = "Upgrade description.";
        [SerializeField] private Sprite icon;
        [SerializeField] private UpgradeStat stat;
        [SerializeField] private UpgradeValueMode valueMode = UpgradeValueMode.Additive;
        [SerializeField] private float value;

        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public UpgradeStat Stat => stat;
        public UpgradeValueMode ValueMode => valueMode;
        public float Value => value;

        public void Configure(string upgradeName, string upgradeDescription, UpgradeStat targetStat, UpgradeValueMode mode, float modifierValue)
        {
            displayName = upgradeName;
            description = upgradeDescription;
            stat = targetStat;
            valueMode = mode;
            value = modifierValue;
        }

        public void Apply(PlayerStats playerStats, Health playerHealth)
        {
            if (playerStats == null)
            {
                return;
            }

            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                    playerStats.AddMaxHealth(CalculateAmount(playerStats.MaxHealth));
                    if (playerHealth != null)
                    {
                        playerHealth.SetMaxHealth(playerStats.MaxHealth, true);
                    }
                    break;

                case UpgradeStat.Damage:
                    playerStats.AddDamage(CalculateAmount(playerStats.Damage));
                    break;

                case UpgradeStat.MoveSpeed:
                    playerStats.AddMoveSpeed(CalculateAmount(playerStats.MoveSpeed));
                    break;

                case UpgradeStat.AttackCooldown:
                    playerStats.AddAttackCooldown(CalculateAmount(playerStats.AttackCooldown));
                    break;

                case UpgradeStat.AttackRange:
                    playerStats.AddAttackRange(CalculateAmount(playerStats.AttackRange));
                    break;

                case UpgradeStat.DashSpeed:
                    playerStats.AddDashSpeed(CalculateAmount(playerStats.DashSpeed));
                    break;

                case UpgradeStat.DashCooldown:
                    playerStats.AddDashCooldown(CalculateAmount(playerStats.DashCooldown));
                    break;

                case UpgradeStat.Knockback:
                    playerStats.AddKnockback(CalculateAmount(playerStats.Knockback));
                    break;
            }
        }

        private float CalculateAmount(float currentValue)
        {
            return valueMode == UpgradeValueMode.PercentOfCurrent ? currentValue * value : value;
        }
    }
}
