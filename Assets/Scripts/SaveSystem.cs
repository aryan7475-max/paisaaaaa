// ---------------------------------------------------------------------------
// SaveSystem.cs
// ---------------------------------------------------------------------------
// Handles auto-save, manual save, checkpoint system, and JSON serialization
// to Application.persistentDataPath.
// ---------------------------------------------------------------------------

using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;

namespace GameCore
{
    [Serializable]
    public class PlayerSaveData
    {
        public float Health = 100f;
        public float[] Position = new float[3] { 0f, 0f, 0f };
        public float[] Rotation = new float[3] { 0f, 0f, 0f };
        public string CurrentWeaponId = "DefaultPistol";
        public int CurrentAmmo = 30;
        public int ReserveAmmo = 120;
    }

    [Serializable]
    public class ProgressionSaveData
    {
        public int Level = 1;
        public int XP = 0;
        public List<string> UnlockedWeapons = new List<string>();
        public List<string> UnlockedAttachments = new List<string>();
        public List<string> UnlockedPerks = new List<string>();
    }

    [Serializable]
    public class GameSaveData
    {
        public string SaveTimestamp;
        public string SceneName;
        public PlayerSaveData PlayerData = new PlayerSaveData();
        public ProgressionSaveData ProgressionData = new ProgressionSaveData();
        public int Score;
    }

    [DisallowMultipleComponent]
    public sealed class SaveSystem : MonoBehaviour
    {
        private static SaveSystem _instance;
        public static SaveSystem Instance => _instance;

        private string SaveDirectory => Application.persistentDataPath;
        private string CheckpointFileName => "checkpoint.json";

        public event Action OnGameSaved;
        public event Action OnGameLoaded;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private string GetSlotPath(string slotName)
        {
            return Path.Combine(SaveDirectory, $"{slotName}.json");
        }

        private string GetCheckpointPath()
        {
            return Path.Combine(SaveDirectory, CheckpointFileName);
        }

        public void SaveGame(string slotName)
        {
            try
            {
                GameSaveData data = GatherCurrentGameData();
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(GetSlotPath(slotName), json);
                Debug.Log($"Game saved successfully to slot '{slotName}' at {GetSlotPath(slotName)}");
                OnGameSaved?.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save game to slot '{slotName}': {ex.Message}");
            }
        }

        public bool LoadGame(string slotName)
        {
            string path = GetSlotPath(slotName);
            if (!File.Exists(path))
            {
                Debug.LogWarning($"Save file not found at {path}");
                return false;
            }

            try
            {
                string json = File.ReadAllText(path);
                GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
                ApplyGameData(data);
                Debug.Log($"Game loaded successfully from slot '{slotName}'");
                OnGameLoaded?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load game from slot '{slotName}': {ex.Message}");
                return false;
            }
        }

        public void SaveCheckpoint()
        {
            try
            {
                GameSaveData data = GatherCurrentGameData();
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(GetCheckpointPath(), json);
                Debug.Log("Checkpoint auto-saved.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save checkpoint: {ex.Message}");
            }
        }

        public bool LoadLastCheckpoint()
        {
            string path = GetCheckpointPath();
            if (!File.Exists(path))
            {
                Debug.LogWarning("No checkpoint file found.");
                return false;
            }

            try
            {
                string json = File.ReadAllText(path);
                GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
                ApplyGameData(data);
                Debug.Log("Checkpoint loaded successfully.");
                OnGameLoaded?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load checkpoint: {ex.Message}");
                return false;
            }
        }

        public bool SaveExists(string slotName)
        {
            return File.Exists(GetSlotPath(slotName));
        }

        public void DeleteSave(string slotName)
        {
            string path = GetSlotPath(slotName);
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log($"Save slot '{slotName}' deleted.");
            }
        }

        private GameSaveData GatherCurrentGameData()
        {
            GameSaveData data = new GameSaveData
            {
                SaveTimestamp = DateTime.UtcNow.ToString("o"),
                SceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            };

            // Gather player data if available
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                Vector3 pos = player.transform.position;
                Vector3 rot = player.transform.eulerAngles;
                data.PlayerData.Position = new float[3] { pos.x, pos.y, pos.z };
                data.PlayerData.Rotation = new float[3] { rot.x, rot.y, rot.z };

                var stats = player.GetComponentInChildren<FirstPersonController.PlayerStats>();
                if (stats != null)
                {
                    data.PlayerData.Health = stats.CurrentHealth;
                }
            }

            // Gather progression data if available
            if (ProgressionSystem.Instance != null)
            {
                var prog = ProgressionSystem.Instance;
                data.ProgressionData.Level = prog.CurrentLevel;
                data.ProgressionData.XP = prog.CurrentXP;
                data.ProgressionData.UnlockedWeapons = new List<string>(prog.UnlockedWeapons);
                data.ProgressionData.UnlockedAttachments = new List<string>(prog.UnlockedAttachments);
                data.ProgressionData.UnlockedPerks = new List<string>(prog.UnlockedPerks);
            }

            // Gather score if available
            if (LevelManager.Instance != null)
            {
                data.Score = LevelManager.Instance.CalculateFinalScore();
            }

            return data;
        }

        private void ApplyGameData(GameSaveData data)
        {
            if (data == null) return;

            // Apply player data
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                player.transform.position = new Vector3(data.PlayerData.Position[0], data.PlayerData.Position[1], data.PlayerData.Position[2]);
                player.transform.eulerAngles = new Vector3(data.PlayerData.Rotation[0], data.PlayerData.Rotation[1], data.PlayerData.Rotation[2]);

                var stats = player.GetComponentInChildren<FirstPersonController.PlayerStats>();
                if (stats != null)
                {
                    stats.Heal(data.PlayerData.Health - stats.CurrentHealth);
                }
            }

            // Apply progression data
            if (ProgressionSystem.Instance != null)
            {
                ProgressionSystem.Instance.LoadProgression(
                    data.ProgressionData.Level,
                    data.ProgressionData.XP,
                    data.ProgressionData.UnlockedWeapons,
                    data.ProgressionData.UnlockedAttachments,
                    data.ProgressionData.UnlockedPerks
                );
            }
        }
    }
}
