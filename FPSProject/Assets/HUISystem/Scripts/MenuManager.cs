// ---------------------------------------------------------------------------
// MenuManager.cs
// Manages all game menus: Main Menu, Pause, Settings, Loadout, Stats, Death Screen
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace FPSProject.HUISystem
{
    public enum MenuState
    {
        MainMenu,
        PauseMenu,
        SettingsMenu,
        LoadoutMenu,
        StatsMenu,
        DeathScreen,
        None
    }

    public class MenuManager : MonoBehaviour
    {
        [Header("Menu References")]
        [SerializeField] private VisualElement root;
        [SerializeField] private VisualElement mainMenu;
        [SerializeField] private VisualElement pauseMenu;
        [SerializeField] private VisualElement settingsMenu;
        [SerializeField] private VisualElement loadoutMenu;
        [serializeField] private VisualElement statsMenu;
        [SerializeField] private VisualElement deathScreen;

        [Header("Menu Buttons")]
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button loadoutButton;
        [SerializeField] private Button statsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button pauseSettingsButton;
        [SerializeField] private Button pauseLoadoutButton;
        [SerializeField] private Button exitToMenuButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuFromDeathButton;
        [SerializeField] private Button quitFromDeathButton;

        [Header("Settings References")]
        [SerializeField] private VisualElement graphicsSection;
        [SerializeField] private VisualElement audioSection;
        [SerializeField] private VisualElement controlsSection;
        [SerializeField] private VisualElement accessibilitySection;

        [Header("Graphics Settings")]
        [SerializeField] private int resolutionWidth = 1920;
        [SerializeField] private int resolutionHeight = 1080;
        [SerializeField] private bool isFullscreen = true;
        [SerializeField] private int qualityLevel = 2;

        [Header("Audio Settings")]
        [SerializeField] private float masterVolume = 1.0f;
        [SerializeField] private float musicVolume = 0.8f;
        [SerializeField] private float sfxVolume = 1.0f;

        [Header("Controls Settings")]
        [SerializeField] private float mouseSensitivity = 2.0f;
        [SerializeField] private bool invertY = false;

        [Header("Accessibility Settings")]
        [SerializeField] private float fov = 80f;
        [SerializeField] private bool colorblindMode = false;
        [SerializeField] private bool subtitlesEnabled = true;
        [SerializeField] private bool cameraShakeEnabled = true;

        private GameState currentGameState;
        private MenuState currentMenuState;
        private HUDController hudController;
        private SettingsManager settingsManager;

        // UI Elements for settings
        private Slider resolutionWidthSlider;
        private Slider resolutionHeightSlider;
        private Toggle fullscreenToggle;
        private Slider qualitySlider;
        private Slider masterVolumeSlider;
        private Slider musicVolumeSlider;
        private Slider sfxVolumeSlider;
        private Slider sensitivitySlider;
        private Toggle invertYToggle;
        private FOVSlider fovSlider;
        private Toggle colorblindToggle;
        private Toggle subtitlesToggle;
        private Toggle cameraShakeToggle;

        public event System.Action<MenuState> OnMenuStateChanged;

        private void Awake()
        {
            // Find HUD controller
            hudController = FindObjectOfType<HUDController>();
            settingsManager = FindObjectOfType<SettingsManager>();

            InitializeUI();
            ChangeMenuState(MenuState.MainMenu);
        }

        private void InitializeUI()
        {
            if (root == null) return;

            // Find all buttons and subscribe
            startGameButton = root.Q<Button>("start-game");
            resumeButton = root.Q<Button>("resume");
            settingsButton = root.Q<Button>("settings");
            loadoutButton = root.Q<Button>("loadout");
            statsButton = root.Q<Button>("stats");
            quitButton = root.Q<Button>("quit");

            pauseSettingsButton = root.Q<Button>("pause-settings");
            pauseLoadoutButton = root.Q<Button>("pause-loadout");
            exitToMenuButton = root.Q<Button>("exit-to-menu");
            restartButton = root.Q<Button>("restart");
            mainMenuFromDeathButton = root.Q<Button>("main-menu-from-death");
            quitFromDeathButton = root.Q<Button>("quit-from-death");

            // Settings UI elements
            graphicsSection = root.Q<Element>("graphics-section");
            audioSection = root.Q<Element>("audio-section");
            controlsSection = root.Q<Element>("controls-section");
            accessibilitySection = root.Q<Element>("accessibility-section");

            resolutionWidthSlider = root.Q<Slider>("resolution-width");
            resolutionHeightSlider = root.Q<Slider>("resolution-height");
            fullscreenToggle = root.Q<Toggle>("fullscreen-toggle");
            qualitySlider = root.Q<Slider>("quality-level");
            masterVolumeSlider = root.Q<Slider>("master-volume");
            musicVolumeSlider = root.Q<Slider>("music-volume");
            sfxVolumeSlider = root.Q<Slider>("sfx-volume");
            sensitivitySlider = root.Q<Slider>("mouse-sensitivity");
            invertYToggle = root.Q<Toggle>("invert-y");
            fovSlider = root.Q<FOVSlider>("fov-slider");
            colorblindToggle = root.Q<Toggle>("colorblind-mode");
            subtitlesToggle = root.Q<Toggle>("subtitles-enabled");
            cameraShakeToggle = root.Q<Toggle>("camera-shake-enabled");

            // Subscribe to button clicks
            SubscribeToButtons();

            // Initially hide all menus except main
            HideAllMenus();
            mainMenu.style.display = Display.Flex;
        }

        private void SubscribeToButtons()
        {
            if (startGameButton != null)
                startGameButton.clicked += OnStartGame;

            if (resumeButton != null)
                resumeButton.clicked += OnResumeGame;

            if (settingsButton != null)
                settingsButton.clicked += OnOpenSettings;

            if (loadoutButton != null)
                loadoutButton.clicked += OnOpenLoadout;

            if (statsButton != null)
                statsButton.clicked += OnOpenStats;

            if (quitButton != null)
                quitButton.clicked += OnQuitGame;

            if (pauseSettingsButton != null)
                pauseSettingsButton.clicked += OnOpenSettings;

            if (pauseLoadoutButton != null)
                pauseLoadoutButton.clicked += OnOpenLoadout;

            if (exitToMenuButton != null)
                exitToMenuButton.clicked += OnExitToMenu;

            if (restartButton != null)
                restartButton.clicked += OnRestartLevel;

            if (mainMenuFromDeathButton != null)
                mainMenuFromDeathButton.clicked += OnMainMenuFromDeath;

            if (quitFromDeathButton != null)
                quitFromDeathButton.clicked += OnQuitFromDeath;
        }

        private void HideAllMenus()
        {
            if (mainMenu != null) mainMenu.style.display = Display.None;
            if (pauseMenu != null) pauseMenu.style.display = Display.None;
            if (settingsMenu != null) settingsMenu.style.display = Display.None;
            if (loadoutMenu != null) loadoutMenu.style.display = Display.None;
            if (statsMenu != null) statsMenu.style.display = Display.None;
            if (deathScreen != null) deathScreen.style.display = Display.None;
        }

        public void ChangeMenuState(MenuState newState)
        {
            if (currentMenuState == newState) return;

            HideAllMenus();

            currentMenuState = newState;

            switch (newState)
            {
                case MenuState.MainMenu:
                    if (mainMenu != null) mainMenu.style.display = Display.Flex;
                    break;
                case MenuState.PauseMenu:
                    if (pauseMenu != null) pauseMenu.style.display = Display.Flex;
                    if (hudController != null) hudController.Hide();
                    break;
                case MenuState.SettingsMenu:
                    if (settingsMenu != null) settingsMenu.style.display = Display.Flex;
                    UpdateSettingsUI();
                    break;
                case MenuState.LoadoutMenu:
                    if (loadoutMenu != null) loadoutMenu.style.display = Display.Flex;
                    break;
                case MenuState.StatsMenu:
                    if (statsMenu != null) statsMenu.style.display = Display.Flex;
                    UpdateStatsUI();
                    break;
                case MenuState.DeathScreen:
                    if (deathScreen != null) deathScreen.style.display = Display.Flex;
                    break;
            }

            OnMenuStateChanged?.Invoke(newState);
        }

        private void UpdateSettingsUI()
        {
            if (resolutionWidthSlider != null)
                resolutionWidthSlider.value = resolutionWidth;
            if (resolutionHeightSlider != null)
                resolutionHeightSlider.value = resolutionHeight;
            if (fullscreenToggle != null)
                fullscreenToggle.isOn = isFullscreen;
            if (qualitySlider != null)
                qualitySlider.value = qualityLevel;
            if (masterVolumeSlider != null)
                masterVolumeSlider.value = masterVolume;
            if (musicVolumeSlider != null)
                musicVolumeSlider.value = musicVolume;
            if (sfxVolumeSlider != null)
                sfxVolumeSlider.value = sfxVolume;
            if (sensitivitySlider != null)
                sensitivitySlider.value = mouseSensitivity;
            if (invertYToggle != null)
                invertYToggle.isOn = invertY;
            if (fovSlider != null)
                fovSlider.value = fov;
            if (colorblindToggle != null)
                colorblindToggle.isOn = colorblindMode;
            if (subtitlesToggle != null)
                subtitlesToggle.isOn = subtitlesEnabled;
            if (cameraShakeToggle != null)
                cameraShakeToggle.isOn = cameraShakeEnabled;
        }

        private void UpdateSettingsFromUI()
        {
            if (resolutionWidthSlider != null) resolutionWidth = Mathf.RoundToInt(resolutionWidthSlider.value);
            if (resolutionHeightSlider != null) resolutionHeight = Mathf.RoundToInt(resolutionHeightSlider.value);
            if (fullscreenToggle != null) isFullscreen = fullscreenToggle.isOn;
            if (qualitySlider != null) qualityLevel = Mathf.RoundToInt(qualitySlider.value);
            if (masterVolumeSlider != null) masterVolume = masterVolumeSlider.value;
            if (musicVolumeSlider != null) musicVolume = musicVolumeSlider.value;
            if (sfxVolumeSlider != null) sfxVolume = sfxVolumeSlider.value;
            if (sensitivitySlider != null) mouseSensitivity = sensitivitySlider.value;
            if (invertYToggle != null) invertY = invertYToggle.isOn;
            if (fovSlider != null) fov = fovSlider.value;
            if (colorblindToggle != null) colorblindMode = colorblindToggle.isOn;
            if (subtitlesToggle != null) subtitlesEnabled = subtitlesToggle.isOn;
            if (cameraShakeToggle != null) cameraShakeEnabled = cameraShakeToggle.isOn;

            // Apply settings
            ApplySettings();
        }

        private void ApplySettings()
        {
            // Apply to Screen
            Screen.SetResolution(resolutionWidth, resolutionHeight, isFullscreen);
            QualitySettings.SetQualityLevel(qualityLevel);
            QualitySettings.vSyncCount = cameraShakeEnabled ? 1 : 0;

            // Apply to Audio
            if (AudioListener != null) AudioListener.volume = masterVolume;

            // Save settings
            settingsManager?.SaveSettings();
        }

        private void UpdateStatsUI()
        {
            // Show progression stats
            var progression = FindObjectOfType<ProgressionSystem>();
            if (progression != null)
            {
                // Could display level, XP, unlocked items, etc.
            }
        }

        #region Button Handlers

        private void OnStartGame()
        {
            ChangeMenuState(MenuState.None);
            // Start the first level
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameManager.GameState.Playing);
            }
        }

        private void OnResumeGame()
        {
            ChangeMenuState(MenuState.None);
            if (hudController != null) hudController.InitializeHUD();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameManager.GameState.Playing);
            }
        }

        private void OnOpenSettings()
        {
            ChangeMenuState(MenuState.SettingsMenu);
        }

        private void OnOpenLoadout()
        {
            ChangeMenuState(MenuState.LoadoutMenu);
        }

        private void OnOpenStats()
        {
            ChangeMenuState(MenuState.StatsMenu);
        }

        private void OnQuitGame()
        {
            Application.Quit();
        }

        private void OnOpenPauseMenu()
        {
            ChangeMenuState(MenuState.PauseMenu);
            if (hudController != null) hudController.Hide();
        }

        private void OnPauseSettings()
        {
            // Keep pause menu open, just update settings visibility
            UpdateSettingsUI();
        }

        private void OnPauseLoadout()
        {
            // Keep pause menu open, just update loadout visibility
        }

        private void OnExitToMenu()
        {
            ChangeMenuState(MenuState.MainMenu);
            // Reset game state
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameManager.GameState.MainMenu);
            }
        }

        private void OnRestartLevel()
        {
            ChangeMenuState(MenuState.MainMenu);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartLevel();
            }
        }

        private void OnMainMenuFromDeath()
        {
            ChangeMenuState(MenuState.MainMenu);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameManager.GameState.MainMenu);
            }
        }

        private void OnQuitFromDeath()
        {
            Application.Quit();
        }

        #endregion
    }
}