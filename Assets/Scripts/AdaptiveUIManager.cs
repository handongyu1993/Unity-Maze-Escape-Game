using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MazeEscape
{
    public class AdaptiveUIManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI m_TimeText;
        [SerializeField] private TextMeshProUGUI m_LevelText;
        [SerializeField] private Text m_ScoreText;
        
        [Header("Adaptive Settings")]
        [SerializeField] private float m_BaseFontSize = 48f;
        [SerializeField] private float m_MinFontSize = 24f;
        [SerializeField] private float m_MaxFontSize = 72f;
        
        private Canvas m_Canvas;
        private CanvasScaler m_CanvasScaler;
        
        private void Start()
        {
            InitializeUI();
            UpdateAdaptiveSettings();
        }
        
        private void InitializeUI()
        {
            m_Canvas = GetComponent<Canvas>();
            m_CanvasScaler = GetComponent<CanvasScaler>();
            
            FindUIElements();
        }
        
        private void FindUIElements()
        {
            if (m_TimeText == null)
            {
                GameObject timeObj = GameObject.Find("TimeText");
                if (timeObj != null)
                    m_TimeText = timeObj.GetComponent<TextMeshProUGUI>();
            }
            
            if (m_LevelText == null)
            {
                GameObject levelObj = GameObject.Find("LevelText");
                if (levelObj != null)
                    m_LevelText = levelObj.GetComponent<TextMeshProUGUI>();
            }
            
            if (m_ScoreText == null)
            {
                GameObject scoreObj = GameObject.Find("ScoreText");
                if (scoreObj != null)
                    m_ScoreText = scoreObj.GetComponent<Text>();
            }
        }
        
        private void Update()
        {
            UpdateAdaptiveSettings();
        }
        
        private void UpdateAdaptiveSettings()
        {
            if (m_Canvas == null) return;
            
            // 根据屏幕分辨率调整字体大小
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float aspectRatio = screenWidth / screenHeight;
            
            // 计算自适应字体大小
            float adaptiveFontSize = CalculateAdaptiveFontSize(screenWidth, screenHeight);
            
            // 应用字体大小
            ApplyFontSize(adaptiveFontSize);
            
            // 更新Canvas缩放
            UpdateCanvasScale();
        }
        
        private float CalculateAdaptiveFontSize(float width, float height)
        {
            // 基于屏幕尺寸计算字体大小
            float baseSize = m_BaseFontSize;
            
            // 根据屏幕宽度调整
            if (width < 1920)
            {
                baseSize *= (width / 1920f);
            }
            
            // 根据屏幕高度调整
            if (height < 1080)
            {
                baseSize *= (height / 1080f);
            }
            
            // 限制在最小和最大值之间
            return Mathf.Clamp(baseSize, m_MinFontSize, m_MaxFontSize);
        }
        
        private void ApplyFontSize(float fontSize)
        {
            if (m_TimeText != null)
            {
                m_TimeText.fontSize = fontSize;
            }
            
            if (m_LevelText != null)
            {
                m_LevelText.fontSize = fontSize;
            }
            
            if (m_ScoreText != null)
            {
                m_ScoreText.fontSize = (int)fontSize;
            }
        }
        
        private void UpdateCanvasScale()
        {
            if (m_CanvasScaler == null) return;
            
            // 根据屏幕分辨率调整Canvas缩放
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            
            // 计算缩放比例
            float scaleX = screenWidth / 1920f;
            float scaleY = screenHeight / 1080f;
            float scale = Mathf.Min(scaleX, scaleY);
            
            // 应用缩放
            transform.localScale = Vector3.one * scale;
        }
        
        public void UpdateUI(string timeText, string levelText, string scoreText)
        {
            if (m_TimeText != null)
                m_TimeText.text = timeText;
            
            if (m_LevelText != null)
                m_LevelText.text = levelText;
            
            if (m_ScoreText != null)
                m_ScoreText.text = scoreText;
        }
    }
}