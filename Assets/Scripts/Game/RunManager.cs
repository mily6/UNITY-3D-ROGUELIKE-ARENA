using RoguelikeArena.Combat;
using RoguelikeArena.UI;
using RoguelikeArena.Upgrades;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RoguelikeArena.Game
{
    public sealed class RunManager : MonoBehaviour
    {
        [SerializeField] private Health playerHealth;
        [SerializeField] private GameOverScreenUI gameOverScreen;
        [SerializeField] private VictoryScreenUI victoryScreen;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private RunProgress runProgress;
        [SerializeField] private bool pauseOnGameOver = true;

        private bool runEnded;
        private float previousTimeScale = 1f;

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

            if (gameOverScreen == null)
            {
                gameOverScreen = FindFirstObjectByType<GameOverScreenUI>();
            }

            if (victoryScreen == null)
            {
                victoryScreen = FindFirstObjectByType<VictoryScreenUI>();
            }

            if (upgradeManager == null)
            {
                upgradeManager = FindFirstObjectByType<UpgradeManager>();
            }

            if (runProgress == null)
            {
                runProgress = FindFirstObjectByType<RunProgress>();
            }
        }

        private void OnEnable()
        {
            if (playerHealth != null)
            {
                playerHealth.Died += OnPlayerDied;
            }

            if (upgradeManager != null)
            {
                upgradeManager.UpgradeSelected += OnUpgradeSelected;
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.Died -= OnPlayerDied;
            }

            if (upgradeManager != null)
            {
                upgradeManager.UpgradeSelected -= OnUpgradeSelected;
            }
        }

        public void Configure(Health health, GameOverScreenUI failureScreen, VictoryScreenUI successScreen, UpgradeManager manager, RunProgress progress)
        {
            if (playerHealth != null)
            {
                playerHealth.Died -= OnPlayerDied;
            }

            if (upgradeManager != null)
            {
                upgradeManager.UpgradeSelected -= OnUpgradeSelected;
            }

            playerHealth = health;
            gameOverScreen = failureScreen;
            victoryScreen = successScreen;
            upgradeManager = manager;
            runProgress = progress;

            if (!isActiveAndEnabled)
            {
                return;
            }

            if (playerHealth != null)
            {
                playerHealth.Died += OnPlayerDied;
            }

            if (upgradeManager != null)
            {
                upgradeManager.UpgradeSelected += OnUpgradeSelected;
            }
        }

        private void OnPlayerDied(DamageInfo damageInfo)
        {
            if (runEnded)
            {
                return;
            }

            runEnded = true;
            previousTimeScale = Time.timeScale;

            if (pauseOnGameOver)
            {
                Time.timeScale = 0f;
            }

            if (gameOverScreen != null)
            {
                gameOverScreen.Show(RestartRun);
            }
        }

        private void OnUpgradeSelected(UpgradeData upgrade)
        {
            if (runEnded)
            {
                return;
            }

            runEnded = true;
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            if (victoryScreen != null)
            {
                var roomsCleared = runProgress != null ? runProgress.RoomsCleared : 1;
                var bestRoomsCleared = runProgress != null ? runProgress.BestRoomsCleared : roomsCleared;
                victoryScreen.Show(RestartRun, roomsCleared, bestRoomsCleared);
            }
        }

        private void RestartRun()
        {
            Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;

            var activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex >= 0)
            {
                SceneManager.LoadScene(activeScene.buildIndex);
                return;
            }

            SceneManager.LoadScene(activeScene.name);
        }
    }
}
