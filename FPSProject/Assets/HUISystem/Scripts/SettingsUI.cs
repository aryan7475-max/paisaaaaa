// ---------------------------------------------------------------------------
// SettingsUI.cs
// Handles the Settings menu UI with Graphics, Audio, Controls, and Gameplay tabs.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class SettingsUI : MonoBehaviour
    {
        private VisualElement root;
        private SettingsManager settingsManager;

        // Tab references
        private Button graphicsTab;
        private Button audioTab;
        private Button controlsTab;
        private Button gameplayTab; // Alias for accessibility

        // Panel references
        private Element graphicsPanel;
        private Element audioPanel;
        private Element controlsPanel;
        private Element gameplayPanel;

        // Specific UI elements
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

        private void Awake()
        {
            // Find root element from the menu UXML
            var menuRoot = GetComponentInParent<VisualElement>().Q<VisualElement>("menu-root");
            if (menuRoot != null)
            {
                root = menuRoot.Q<Element>("settings-menu");
            }

            if (root == null)
            {
                // Try to find the settings menu directly in the scene
                root = transform.Find("settings-menu");
            }

            InitializeReferences();
            InitializeListeners();
        }

        private void InitializeReferences()
        {
            if (root == null) return;

            // Tabs
            graphicsTab = root.Q<Button>("tabs.graphics-tab");
            audioTab = root.Q<Button>("tabs.audio-tab");
            controlsTab = root.Q<Button>("tabs.controls-tab");
            gameplayTab = root.Q<Button>("tabs.accessibility-tab");

            // Panels
            graphicsPanel = root.Q<Element>("panels.graphics-panel");
            audioPanel = root.Q<Element>("panels.audio-panel");
            controlsPanel = root.Q<Element>("panels.controls-panel");
            gameplayPanel = root.Q<Element>("panels.accessibility-panel");

            // Graphics elements
            resolutionWidthSlider = root.Q<Slider>("resolution-width");
            resolutionHeightSlider = root.Q<Slider>("resolution-height");
            fullscreenToggle = root.Q<Toggle>("fullscreen-toggle");
            qualitySlider = root.Q<Slider>("quality-level");

            // Audio elements
            masterVolumeSlider = root.Q<Slider>("master-volume");
            musicVolumeSlider = root.Q<Slider>("music-volume");
            sfxVolumeSlider = root.Q<Slider>("sfx-volume");

            // Controls elements
            sensitivitySlider = root.Q<Slider>("mouse-sensitivity");
            invertYToggle = root.Q<Toggle>("invert-y");

            // Gameplay/Accessibility elements
            fovSlider = root.Q<FOVSlider>("fov-slider");
            colorblindToggle = root.Q<Toggle>("colorblind-mode");
            subtitlesToggle = root.Q<Toggle>("subtitles-enabled");
            cameraShakeToggle = root.Q<Toggle>("camera-shake-enabled");
        }

        private void InitializeListeners()
        {
            if (graphicsTab != null) graphicsTab.click += OnGraphicsTab;
            if (audioTab != null) audioTab.click += OnAudioTab;
            if (controlsTab != null) controlsTab.click += OnControlsTab;
            if (gameplayTab != null) gameplayTab.click += OnGameplayTab;

            // Panel visibility
            if (graphicsPanel != null) graphicsPanel.style.display = Display.None;
            if (audioPanel != null) audioPanel.style.display = Display.None;
            if (controlsPanel != null) controlsPanel.style.display = Display.None;
            if (gameplayPanel != null) gameplayPanel.style.display = Display.None;

            // Set initial state - show graphics
            if (graphicsTab != null) graphicsTab.AddToClassList("active");
            if (graphicsPanel != null) graphicsPanel.style.display = Display.Flex;

            // Save button
            var saveButton = root.Q<Button>("back-to-main");
            if (saveButton != null) saveButton.click += OnSaveAndClose;
        }

        private void OnGraphicsTab()
        {
            TogglePanel(graphicsPanel, graphicsTab, audioTab, controlsTab, gameplayTab);
            if (resolutionWidthSlider != null) resolutionWidthSlider.value = settingsManager.Settings.ResolutionWidth;
            if (resolutionHeightSlider != null) resolutionHeightSlider.value = settingsManager.Settings.ResolutionHeight;
            if (fullscreenToggle != null) fullscreenToggle.isOn = settingsManager.Settings.IsFullscreen;
            if (qualitySlider != null) qualitySlider.value = settingsManager.Settings.QualityLevel;
        }

        private void OnAudioTab()
        {
            TogglePanel(audioPanel, audioTab, graphicsTab, controlsTab, gameplayTab);
            if (masterVolumeSlider != null) masterVolumeSlider.value = settingsManager.Settings.MasterVolume;
            if (musicVolumeSlider != null) musicVolumeSlider.value = settingsManager.Settings.MusicVolume;
            if (sfxVolumeSlider != null) sfxVolumeSlider.value = settingsManager.Settings.SFXVolume;
        }

        private void OnControlsTab()
        {
            TogglePanel(controlsPanel, controlsTab, graphicsTab, audioTab, gameplayTab);
            if (sensitivitySlider != null) sensitivitySlider.value = settingsManager.Settings.MouseSensitivity;
            if (invertYToggle != null) invertYToggle.isOn = settingsManager.Settings.InvertY;
        }

        private void OnGameplayTab()
        {
            TogglePanel(gameplayPanel, gameplayTab, graphicsTab, audioTab, controlsTab);
            if (fovSlider != null) fovSlider.value = settingsManager.Settings.FieldOfView;
            if (colorblindToggle != null) colorblindToggle.isOn = settingsManager.Settings.ColorblindMode;
            if (subtitlesToggle != null) subtitlesToggle.isOn = settingsManager.Settings.SubtitlesEnabled;
            if (cameraShakeToggle != null) cameraShakeToggle.isOn = settingsManager.Settings.CameraShakeEnabled;
        }

        private void TogglePanel(Element panel, Button activeTab, Button tab1, Button tab2, Button tab3)
        {
            // Hide all panels
            if (graphicsPanel != null) graphicsPanel.style.display = Display.None;
            if (audioPanel != null) audioPanel.style.display = Display.None;
            if (controlsPanel != null) controlsPanel.style.display = Display.None;
            if (gameplayPanel != null) gameplayPanel.style.display = Display.None;

            // Show selected panel
            if (panel != null) panel.style.display = Display.Flex;

            // Update tab active state
            if (activeTab != null) activeTab.RemoveFromClassList("active");
            if (tab1 != null) tab1.AddToClassList("active"); // This won't work correctly, need to fix
            if (tab2 != null) tab2.AddToClassList("active");
            if (tab3 != null) tab3.AddToClassList("active");

            // Set the correct active tab
            activeTab?.AddToClassList("active");
        }

        private void OnSaveAndClose()
        {
            UpdateSettingsFromUI();
            ApplySettings();
            ChangeMenuState(MenuState.MainMenu);
        }

        private void UpdateSettingsFromUI()
        {
            if (resolutionWidthSlider != null) settingsManager.Settings.ResolutionWidth = Mathf.RoundToInt(resolutionWidthSlider.value);
            if (resolutionHeightSlider != null) settingsManager.Settings.ResolutionHeight = Mathf.RoundToInt(resolutionHeightSlider.value);
            if (fullscreenToggle != null) settingsManager.Settings.IsFullscreen = fullscreenToggle.isOn;
            if (qualitySlider != null) settingsManager.Settings.QualityLevel = Mathf.RoundToInt(qualitySlider.value);
            if (masterVolumeSlider != null) settingsManager.Settings.MasterVolume = masterVolumeSlider.value;
            if (musicVolumeSlider != null) settingsManager.Settings.MusicVolume = musicVolumeSlider.value;
            if (sfxVolumeSlider != null) settingsManager.Settings.SFXVolume = sfxVolumeSlider.value;
            if (sensitivitySlider != null) settingsManager.Settings.MouseSensitivity = sensitivitySlider.value;
            if (invertYToggle != null) settingsManager.Settings.InvertY = invertYToggle.isOn;
            if (fovSlider != null) settingsManager.Settings.FieldOfView = fovSlider.value;
            if (colorblindToggle != null) settingsManager.Settings.ColorblindMode = colorblindToggle.isOn;
            if (subtitlesToggle != null) settingsManager.Settings.SubtitlesEnabled = subtitlesToggle.isOn;
            if (cameraShakeToggle != null) settingsManager.Settings.CameraShakeEnabled = cameraShakeToggle.isOn;
        }

        private void ApplySettings()
        {
            settingsManager.ApplySettings();
        }
    }
}