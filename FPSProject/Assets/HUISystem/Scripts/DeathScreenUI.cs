// ---------------------------------------------------------------------------
// DeathScreenUI.cs
// Displays the death screen with stats and retry/load checkpoint/quit options.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;
using GameCore;

namespace FPSProject.HUISystem
{
    public class DeathScreenUI : MonoBehaviour
    {
        private VisualElement root;
        private HUDController hudController;
        private GameManager gameManager;
        private LevelManager levelManager;
        private ProgressionSystem progressionSystem;

        // Death screen stats
        private int finalScore;
        private int kills;

        private void Awake()
        {
            // Find root from menu
            var menuRoot = GetComponentInParent<VisualElement>().Q<VisualElement>("menu-root");
            if (menuRoot != null)
            {
                root = menuRoot.Q<Element>("death-screen");
            }

            if (root == null)
            {
                root = transform.Find("death-screen");
            }

            // Get references to other systems
            hudController = FindObjectOfType<HUDController>();
            gameManager = FindObjectOfType<GameManager>();
            levelManager = FindObjectOfType<LevelManager>();
            progressionSystem = FindObjectOfType<ProgressionSystem>();

            InitializeReferences();
            UpdateDeathScreenStats();
        }

        private void InitializeReferences()
        {
            if (root == null) return;

            // Buttons
            var restartButton = root.Q<Button>("restart");
            var mainMenuButton = root.Q<Button>("main-menu");
            var quitButton = root.Q<Button>("quit-from-death");

            if (restartButton != null) restartButton.clicked += OnRestart;
            if (mainMenuButton != null) mainMenuButton.clicked += OnMainMenu;
            if (quitButton != null) quitButton.clicked += OnQuit;
        }

        private void UpdateDeathScreenStats()
        {
            if (root == null) return;

            // Calculate final score from level manager
            if (levelManager != null)
            {
                finalScore = levelManager.CalculateFinalScore();
            }
            else
            {
                finalScore = 0;
            }

            // Count kills
            if (levelManager != null)
            {
                kills = levelManager.CurrentKills;
            }
            else
            {
                kills = 0;
            }

            // Update UI labels
            var finalScoreLabel = root.Q<Label>("final-score");
            var killsLabel = root.Q<Label>("kills");

            if (finalScoreLabel != null) finalScoreLabel.text = $"Final Score: {finalScore}";
            if (killsLabel != null) killsLabel.text = $"Kills: {kills}";
        }

        private void OnRestart()
        {
            // Reset game state and restart level
            if (gameManager != null)
            {
                gameManager.RestartLevel();
            }
            else
            {
                // Fallback: reload current scene
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

            // Hide death screen
            if (root != null) root.style.display = Display.None;

            // Show HUD
            if (hudController != null)
            {
                hudController.InitializeHUD();
            }
        }

        private void OnMainMenu()
        {
            // Return to main menu
            if (gameManager != null)
            {
                gameManager.ChangeState(GameManager.GameState.MainMenu);
            }

            // Hide death screen
            if (root != null) root.style.display = Display.None;

            // Show main menu
            var menuManager = FindObjectOfType<MenuManager>();
            if (menuManager != null)
            {
                menuManager.ChangeMenuState(MenuState.MainMenu);
            }
        }

        private void OnQuit()
        {
            Application.Quit();
        }
    }
}