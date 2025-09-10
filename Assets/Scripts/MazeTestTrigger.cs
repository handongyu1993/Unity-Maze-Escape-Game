using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// 迷宫测试触发器 - 用于测试迷宫生成功能
    /// </summary>
    public class MazeTestTrigger : MonoBehaviour
    {
        [Header("Test Settings")]
        [SerializeField] private bool m_GenerateOnStart = true;
        [SerializeField] private KeyCode m_RegenerateKey = KeyCode.R;
        
        private MazeGenerator m_MazeGenerator;
        
        private void Start()
        {
            m_MazeGenerator = FindObjectOfType<MazeGenerator>();
            
            if (m_GenerateOnStart && m_MazeGenerator != null)
            {
                Debug.Log("🎮 开始生成迷宫...");
                m_MazeGenerator.GenerateMaze();
            }
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(m_RegenerateKey))
            {
                RegenerateMaze();
            }
        }
        
        [ContextMenu("重新生成迷宫")]
        public void RegenerateMaze()
        {
            if (m_MazeGenerator != null)
            {
                Debug.Log("🔄 重新生成迷宫...");
                m_MazeGenerator.GenerateMaze();
            }
            else
            {
                Debug.LogWarning("MazeGenerator not found!");
            }
        }
    }
}
