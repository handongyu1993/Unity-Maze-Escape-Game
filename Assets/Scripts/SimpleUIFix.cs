using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MazeEscape
{
    public class SimpleUIFix : MonoBehaviour
    {
        private void Start()
        {
            FixUIOverlap();
        }
        
        private void FixUIOverlap()
        {
            // 找到UI元素并设置正确的位置
            GameObject timeObj = GameObject.Find("TimeText");
            if (timeObj != null)
            {
                TextMeshProUGUI timeText = timeObj.GetComponent<TextMeshProUGUI>();
                if (timeText != null)
                {
                    timeText.text = "Time: 60:00";
                    timeText.fontSize = 48;
                    timeText.color = Color.yellow;
                    timeText.fontStyle = FontStyles.Bold;
                }
                
                // 设置位置
                RectTransform timeRect = timeObj.GetComponent<RectTransform>();
                if (timeRect != null)
                {
                    timeRect.anchoredPosition = new Vector2(0, 300);
                }
            }
            
            GameObject levelObj = GameObject.Find("LevelText");
            if (levelObj != null)
            {
                TextMeshProUGUI levelText = levelObj.GetComponent<TextMeshProUGUI>();
                if (levelText != null)
                {
                    levelText.text = "Level: 1";
                    levelText.fontSize = 48;
                    levelText.color = Color.cyan;
                    levelText.fontStyle = FontStyles.Bold;
                }
                
                // 设置位置
                RectTransform levelRect = levelObj.GetComponent<RectTransform>();
                if (levelRect != null)
                {
                    levelRect.anchoredPosition = new Vector2(0, 200);
                }
            }
            
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
            {
                Text scoreText = scoreObj.GetComponent<Text>();
                if (scoreText != null)
                {
                    scoreText.text = "Score: 0";
                    scoreText.fontSize = 48;
                    scoreText.color = Color.magenta;
                    scoreText.fontStyle = FontStyle.Bold;
                }
                
                // 设置位置
                RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
                if (scoreRect != null)
                {
                    scoreRect.anchoredPosition = new Vector2(0, 100);
                }
            }
            
            Debug.Log("UI overlap fixed successfully");
        }
    }
}