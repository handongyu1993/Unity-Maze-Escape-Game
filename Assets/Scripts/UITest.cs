using UnityEngine;
using UnityEngine.UI;

namespace MazeEscape
{
    public class UITest : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("UITest script started");
            
            GameObject timeObj = GameObject.Find("TimeText");
            if (timeObj != null)
            {
                Text timeText = timeObj.GetComponent<Text>();
                if (timeText != null)
                {
                    timeText.text = "Time: 60:00";
                    Debug.Log("TimeText updated");
                }
            }
            
            GameObject levelObj = GameObject.Find("LevelText");
            if (levelObj != null)
            {
                Text levelText = levelObj.GetComponent<Text>();
                if (levelText != null)
                {
                    levelText.text = "Level: 1";
                    Debug.Log("LevelText updated");
                }
            }
            
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
            {
                Text scoreText = scoreObj.GetComponent<Text>();
                if (scoreText != null)
                {
                    scoreText.text = "Score: 0";
                    Debug.Log("ScoreText updated");
                }
            }
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log("Space key pressed - UI test");
            }
        }
    }
}