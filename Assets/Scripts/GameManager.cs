using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace MazeEscape
{
    /// <summary>
    /// 游戏主管理器 - 负责游戏状态管理和场景切换
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region Singleton
        private static GameManager s_Instance;
        public static GameManager Instance
        {
            get
            {
                if (s_Instance == null)
                {
                    s_Instance = FindObjectOfType<GameManager>();
                    if (s_Instance == null)
                    {
                        GameObject go = new GameObject("GameManager");
                        s_Instance = go.AddComponent<GameManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return s_Instance;
            }
        }
        #endregion

        #region Constants
        private const string c_PlayerPrefsBestTime = "BestTime";
        private const string c_PlayerPrefsLevelsCompleted = "LevelsCompleted";
        private const string c_PlayerPrefsCurrentLevel = "CurrentLevel";
        #endregion

        #region Private Fields
        [SerializeField] private int m_CurrentLevel = 1;
        [SerializeField] private int m_LevelsCompleted = 0;
        [SerializeField] private float m_BestTime = 0f;
        [SerializeField] private bool m_IsGamePaused = false;
        [SerializeField] private GameState m_CurrentState = GameState.MainMenu;
        [SerializeField] private int m_Score = 0;
        [SerializeField] private int m_HighScore = 0;
        [SerializeField] private float m_LevelTime = 60f;
        [SerializeField] private float m_TimeRemaining = 0f;
        #endregion

        #region Public Properties
        public int CurrentLevel => m_CurrentLevel;
        public int LevelsCompleted => m_LevelsCompleted;
        public float BestTime => m_BestTime;
        public bool IsGamePaused => m_IsGamePaused;
        public GameState CurrentState => m_CurrentState;
        public int Score => m_Score;
        public int HighScore => m_HighScore;
        public float TimeRemaining => m_TimeRemaining;
        #endregion

        #region Events
        public System.Action<GameState> OnGameStateChanged;
        public System.Action<int> OnLevelCompleted;
        public System.Action<float> OnBestTimeUpdated;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadGameData();
            }
            else if (s_Instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            SetGameState(GameState.MainMenu);
            m_TimeRemaining = m_LevelTime; // Initialize timer
        }

        private void Update()
        {
            if (m_CurrentState == GameState.Playing && !m_IsGamePaused)
            {
                UpdateGameTimer();
            }
        }

        private void UpdateGameTimer()
        {
            m_TimeRemaining -= Time.deltaTime;
            if (m_TimeRemaining <= 0)
            {
                m_TimeRemaining = 0;
                // 时间到，游戏结束
                SetGameState(GameState.GameOver);
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// 开始新游戏
        /// </summary>
        public void StartNewGame()
        {
            m_CurrentLevel = 1;
            m_Score = 0;
            m_TimeRemaining = m_LevelTime;
            SetGameState(GameState.Playing);
            LoadGameScene();
        }

        /// <summary>
        /// 继续游戏
        /// </summary>
        public void ContinueGame()
        {
            m_TimeRemaining = m_LevelTime;
            SetGameState(GameState.Playing);
            LoadGameScene();
        }

        /// <summary>
        /// 返回主菜单
        /// </summary>
        public void ReturnToMainMenu()
        {
            SetGameState(GameState.MainMenu);
            SceneManager.LoadScene("MainMenu");
        }

        /// <summary>
        /// 暂停/恢复游戏
        /// </summary>
        public void TogglePause()
        {
            m_IsGamePaused = !m_IsGamePaused;
            Time.timeScale = m_IsGamePaused ? 0f : 1f;
        }

        /// <summary>
        /// 完成关卡
        /// </summary>
        /// <param name="_completionTime">完成时间</param>
        public void CompleteLevel(float _completionTime)
        {
            if (m_CurrentLevel > m_LevelsCompleted)
            {
                m_LevelsCompleted = m_CurrentLevel;
            }

            if (m_BestTime == 0f || _completionTime < m_BestTime)
            {
                m_BestTime = _completionTime;
                OnBestTimeUpdated?.Invoke(m_BestTime);
            }

            OnLevelCompleted?.Invoke(m_CurrentLevel);
            SaveGameData();
        }

        /// <summary>
        /// 进入下一关
        /// </summary>
        public void NextLevel()
        {
            m_CurrentLevel++;
            m_TimeRemaining = m_LevelTime;
            
            // 增加关卡时间
            m_LevelTime += 10f; // 每关增加10秒
            
            // 重新生成迷宫
            RegenerateMaze();
            
            LoadGameScene();
            
            Debug.Log($"进入第 {m_CurrentLevel} 关！时间限制: {m_LevelTime}秒");
        }

        /// <summary>
        /// 重新开始当前关卡
        /// </summary>
        public void RestartLevel()
        {
            LoadGameScene();
        }

        /// <summary>
        /// 添加分数
        /// </summary>
        /// <param name="_points">分数</param>
        public void AddScore(int _points)
        {
            m_Score += _points;
            if (m_Score > m_HighScore)
            {
                m_HighScore = m_Score;
            }
        }

        /// <summary>
        /// 重置分数
        /// </summary>
        public void ResetScore()
        {
            m_Score = 0;
        }
        
        /// <summary>
        /// 重新生成迷宫
        /// </summary>
        private void RegenerateMaze()
        {
            MazeGenerator mazeGenerator = FindObjectOfType<MazeGenerator>();
            if (mazeGenerator != null)
            {
                mazeGenerator.GenerateMaze();
                Debug.Log("迷宫已重新生成");
            }
            else
            {
                Debug.LogWarning("MazeGenerator not found!");
            }
        }
        #endregion

        #region Private Methods
        private void SetGameState(GameState _newState)
        {
            m_CurrentState = _newState;
            OnGameStateChanged?.Invoke(m_CurrentState);
        }

        private void LoadGameScene()
        {
            SceneManager.LoadScene("GameScene");
        }

        private void LoadGameData()
        {
            m_BestTime = PlayerPrefs.GetFloat(c_PlayerPrefsBestTime, 0f);
            m_LevelsCompleted = PlayerPrefs.GetInt(c_PlayerPrefsLevelsCompleted, 0);
            m_CurrentLevel = PlayerPrefs.GetInt(c_PlayerPrefsCurrentLevel, 1);
        }

        private void SaveGameData()
        {
            PlayerPrefs.SetFloat(c_PlayerPrefsBestTime, m_BestTime);
            PlayerPrefs.SetInt(c_PlayerPrefsLevelsCompleted, m_LevelsCompleted);
            PlayerPrefs.SetInt(c_PlayerPrefsCurrentLevel, m_CurrentLevel);
            PlayerPrefs.Save();
        }
        #endregion

        #if UNITY_EDITOR
        [ContextMenu("Reset Game Data")]
        private void ResetGameData()
        {
            PlayerPrefs.DeleteAll();
            m_BestTime = 0f;
            m_LevelsCompleted = 0;
            m_CurrentLevel = 1;
            Debug.Log("[GameManager] 游戏数据已重置");
        }
        #endif
    }

    /// <summary>
    /// 游戏状态枚举
    /// </summary>
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Victory
    }
}