using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// 简单的迷宫测试脚本
    /// </summary>
    public class SimpleMazeTest : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("SimpleMazeTest: 开始测试迷宫生成...");
            
            // 等待一帧后生成迷宫
            Invoke(nameof(GenerateMaze), 0.1f);
        }
        
        private void GenerateMaze()
        {
            MazeGenerator mazeGenerator = FindObjectOfType<MazeGenerator>();
            if (mazeGenerator != null)
            {
                Debug.Log("找到MazeGenerator，开始生成迷宫...");
                mazeGenerator.GenerateMaze();
                Debug.Log("迷宫生成完成！");
            }
            else
            {
                Debug.LogError("未找到MazeGenerator！");
            }
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                GenerateMaze();
            }
        }
    }
}
