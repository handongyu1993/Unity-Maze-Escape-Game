using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MazeEscape
{
    /// <summary>
    /// 迷宫生成器UI控制面板
    /// </summary>
    public class MazeGeneratorUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject m_UIPanel;
        [SerializeField] private Slider m_WidthSlider;
        [SerializeField] private Slider m_HeightSlider;
        [SerializeField] private Slider m_CellSizeSlider;
        [SerializeField] private Slider m_WallHeightSlider;
        [SerializeField] private TextMeshProUGUI m_WidthText;
        [SerializeField] private TextMeshProUGUI m_HeightText;
        [SerializeField] private TextMeshProUGUI m_CellSizeText;
        [SerializeField] private TextMeshProUGUI m_WallHeightText;
        [SerializeField] private Button m_GenerateButton;
        [SerializeField] private Button m_ClearButton;
        [SerializeField] private Button m_TogglePanelButton;
        
        [Header("Default Settings")]
        [SerializeField] private int m_DefaultWidth = 15;
        [SerializeField] private int m_DefaultHeight = 15;
        [SerializeField] private float m_DefaultCellSize = 1.5f;
        [SerializeField] private float m_DefaultWallHeight = 2f;
        
        private MazeGenerator m_MazeGenerator;
        private bool m_IsPanelVisible = true;
        
        #region Unity Lifecycle
        private void Start()
        {
            m_MazeGenerator = FindObjectOfType<MazeGenerator>();
            if (m_MazeGenerator == null)
            {
                Debug.LogError("MazeGenerator not found!");
                return;
            }
            
            CreateUI();
        }
        
        private void Update()
        {
            // 按Tab键切换面板显示
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                TogglePanel();
            }
        }
        #endregion
        
        #region UI Creation
        private void CreateUI()
        {
            // 创建UI面板
            GameObject canvas = GameObject.Find("GameCanvas");
            if (canvas == null)
            {
                canvas = new GameObject("MazeGeneratorCanvas");
                canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            
            // 创建面板
            m_UIPanel = new GameObject("MazeGeneratorPanel");
            m_UIPanel.transform.SetParent(canvas.transform, false);
            
            RectTransform panelRect = m_UIPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0, 0.5f);
            panelRect.anchorMax = new Vector2(0.3f, 1f);
            panelRect.offsetMin = new Vector2(10, 10);
            panelRect.offsetMax = new Vector2(-10, -10);
            
            Image panelImage = m_UIPanel.AddComponent<Image>();
            panelImage.color = new Color(0, 0, 0, 0.8f);
            
            // 创建标题
            CreateTitle();
            
            // 创建滑块
            CreateSliders();
            
            // 创建按钮
            CreateButtons();
        }
        
        private void CreateTitle()
        {
            GameObject title = new GameObject("Title");
            title.transform.SetParent(m_UIPanel.transform, false);
            TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
            titleText.text = "Maze Generator";
            titleText.fontSize = 24;
            titleText.color = Color.white;
            titleText.alignment = TextAlignmentOptions.Center;
            
            RectTransform titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.9f);
            titleRect.anchorMax = new Vector2(1, 1f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
        }
        
        private void CreateSliders()
        {
            float yPos = 0.8f;
            float spacing = 0.15f;
            
            // 宽度滑块
            CreateSlider("WidthSlider", "Width", yPos, 5, 30, m_DefaultWidth);
            yPos -= spacing;
            
            // 高度滑块
            CreateSlider("HeightSlider", "Height", yPos, 5, 30, m_DefaultHeight);
            yPos -= spacing;
            
            // 格子大小滑块
            CreateSlider("CellSizeSlider", "Cell Size", yPos, 0.5f, 3f, m_DefaultCellSize);
            yPos -= spacing;
            
            // 墙壁高度滑块
            CreateSlider("WallHeightSlider", "Wall Height", yPos, 1f, 5f, m_DefaultWallHeight);
        }
        
        private void CreateSlider(string name, string label, float yPos, float min, float max, float defaultValue)
        {
            // 创建标签
            GameObject labelObj = new GameObject(label + "Label");
            labelObj.transform.SetParent(m_UIPanel.transform, false);
            TextMeshProUGUI labelText = labelObj.AddComponent<TextMeshProUGUI>();
            labelText.text = label + ": " + defaultValue;
            labelText.fontSize = 16;
            labelText.color = Color.white;
            
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, yPos - 0.05f);
            labelRect.anchorMax = new Vector2(1, yPos);
            labelRect.offsetMin = new Vector2(10, 0);
            labelRect.offsetMax = new Vector2(-10, 0);
            
            // 创建滑块
            GameObject sliderObj = new GameObject(name);
            sliderObj.transform.SetParent(m_UIPanel.transform, false);
            Slider slider = sliderObj.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = defaultValue;
            
            RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0, yPos - 0.1f);
            sliderRect.anchorMax = new Vector2(1, yPos - 0.05f);
            sliderRect.offsetMin = new Vector2(10, 0);
            sliderRect.offsetMax = new Vector2(-10, 0);
            
            // 设置滑块的背景和填充
            GameObject background = new GameObject("Background");
            background.transform.SetParent(sliderObj.transform, false);
            Image bgImage = background.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            bgImage.rectTransform.anchorMin = Vector2.zero;
            bgImage.rectTransform.anchorMax = Vector2.one;
            bgImage.rectTransform.offsetMin = Vector2.zero;
            bgImage.rectTransform.offsetMax = Vector2.zero;
            
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = Vector2.zero;
            fillAreaRect.offsetMax = Vector2.zero;
            
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = Color.cyan;
            fillImage.rectTransform.anchorMin = Vector2.zero;
            fillImage.rectTransform.anchorMax = Vector2.one;
            fillImage.rectTransform.offsetMin = Vector2.zero;
            fillImage.rectTransform.offsetMax = Vector2.zero;
            
            slider.fillRect = fillImage.rectTransform;
            slider.targetGraphic = fillImage;
            
            // 设置滑块引用
            if (name == "WidthSlider") m_WidthSlider = slider;
            else if (name == "HeightSlider") m_HeightSlider = slider;
            else if (name == "CellSizeSlider") m_CellSizeSlider = slider;
            else if (name == "WallHeightSlider") m_WallHeightSlider = slider;
            
            // 设置文本引用
            if (name == "WidthSlider") m_WidthText = labelText;
            else if (name == "HeightSlider") m_HeightText = labelText;
            else if (name == "CellSizeSlider") m_CellSizeText = labelText;
            else if (name == "WallHeightSlider") m_WallHeightText = labelText;
            
            // 添加值改变监听
            slider.onValueChanged.AddListener((value) => {
                labelText.text = label + ": " + value.ToString("F1");
            });
        }
        
        private void CreateButtons()
        {
            // 生成按钮
            CreateButton("GenerateButton", "Generate Maze", 0.2f, GenerateMaze);
            // 清除按钮
            CreateButton("ClearButton", "Clear Maze", 0.1f, ClearMaze);
            // 切换面板按钮
            CreateButton("ToggleButton", "Hide Panel (Tab)", 0.0f, TogglePanel);
        }
        
        private void CreateButton(string name, string text, float yPos, System.Action onClick)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(m_UIPanel.transform, false);
            Button button = buttonObj.AddComponent<Button>();
            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.6f, 1f, 1f);
            
            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.1f, yPos);
            buttonRect.anchorMax = new Vector2(0.9f, yPos + 0.08f);
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;
            
            GameObject buttonTextObj = new GameObject("Text");
            buttonTextObj.transform.SetParent(buttonObj.transform, false);
            TextMeshProUGUI buttonText = buttonTextObj.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 16;
            buttonText.color = Color.white;
            buttonText.alignment = TextAlignmentOptions.Center;
            
            RectTransform buttonTextRect = buttonTextObj.GetComponent<RectTransform>();
            buttonTextRect.anchorMin = Vector2.zero;
            buttonTextRect.anchorMax = Vector2.one;
            buttonTextRect.offsetMin = Vector2.zero;
            buttonTextRect.offsetMax = Vector2.zero;
            
            button.onClick.AddListener(() => onClick());
            
            // 设置按钮引用
            if (name == "GenerateButton") m_GenerateButton = button;
            else if (name == "ClearButton") m_ClearButton = button;
            else if (name == "ToggleButton") m_TogglePanelButton = button;
        }
        #endregion
        
        #region Public Methods
        public void GenerateMaze()
        {
            if (m_MazeGenerator == null) return;
            
            // 获取当前滑块值
            int width = m_WidthSlider != null ? Mathf.RoundToInt(m_WidthSlider.value) : m_DefaultWidth;
            int height = m_HeightSlider != null ? Mathf.RoundToInt(m_HeightSlider.value) : m_DefaultHeight;
            float cellSize = m_CellSizeSlider != null ? m_CellSizeSlider.value : m_DefaultCellSize;
            float wallHeight = m_WallHeightSlider != null ? m_WallHeightSlider.value : m_DefaultWallHeight;
            
            // 通过反射设置MazeGenerator的私有字段
            var mazeGeneratorType = m_MazeGenerator.GetType();
            var widthField = mazeGeneratorType.GetField("m_Width", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var heightField = mazeGeneratorType.GetField("m_Height", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var cellSizeField = mazeGeneratorType.GetField("m_CellSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var wallHeightField = mazeGeneratorType.GetField("m_WallHeight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (widthField != null) widthField.SetValue(m_MazeGenerator, width);
            if (heightField != null) heightField.SetValue(m_MazeGenerator, height);
            if (cellSizeField != null) cellSizeField.SetValue(m_MazeGenerator, cellSize);
            if (wallHeightField != null) wallHeightField.SetValue(m_MazeGenerator, wallHeight);
            
            // 生成迷宫
            m_MazeGenerator.GenerateMaze();
            
            Debug.Log($"生成迷宫: {width}x{height}, 格子大小: {cellSize}, 墙壁高度: {wallHeight}");
        }
        
        public void ClearMaze()
        {
            if (m_MazeGenerator == null) return;
            
            m_MazeGenerator.ClearMaze();
            Debug.Log("迷宫已清除");
        }
        
        public void TogglePanel()
        {
            m_IsPanelVisible = !m_IsPanelVisible;
            if (m_UIPanel != null)
            {
                m_UIPanel.SetActive(m_IsPanelVisible);
            }
        }
        #endregion
    }
}
