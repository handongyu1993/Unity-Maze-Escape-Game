using UnityEngine;

namespace MazeEscape
{
    public class MazeGenerator : MonoBehaviour
    {
        [Header("Maze Settings")]
        [SerializeField] private int m_Width = 20;
        [SerializeField] private int m_Height = 20;
        [SerializeField] private float m_CellSize = 2f;
        [SerializeField] private float m_WallHeight = 3f;
        
        private bool[,] m_Maze;
        private Vector2Int m_StartPosition;
        private Vector2Int m_ExitPosition;
        private Transform m_MazeParent;
        
        public Vector2Int StartPosition => m_StartPosition;
        public Vector2Int ExitPosition => m_ExitPosition;
        
        private void Awake()
        {
            m_MazeParent = new GameObject("Maze").transform;
        }
        
        private void Start()
        {
            // 自动生成迷宫
            GenerateMaze();
        }
        
        public void GenerateMaze()
        {
            ClearMaze();
            InitializeMaze();
            GenerateMazeRecursive(1, 1);
            CreateMazeGeometry();
            PlacePlayerAndExit();
            
            Debug.Log($"迷宫生成完成! 尺寸: {m_Width}x{m_Height}, 格子大小: {m_CellSize}, 墙壁高度: {m_WallHeight}");
        }
        
        public void ClearMaze()
        {
            if (m_MazeParent != null)
            {
                DestroyImmediate(m_MazeParent.gameObject);
            }
            m_MazeParent = new GameObject("Maze").transform;
        }
        
        private void InitializeMaze()
        {
            m_Maze = new bool[m_Width, m_Height];
            
            // 初始化所有格子为墙壁（false）
            for (int x = 0; x < m_Width; x++)
            {
                for (int y = 0; y < m_Height; y++)
                {
                    m_Maze[x, y] = false;
                }
            }
        }
        
        private void GenerateMazeRecursive(int x, int y)
        {
            m_Maze[x, y] = true; // 设置为通路
            
            Vector2Int[] directions = {
                new Vector2Int(0, 2),
                new Vector2Int(2, 0),
                new Vector2Int(0, -2),
                new Vector2Int(-2, 0)
            };
            
            for (int i = directions.Length - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);
                Vector2Int temp = directions[i];
                directions[i] = directions[randomIndex];
                directions[randomIndex] = temp;
            }
            
            foreach (Vector2Int direction in directions)
            {
                int newX = x + direction.x;
                int newY = y + direction.y;
                
                if (newX > 0 && newX < m_Width - 1 && newY > 0 && newY < m_Height - 1 && !m_Maze[newX, newY])
                {
                    m_Maze[x + direction.x / 2, y + direction.y / 2] = true; // 打通墙壁
                    GenerateMazeRecursive(newX, newY);
                }
            }
        }
        
        private void CreateMazeGeometry()
        {
            // 计算迷宫中心偏移，使迷宫居中
            float centerOffsetX = -(m_Width * m_CellSize) / 2f;
            float centerOffsetZ = -(m_Height * m_CellSize) / 2f;
            
            for (int x = 0; x < m_Width; x++)
            {
                for (int y = 0; y < m_Height; y++)
                {
                    Vector3 position = new Vector3(
                        x * m_CellSize + centerOffsetX, 
                        0, 
                        y * m_CellSize + centerOffsetZ
                    );
                    
                    if (m_Maze[x, y])
                    {
                        CreateFloor(position); // true = 通路 = 地面
                    }
                    else
                    {
                        CreateWall(position); // false = 墙壁
                    }
                }
            }
        }
        
        private void CreateWall(Vector3 position)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall";
            wall.transform.position = position + Vector3.up * m_WallHeight / 2f;
            wall.transform.localScale = new Vector3(m_CellSize, m_WallHeight, m_CellSize);
            wall.transform.SetParent(m_MazeParent);
            
            // 设置墙壁材质为灰色
            Renderer renderer = wall.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.gray;
            }
        }
        
        private void CreateFloor(Vector3 position)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.position = position;
            floor.transform.localScale = new Vector3(m_CellSize, 0.1f, m_CellSize);
            floor.transform.SetParent(m_MazeParent);
            
            // 设置地面材质为绿色
            Renderer renderer = floor.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.green;
            }
        }
        
        private void PlacePlayerAndExit()
        {
            m_StartPosition = new Vector2Int(1, 1);
            m_ExitPosition = new Vector2Int(m_Width - 2, m_Height - 2);
            
            // 计算迷宫中心偏移
            float centerOffsetX = -(m_Width * m_CellSize) / 2f;
            float centerOffsetZ = -(m_Height * m_CellSize) / 2f;
            
            Vector3 startWorldPos = new Vector3(
                m_StartPosition.x * m_CellSize + centerOffsetX, 
                1f, 
                m_StartPosition.y * m_CellSize + centerOffsetZ
            );
            Vector3 exitWorldPos = new Vector3(
                m_ExitPosition.x * m_CellSize + centerOffsetX, 
                0.5f, 
                m_ExitPosition.y * m_CellSize + centerOffsetZ
            );
            
            // 移动现有玩家到起点
            GameObject existingPlayer = GameObject.Find("Player");
            if (existingPlayer != null)
            {
                existingPlayer.transform.position = startWorldPos;
                Debug.Log($"玩家位置设置为: {startWorldPos}");
            }
            
            // 创建出口
            GameObject exit = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            exit.name = "MazeExit";
            exit.transform.position = exitWorldPos;
            exit.transform.localScale = new Vector3(1.5f, 1f, 1.5f);
            exit.transform.SetParent(m_MazeParent);
            
            // 设置出口材质为金色
            Renderer exitRenderer = exit.GetComponent<Renderer>();
            if (exitRenderer != null)
            {
                exitRenderer.material.color = Color.yellow;
            }
            
            // 移除默认的Collider，添加触发器
            Collider defaultCollider = exit.GetComponent<Collider>();
            if (defaultCollider != null)
            {
                DestroyImmediate(defaultCollider);
            }
            
            // 添加出口触发器
            BoxCollider trigger = exit.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.5f, 2f, 1.5f);
            
            // 添加MazeExit脚本
            exit.AddComponent<MazeExit>();
            
            Debug.Log($"迷宫生成完成! 起点: {m_StartPosition}, 终点: {m_ExitPosition}");
            Debug.Log($"出口位置: {exitWorldPos}, 出口对象: {exit.name}");
        }
    }
}