using UnityEngine;

namespace MazeEscape
{
    public class DataManager : MonoBehaviour
    {
        private const string c_HighScoreKey = "HighScore";
        private const string c_CurrentLevelKey = "CurrentLevel";
        private const string c_LevelsCompletedKey = "LevelsCompleted";
        private const string c_BestTimeKey = "BestTime";
        
        public static DataManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        public void SaveHighScore(int score)
        {
            PlayerPrefs.SetInt(c_HighScoreKey, score);
            PlayerPrefs.Save();
        }
        
        public int LoadHighScore()
        {
            return PlayerPrefs.GetInt(c_HighScoreKey, 0);
        }
        
        public void SaveCurrentLevel(int level)
        {
            PlayerPrefs.SetInt(c_CurrentLevelKey, level);
            PlayerPrefs.Save();
        }
        
        public int LoadCurrentLevel()
        {
            return PlayerPrefs.GetInt(c_CurrentLevelKey, 1);
        }
        
        public void SaveLevelsCompleted(int levels)
        {
            PlayerPrefs.SetInt(c_LevelsCompletedKey, levels);
            PlayerPrefs.Save();
        }
        
        public int LoadLevelsCompleted()
        {
            return PlayerPrefs.GetInt(c_LevelsCompletedKey, 0);
        }
        
        public void SaveBestTime(float time)
        {
            PlayerPrefs.SetFloat(c_BestTimeKey, time);
            PlayerPrefs.Save();
        }
        
        public float LoadBestTime()
        {
            return PlayerPrefs.GetFloat(c_BestTimeKey, 0f);
        }
        
        public void ResetAllData()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}