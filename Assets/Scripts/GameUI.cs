using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MazeEscape
{
    public class GameUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI m_TimeText;
        [SerializeField] private TextMeshProUGUI m_LevelText;
        [SerializeField] private TextMeshProUGUI m_ScoreText;
        [SerializeField] private Button m_PauseButton;
        [SerializeField] private GameObject m_PausePanel;
        [SerializeField] private Button m_ResumeButton;
        [SerializeField] private Button m_RestartButton;
        [SerializeField] private Button m_QuitButton;
        
        private GameManager m_GameManager;
        
        private void Start()
        {
            InitializeUI();
        }
        
        public void Initialize(GameManager gameManager)
        {
            m_GameManager = gameManager;
            SetupButtonListeners();
        }
        
        private void InitializeUI()
        {
            if (m_GameManager == null)
            {
                m_GameManager = GameManager.Instance;
            }
            
            SetupButtonListeners();
        }
        
        private void SetupButtonListeners()
        {
            if (m_PauseButton != null)
                m_PauseButton.onClick.AddListener(OnPauseButtonClicked);
            
            if (m_ResumeButton != null)
                m_ResumeButton.onClick.AddListener(OnResumeButtonClicked);
            
            if (m_RestartButton != null)
                m_RestartButton.onClick.AddListener(OnRestartButtonClicked);
            
            if (m_QuitButton != null)
                m_QuitButton.onClick.AddListener(OnQuitButtonClicked);
        }
        
        private void Update()
        {
            UpdateUI();
        }
        
        private void UpdateUI()
        {
            if (m_GameManager == null) return;
            
            UpdateTimeDisplay();
            UpdateLevelDisplay();
            UpdateScoreDisplay();
            UpdatePausePanel();
        }
        
        private void UpdateTimeDisplay()
        {
            if (m_TimeText != null && m_GameManager != null)
            {
                float timeRemaining = m_GameManager.TimeRemaining;
                int minutes = Mathf.FloorToInt(timeRemaining / 60);
                int seconds = Mathf.FloorToInt(timeRemaining % 60);
                m_TimeText.text = $"Time: {minutes:00}:{seconds:00}";
            }
        }
        
        private void UpdateLevelDisplay()
        {
            if (m_LevelText != null && m_GameManager != null)
            {
                m_LevelText.text = $"Level: {m_GameManager.CurrentLevel}";
            }
        }
        
        private void UpdateScoreDisplay()
        {
            if (m_ScoreText != null && m_GameManager != null)
            {
                m_ScoreText.text = $"Score: {m_GameManager.Score}";
            }
        }
        
        private void UpdatePausePanel()
        {
            if (m_PausePanel != null && m_GameManager != null)
            {
                m_PausePanel.SetActive(m_GameManager.IsGamePaused);
            }
        }
        
        private void OnPauseButtonClicked()
        {
            if (m_GameManager != null)
            {
                m_GameManager.TogglePause();
            }
        }
        
        private void OnResumeButtonClicked()
        {
            if (m_GameManager != null)
            {
                m_GameManager.TogglePause();
            }
        }
        
        private void OnRestartButtonClicked()
        {
            if (m_GameManager != null)
            {
                m_GameManager.RestartLevel();
            }
        }
        
        private void OnQuitButtonClicked()
        {
            if (m_GameManager != null)
            {
                m_GameManager.ReturnToMainMenu();
            }
        }
    }
}