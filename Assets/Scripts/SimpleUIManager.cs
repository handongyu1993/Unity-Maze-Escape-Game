using UnityEngine;
using UnityEngine.UI;

namespace MazeEscape
{
    public class SimpleUIManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text m_TimeText;
        [SerializeField] private Text m_LevelText;
        [SerializeField] private Text m_ScoreText;
        
        private float m_TimeRemaining = 60f;
        private int m_CurrentLevel = 1;
        private int m_CurrentScore = 0;
        
        private void Start()
        {
            FindUIElements();
            UpdateUI();
        }
        
        private void Update()
        {
            UpdateTimer();
            UpdateUI();
        }
        
        private void FindUIElements()
        {
            if (m_TimeText == null)
            {
                GameObject timeObj = GameObject.Find("TimeText");
                if (timeObj != null)
                    m_TimeText = timeObj.GetComponent<Text>();
            }
            
            if (m_LevelText == null)
            {
                GameObject levelObj = GameObject.Find("LevelText");
                if (levelObj != null)
                    m_LevelText = levelObj.GetComponent<Text>();
            }
            
            if (m_ScoreText == null)
            {
                GameObject scoreObj = GameObject.Find("ScoreText");
                if (scoreObj != null)
                    m_ScoreText = scoreObj.GetComponent<Text>();
            }
        }
        
        private void UpdateTimer()
        {
            m_TimeRemaining -= Time.deltaTime;
            if (m_TimeRemaining <= 0)
            {
                m_TimeRemaining = 0;
            }
        }
        
        private void UpdateUI()
        {
            if (m_TimeText != null)
            {
                int minutes = Mathf.FloorToInt(m_TimeRemaining / 60);
                int seconds = Mathf.FloorToInt(m_TimeRemaining % 60);
                m_TimeText.text = $"Time: {minutes:00}:{seconds:00}";
            }
            
            if (m_LevelText != null)
            {
                m_LevelText.text = $"Level: {m_CurrentLevel}";
            }
            
            if (m_ScoreText != null)
            {
                m_ScoreText.text = $"Score: {m_CurrentScore}";
            }
        }
        
        public void AddScore(int points)
        {
            m_CurrentScore += points;
        }
        
        public void NextLevel()
        {
            m_CurrentLevel++;
            m_TimeRemaining = 60f;
        }
    }
}