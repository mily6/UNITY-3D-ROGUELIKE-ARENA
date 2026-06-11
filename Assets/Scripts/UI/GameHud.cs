using RoguelikeArena.Combat;
using RoguelikeArena.Dungeon;
using RoguelikeArena.Game;
using RoguelikeArena.Upgrades;
using UnityEngine;

namespace RoguelikeArena.UI
{
    public sealed class GameHud : MonoBehaviour
    {
        [SerializeField] private Health playerHealth;
        [SerializeField] private RoomController roomController;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private RunProgress runProgress;
        [SerializeField] private Vector2 margin = new Vector2(18f, 18f);
        [SerializeField, Min(0.1f)] private float messageDuration = 2.5f;

        private float currentHealth;
        private float maxHealth = 1f;
        private string message;
        private float messageTimer;
        private bool subscribed;

        private void Awake()
        {
            if (playerHealth == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerHealth = player.GetComponent<Health>();
                }
            }

            if (roomController == null)
            {
                roomController = FindFirstObjectByType<RoomController>();
            }

            if (upgradeManager == null)
            {
                upgradeManager = FindFirstObjectByType<UpgradeManager>();
            }

            if (runProgress == null)
            {
                runProgress = FindFirstObjectByType<RunProgress>();
            }

            Subscribe();
        }

        private void Start()
        {
            CacheHealth();
            Subscribe();
        }

        private void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.unscaledDeltaTime;
            }
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        public void Configure(Health health, RoomController controller, UpgradeManager manager, RunProgress progress)
        {
            Unsubscribe();
            playerHealth = health;
            roomController = controller;
            upgradeManager = manager;
            runProgress = progress;
            CacheHealth();
            Subscribe();
        }

        private void OnGUI()
        {
            DrawStatsPanel();
            DrawMessage();
        }

        private void DrawStatsPanel()
        {
            var rect = new Rect(margin.x, margin.y, 280f, 166f);
            GUILayout.BeginArea(rect, GUI.skin.window);
            GUILayout.Label("3D Roguelike Arena");
            DrawHealthBar();

            if (roomController != null)
            {
                GUILayout.Label($"Room: {roomController.State}");
                GUILayout.Label($"Wave: {roomController.CurrentWaveNumber}/{roomController.TotalWaveCount}");
                GUILayout.Label($"Enemies alive: {roomController.AliveEnemyCount}");
            }

            if (runProgress != null)
            {
                GUILayout.Label($"Rooms cleared: {runProgress.RoomsCleared}");
                GUILayout.Label($"Best run: {runProgress.BestRoomsCleared}");
            }

            GUILayout.EndArea();
        }

        private void DrawHealthBar()
        {
            var safeMaxHealth = Mathf.Max(1f, maxHealth);
            var healthPercent = Mathf.Clamp01(currentHealth / safeMaxHealth);

            GUILayout.Label($"HP: {currentHealth:0}/{safeMaxHealth:0}");
            var barRect = GUILayoutUtility.GetRect(240f, 18f);
            GUI.Box(barRect, GUIContent.none);

            var fillRect = new Rect(barRect.x + 2f, barRect.y + 2f, (barRect.width - 4f) * healthPercent, barRect.height - 4f);
            var previousColor = GUI.color;
            GUI.color = Color.Lerp(new Color(0.85f, 0.15f, 0.12f), new Color(0.15f, 0.85f, 0.25f), healthPercent);
            GUI.Box(fillRect, GUIContent.none);
            GUI.color = previousColor;
        }

        private void DrawMessage()
        {
            if (messageTimer <= 0f || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };

            var rect = new Rect(Screen.width * 0.5f - 260f, 70f, 520f, 58f);
            GUI.Label(rect, message, style);
        }

        private void CacheHealth()
        {
            if (playerHealth == null)
            {
                return;
            }

            currentHealth = playerHealth.CurrentHealth;
            maxHealth = playerHealth.MaxHealth;
        }

        private void Subscribe()
        {
            if (subscribed)
            {
                return;
            }

            if (playerHealth != null)
            {
                playerHealth.HealthChanged += OnHealthChanged;
            }

            if (roomController != null)
            {
                roomController.WaveStarted += OnWaveStarted;
                roomController.WaveCleared += OnWaveCleared;
                roomController.RoomCleared += OnRoomCleared;
            }

            if (upgradeManager != null)
            {
                upgradeManager.UpgradeSelected += OnUpgradeSelected;
            }

            subscribed = playerHealth != null || roomController != null || upgradeManager != null;
        }

        private void Unsubscribe()
        {
            if (!subscribed)
            {
                return;
            }

            if (playerHealth != null)
            {
                playerHealth.HealthChanged -= OnHealthChanged;
            }

            if (roomController != null)
            {
                roomController.WaveStarted -= OnWaveStarted;
                roomController.WaveCleared -= OnWaveCleared;
                roomController.RoomCleared -= OnRoomCleared;
            }

            if (upgradeManager != null)
            {
                upgradeManager.UpgradeSelected -= OnUpgradeSelected;
            }

            subscribed = false;
        }

        private void OnHealthChanged(float health, float maximumHealth)
        {
            currentHealth = health;
            maxHealth = maximumHealth;
        }

        private void OnWaveStarted(int waveNumber)
        {
            var totalWaves = roomController != null ? roomController.TotalWaveCount : waveNumber;
            ShowMessage($"Wave {waveNumber}/{totalWaves}");
        }

        private void OnWaveCleared(int waveNumber)
        {
            ShowMessage($"Wave {waveNumber} cleared");
        }

        private void OnRoomCleared()
        {
            ShowMessage("Room cleared");
        }

        private void OnUpgradeSelected(UpgradeData upgrade)
        {
            if (upgrade != null)
            {
                ShowMessage($"Upgrade selected: {upgrade.DisplayName}");
            }
        }

        private void ShowMessage(string text)
        {
            message = text;
            messageTimer = messageDuration;
        }
    }
}
