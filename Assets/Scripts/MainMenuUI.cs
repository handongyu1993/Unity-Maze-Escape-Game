using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MazeEscape
{
    /// <summary>
    /// 主菜单UI控制器
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        #region Private Fields
        [Header("UI References")]
        [SerializeField] private Button m_StartButton;
        [SerializeField] private Button m_ContinueButton;
        [SerializeField] private Button m_RulesButton;
        [SerializeField] private Button m_ExitButton;
        [SerializeField] private GameObject m_RulesPanel;
        [SerializeField] private Button m_CloseRulesButton;
        
        [Header("Text References")]
        [SerializeField] private TextMeshProUGUI m_BestTimeText;
        [SerializeField] private TextMeshProUGUI m_LevelsCompletedText;
        [SerializeField] private TextMeshProUGUI m_GameTitleText;
        [SerializeField] private TextMeshProUGUI m_RulesText;
        #endregion

        #region Unity Lifecycle
        private void Start()
        {
            InitializeUI();
            SetupButtonListeners();
            UpdateStatsDisplay();
        }
        #endregion

        #region Private Methods
        private void InitializeUI()
        {
            // 确保规则面板初始时隐藏
            if (m_RulesPanel != null)
            {
                m_RulesPanel.SetActive(false);
            }

            // 设置游戏标题
            if (m_GameTitleText != null)
            {
                m_GameTitleText.text = "迷宫逃亡";
            }

            // 设置规则文本
            if (m_RulesText != null)
            {
                m_RulesText.text = GetRulesText();
            }
        }

        private void SetupButtonListeners()
        {
            if (m_StartButton != null)
            {
                m_StartButton.onClick.AddListener(OnStartButtonClicked);
            }

            if (m_ContinueButton != null)
            {
                m_ContinueButton.onClick.AddListener(OnContinueButtonClicked);
                // 根据是否有进度决定是否显示继续按钮
                m_ContinueButton.gameObject.SetActive(GameManager.Instance.LevelsCompleted > 0);
            }

            if (m_RulesButton != null)
            {
                m_RulesButton.onClick.AddListener(OnRulesButtonClicked);
            }

            if (m_ExitButton != null)
            {
                m_ExitButton.onClick.AddListener(OnExitButtonClicked);
            }

            if (m_CloseRulesButton != null)
            {
                m_CloseRulesButton.onClick.AddListener(OnCloseRulesButtonClicked);
            }
        }

        private void UpdateStatsDisplay()
        {
            if (m_BestTimeText != null)
            {
                float bestTime = GameManager.Instance.BestTime;
                if (bestTime > 0f)
                {
                    int minutes = Mathf.FloorToInt(bestTime / 60f);
                    int seconds = Mathf.FloorToInt(bestTime % 60f);
                    m_BestTimeText.text = $"最佳时间: {minutes:00}:{seconds:00}";
                }
                else
                {
                    m_BestTimeText.text = "最佳时间: 未完成";
                }
            }

            if (m_LevelsCompletedText != null)
            {
                m_LevelsCompletedText.text = $"已完成关卡: {GameManager.Instance.LevelsCompleted}";
            }
        }

        private string GetRulesText()
        {
            return @"游戏规则:

🎯 目标: 在迷宫中找到出口并成功逃脱

🎮 操作方式:
• 使用WASD或方向键移动角色
• 使用鼠标控制视角
• 找到迷宫的出口即可过关

⏱️ 时间挑战:
• 每个关卡都有时间限制
• 尽快完成关卡获得更高分数
• 挑战自己的最佳记录

🏆 关卡系统:
• 关卡难度逐渐增加
• 迷宫大小和复杂度递增
• 完成所有关卡成为迷宫大师

💡 提示:
• 仔细观察迷宫结构
• 记住走过的路径避免重复
• 保持冷静，不要慌张

祝你好运，迷宫探险家！";
        }
        #endregion

        #region Button Event Handlers
        private void OnStartButtonClicked()
        {
            Debug.Log("[MainMenuUI] 开始新游戏");
            GameManager.Instance.StartNewGame();
        }

        private void OnContinueButtonClicked()
        {
            Debug.Log("[MainMenuUI] 继续游戏");
            GameManager.Instance.ContinueGame();
        }

        private void OnRulesButtonClicked()
        {
            Debug.Log("[MainMenuUI] 显示游戏规则");
            if (m_RulesPanel != null)
            {
                m_RulesPanel.SetActive(true);
            }
        }

        private void OnCloseRulesButtonClicked()
        {
            Debug.Log("[MainMenuUI] 关闭游戏规则");
            if (m_RulesPanel != null)
            {
                m_RulesPanel.SetActive(false);
            }
        }

        private void OnExitButtonClicked()
        {
            Debug.Log("[MainMenuUI] 退出游戏");
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// 刷新统计信息显示
        /// </summary>
        public void RefreshStats()
        {
            UpdateStatsDisplay();
        }
        #endregion
    }
}