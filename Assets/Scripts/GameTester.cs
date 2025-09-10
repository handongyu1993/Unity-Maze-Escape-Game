using UnityEngine;

namespace MazeEscape
{
    public class GameTester : MonoBehaviour
    {
        [Header("Test Settings")]
        [SerializeField] private bool m_AutoStartGame = true;
        [SerializeField] private float m_TestDelay = 1f;
        
        private void Start()
        {
            if (m_AutoStartGame)
            {
                Invoke(nameof(TestGame), m_TestDelay);
            }
        }
        
        private void TestGame()
        {
            Debug.Log("[GameTester] 开始游戏测试...");
            
            // 测试GameManager
            if (GameManager.Instance != null)
            {
                Debug.Log("[GameTester] GameManager 初始化成功");
            }
            else
            {
                Debug.LogError("[GameTester] GameManager 初始化失败");
            }
            
            // 测试MazeGenerator
            MazeGenerator mazeGen = FindObjectOfType<MazeGenerator>();
            if (mazeGen != null)
            {
                Debug.Log("[GameTester] MazeGenerator 找到，开始生成迷宫...");
                mazeGen.GenerateMaze();
            }
            else
            {
                Debug.LogError("[GameTester] 未找到 MazeGenerator");
            }
            
            // 测试PlayerController
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                Debug.Log("[GameTester] PlayerController 找到");
            }
            else
            {
                Debug.LogError("[GameTester] 未找到 PlayerController");
            }
            
            Debug.Log("[GameTester] 游戏测试完成！");
        }
        
        [ContextMenu("手动测试游戏")]
        private void ManualTest()
        {
            TestGame();
        }
    }
}