using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// 重新生成迷宫脚本
    /// </summary>
    public class RegenerateMaze : MonoBehaviour
    {
        private void Start()
        {
            // 延迟生成迷宫，确保所有组件都已初始化
            Invoke(nameof(GenerateMaze), 0.5f);
        }
        
        private void GenerateMaze()
        {
            MazeGenerator mazeGenerator = FindObjectOfType<MazeGenerator>();
            if (mazeGenerator != null)
            {
                Debug.Log("🔄 重新生成迷宫...");
                mazeGenerator.GenerateMaze();
                Debug.Log("✅ 迷宫生成完成！");
            }
            else
            {
                Debug.LogError("❌ 未找到MazeGenerator！");
            }
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                GenerateMaze();
            }
        }
    }
}
