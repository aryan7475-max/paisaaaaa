// ---------------------------------------------------------------------------
// SettingsManager.cs
// ---------------------------------------------------------------------------
// Manages and persists graphics, audio, controls, and accessibility settings.
// ---------------------------------------------------------------------------

using System;
using System.IO;
using UnityEngine;

namespace GameCore
{
    [Serializable]
    public class GameSettingsData
    {
        // Graphics
        public int ResolutionWidth = 1920;
        public int ResolutionHeight = 1080;
        public bool IsFullscreen = true;
        public int QualityLevel = 2;
        public bool VSyncEnabled = true;

        // Audio
        public float MasterVolume = 1.0f;
        public float MusicVolume = 0.8f;
        public float SFXVolume = 1.0f;

        // Controls
        public float MouseSensitivity = 2.0f;
        public bool InvertY = false;

        // Accessibility
        public float FieldOfView = 80f;
        public bool ColorblindMode = false;
        public bool SubtitlesEnabled = true;
        public bool CameraShakeEnabled = true;
    }

    [DisallowMultipleComponent]
    public sealed class SettingsManager : MonoBehaviour
    {
        private static SettingsManager _instance;
        public static SettingsManager Instance => _instance;

        private GameSettingsData _settings = new GameSettingsData();
        private string SettingsFilePath => Path.Combine(Application.persistentDataPath, "settings.json");

        public GameSettingsData Settings => _settings;

        public event Action OnSettingsApplied;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSettings();
        }

        public void SaveSettings()
        {
            try
            {
                string json = JsonUtility.ToJson(_settings, true);
                File.WriteAllText(SettingsFilePath, json);
                Debug.Log("Settings saved to " + SettingsFilePath);
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to save settings: " + ex.Message);
            }
        }

        public void LoadSettings()
        {
            if (File.Exists(SettingsFilePath))
            {
                try
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    _settings = JsonUtility.FromJson<GameSettingsData>(json);
                    Debug.Log("Settings loaded from " + SettingsFilePath);
                }
                catch (Exception ex)
                {
                    Debug.LogError("Failed to load settings: " + ex.Message);
                    _settings = new GameSettingsData();
                }
            }
            else
            {
                _settings = new GameSettingsData();
                SaveSettings();
            }

            ApplySettings();
        }

        public void ApplySettings()
        {
            // Apply Graphics
            Screen.SetResolution(_settings.ResolutionWidth, _settings.ResolutionHeight, _settings.IsFullscreen);
            QualitySettings.SetQualityLevel(_settings.QualityLevel);
            QualitySettings.vSyncCount = _settings.VSyncEnabled ? 1 : 0;

            // Apply Audio
            AudioListener.volume = _settings.MasterVolume;

            // Apply Accessibility / FOV / Camera if needed
            // (Can broadcast or notify listeners)

            OnSettingsApplied?.Invoke();
        }

        public void UpdateGraphics(int width, int height, bool fullscreen, int quality, bool vsync)
        {
            _settings.ResolutionWidth = width;
            _settings.ResolutionHeight = height;
            _settings.IsFullscreen = fullscreen;
            _settings.QualityLevel = quality;
            _settings.VSyncEnabled = vsync;
            ApplySettings();
            SaveSettings();
        }

        public void UpdateAudio(float master, float music, float sfx)
        {
            _settings.MasterVolume = Mathf.Clamp01(master);
            _settings.MusicVolume = Mathf.Clamp01(music);
            _settings.SFXVolume = Mathf.Clamp01(sfx);
            ApplySettings();
            SaveSettings();
        }

        public void UpdateControls(float sensitivity, bool invertY)
        {
            _settings.MouseSensitivity = sensitivity;
            _settings.InvertY = invertY;
            SaveSettings();
        }

        public void UpdateAccessibility(float fov, bool colorblind, bool subtitles, bool cameraShake)
        {
            _settings.FieldOfView = Mathf.Clamp(fov, 60f, 120f);
            _settings.ColorblindMode = colorblind;
            _settings.SubtitlesEnabled = subtitles;
            _settings.CameraShakeEnabled = cameraShake;
            SaveSettings();
        }
    }
}
