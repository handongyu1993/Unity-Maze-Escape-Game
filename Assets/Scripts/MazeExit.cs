using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// 迷宫出口触发器 - 处理玩家到达出口的胜利条件
    /// </summary>
    public class MazeExit : MonoBehaviour
    {
        [Header("Exit Settings")]
        [SerializeField] private bool m_ShowDebugLogs = true;
        [SerializeField] private float m_ExitDelay = 1f;
        
        private bool m_PlayerReachedExit = false;
        private GameManager m_GameManager;
        
        #region Unity Lifecycle
        private void Start()
        {
            m_GameManager = FindObjectOfType<GameManager>();
            if (m_GameManager == null && m_ShowDebugLogs)
            {
                Debug.LogWarning("MazeExit: GameManager not found!");
            }
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") || other.name == "Player")
            {
                if (!m_PlayerReachedExit)
                {
                    m_PlayerReachedExit = true;
                    OnPlayerReachedExit();
                }
            }
        }
        #endregion
        
        #region Private Methods
        /// <summary>
        /// 玩家到达出口时的处理
        /// </summary>
        private void OnPlayerReachedExit()
        {
            if (m_ShowDebugLogs)
                Debug.Log("🎉 玩家到达出口！");
            
            // 播放胜利音效
            PlayVictorySound();
            
            // 显示胜利信息
            ShowVictoryMessage();
            
            // 延迟后处理胜利逻辑
            Invoke(nameof(HandleVictory), m_ExitDelay);
        }
        
        /// <summary>
        /// 播放胜利音效
        /// </summary>
        private void PlayVictorySound()
        {
            AudioManager audioManager = AudioManager.Instance;
            if (audioManager != null)
            {
                // 这里可以添加胜利音效
                Debug.Log("播放胜利音效");
            }
        }
        
        /// <summary>
        /// 显示胜利信息
        /// </summary>
        private void ShowVictoryMessage()
        {
            // 在UI上显示胜利信息
            GameUI gameUI = FindObjectOfType<GameUI>();
            if (gameUI != null)
            {
                // 这里可以添加胜利UI显示
                Debug.Log("显示胜利UI");
            }
        }
        
        /// <summary>
        /// 处理胜利逻辑
        /// </summary>
        private void HandleVictory()
        {
            if (m_GameManager != null)
            {
                // 增加分数
                m_GameManager.AddScore(100);
                
                // 进入下一关
                m_GameManager.NextLevel();
                
                if (m_ShowDebugLogs)
                    Debug.Log("进入下一关！");
            }
            else
            {
                if (m_ShowDebugLogs)
                    Debug.LogWarning("GameManager not found, cannot proceed to next level");
            }
        }
        #endregion
        
        #region Public Methods
        /// <summary>
        /// 重置出口状态
        /// </summary>
        public void ResetExit()
        {
            m_PlayerReachedExit = false;
        }
        
        /// <summary>
        /// 设置出口是否激活
        /// </summary>
        public void SetExitActive(bool active)
        {
            gameObject.SetActive(active);
        }
        #endregion
    }
}
