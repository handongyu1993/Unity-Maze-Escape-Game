using UnityEngine;

namespace MazeEscape
{
    public class GameInitializer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MazeGenerator m_MazeGenerator;
        [SerializeField] private GameUI m_GameUI;
        
        private void Start()
        {
            InitializeGame();
        }
        
        private void InitializeGame()
        {
            Debug.Log("[GameInitializer] 初始化游戏...");
            
            if (m_MazeGenerator != null)
            {
                m_MazeGenerator.GenerateMaze();
                Debug.Log("[GameInitializer] 迷宫生成完成");
            }
            else
            {
                Debug.LogWarning("[GameInitializer] 未找到迷宫生成器");
            }
            
            if (m_GameUI != null)
            {
                Debug.Log("[GameInitializer] 游戏UI初始化完成");
            }
            else
            {
                Debug.LogWarning("[GameInitializer] 未找到游戏UI");
            }
        }
        
        public void RestartGame()
        {
            Debug.Log("[GameInitializer] 重新开始游戏");
            InitializeGame();
        }
    }
}