// ---------------------------------------------------------------------------
// GameManager.cs
// ---------------------------------------------------------------------------
// Manages core game loop, states (MainMenu, Loading, Playing, Paused, GameOver, Victory),
// and cross-scene coordination.
// ---------------------------------------------------------------------------

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameCore
{
    public enum GameState
    {
        MainMenu,
        Loading,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    [DisallowMultipleComponent]
    public sealed class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        [Header("Current State")]
        [SerializeField] private GameState _currentState = GameState.MainMenu;

        public GameState CurrentState => _currentState;

        public event Action<GameState> OnGameStateChanged;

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

        private void Start()
        {
            VerifySystemInitialization();
            ChangeState(_currentState);
        }

        private void VerifySystemInitialization()
        {
            // Verify core managers are present, as they are essential for the game loop
            if (LevelManager.Instance == null) Debug.LogWarning("LevelManager not found!");
            if (ProgressionSystem.Instance == null) Debug.LogWarning("ProgressionSystem not found!");
            if (SaveSystem.Instance == null) Debug.LogWarning("SaveSystem not found!");
            if (SettingsManager.Instance == null) Debug.LogWarning("SettingsManager not found!");
        }

        public void ChangeState(GameState newState)
        {
            if (_currentState == newState && newState != GameState.Playing)
                return;

            _currentState = newState;
            HandleStateBehavior(newState);
            OnGameStateChanged?.Invoke(newState);
        }

        private void HandleStateBehavior(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;

                case GameState.Loading:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;

                case GameState.Playing:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;

                case GameState.Paused:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;

                case GameState.GameOver:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;

                case GameState.Victory:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
            }
        }

        public void PauseGame()
        {
            if (_currentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (_currentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
            }
        }

        public void TriggerGameOver()
        {
            if (_currentState == GameState.Playing)
            {
                ChangeState(GameState.GameOver);
            }
        }

        public void TriggerVictory()
        {
            if (_currentState == GameState.Playing)
            {
                ChangeState(GameState.Victory);
            }
        }

        public void LoadScene(string sceneName)
        {
            ChangeState(GameState.Loading);
            SceneManager.LoadScene(sceneName);
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            ChangeState(GameState.Playing);
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            ChangeState(GameState.MainMenu);
            // SceneManager.LoadScene("MainMenu");
        }

        public void QuitGame()
        {
            Debug.Log("QuitGame requested.");
            Application.Quit();
        }
    }
}
