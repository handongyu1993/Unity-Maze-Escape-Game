using UnityEngine;

namespace MazeEscape
{
    public class ScoreSystem : MonoBehaviour
    {
        [Header("Score Settings")]
        [SerializeField] private int m_BaseScore = 100;
        [SerializeField] private int m_TimeBonusMultiplier = 10;
        [SerializeField] private int m_LevelBonusMultiplier = 50;
        
        private int m_CurrentScore = 0;
        private int m_HighScore = 0;
        private float m_LevelStartTime;
        
        public static ScoreSystem Instance { get; private set; }
        
        public int CurrentScore => m_CurrentScore;
        public int HighScore => m_HighScore;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadHighScore();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            m_LevelStartTime = Time.time;
        }
        
        public void StartLevel(int level)
        {
            m_LevelStartTime = Time.time;
            Debug.Log($"Level {level} started - Score: {m_CurrentScore}");
        }
        
        public void CompleteLevel(int level)
        {
            float completionTime = Time.time - m_LevelStartTime;
            int timeBonus = Mathf.RoundToInt(completionTime * m_TimeBonusMultiplier);
            int levelBonus = level * m_LevelBonusMultiplier;
            int totalBonus = m_BaseScore + timeBonus + levelBonus;
            
            AddScore(totalBonus);
            
            Debug.Log($"Level {level} completed in {completionTime:F1}s - Bonus: {totalBonus} (Time: {timeBonus}, Level: {levelBonus})");
        }
        
        public void AddScore(int points)
        {
            m_CurrentScore += points;
            
            if (m_CurrentScore > m_HighScore)
            {
                m_HighScore = m_CurrentScore;
                SaveHighScore();
            }
            
            Debug.Log($"Score: {m_CurrentScore} (+{points})");
        }
        
        public void ResetScore()
        {
            m_CurrentScore = 0;
            Debug.Log("Score reset to 0");
        }
        
        public void ResetHighScore()
        {
            m_HighScore = 0;
            SaveHighScore();
            Debug.Log("High score reset to 0");
        }
        
        private void LoadHighScore()
        {
            m_HighScore = PlayerPrefs.GetInt("HighScore", 0);
        }
        
        private void SaveHighScore()
        {
            PlayerPrefs.SetInt("HighScore", m_HighScore);
            PlayerPrefs.Save();
        }
        
        public string GetScoreText()
        {
            return $"Score: {m_CurrentScore}";
        }
        
        public string GetHighScoreText()
        {
            return $"High Score: {m_HighScore}";
        }
    }
}