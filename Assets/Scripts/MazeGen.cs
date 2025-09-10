using UnityEngine;
using System.Collections.Generic;

namespace MazeEscape
{
    public class MazeGen : MonoBehaviour
    {
        [SerializeField] private int m_Width = 10;
        [SerializeField] private int m_Height = 10;
        [SerializeField] private float m_CellSize = 2f;
        
        private bool[,] m_Maze;
        private List<GameObject> m_Objects = new List<GameObject>();
        
        private void Start()
        {
            GenerateMaze(1);
        }
        
        public void GenerateMaze(int level)
        {
            ClearMaze();
            
            m_Width = 8 + level * 2;
            m_Height = 8 + level * 2;
            
            m_Maze = new bool[m_Width, m_Height];
            
            GenerateRecursive(1, 1);
            CreateObjects();
            
            Debug.Log($"Maze generated: {m_Width}x{m_Height}");
        }
        
        private void GenerateRecursive(int x, int y)
        {
            m_Maze[x, y] = true;
            
            List<Vector2Int> dirs = new List<Vector2Int>
            {
                new Vector2Int(0, 2),
                new Vector2Int(2, 0),
                new Vector2Int(0, -2),
                new Vector2Int(-2, 0)
            };
            
            for (int i = 0; i < dirs.Count; i++)
            {
                Vector2Int temp = dirs[i];
                int randomIndex = Random.Range(i, dirs.Count);
                dirs[i] = dirs[randomIndex];
                dirs[randomIndex] = temp;
            }
            
            foreach (Vector2Int dir in dirs)
            {
                int newX = x + dir.x;
                int newY = y + dir.y;
                
                if (IsValid(newX, newY) && !m_Maze[newX, newY])
                {
                    m_Maze[x + dir.x / 2, y + dir.y / 2] = true;
                    GenerateRecursive(newX, newY);
                }
            }
        }
        
        private bool IsValid(int x, int y)
        {
            return x > 0 && x < m_Width - 1 && y > 0 && y < m_Height - 1;
        }
        
        private void CreateObjects()
        {
            CreateFloor();
            CreateWalls();
            CreateExit();
        }
        
        private void CreateFloor()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.position = new Vector3(
                (m_Width - 1) * m_CellSize / 2f,
                -0.5f,
                (m_Height - 1) * m_CellSize / 2f
            );
            floor.transform.localScale = new Vector3(
                m_Width * m_CellSize,
                1f,
                m_Height * m_CellSize
            );
            
            m_Objects.Add(floor);
        }
        
        private void CreateWalls()
        {
            for (int x = 0; x < m_Width; x++)
            {
                for (int y = 0; y < m_Height; y++)
                {
                    if (!m_Maze[x, y])
                    {
                        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        wall.name = $"Wall_{x}_{y}";
                        wall.transform.position = new Vector3(
                            x * m_CellSize,
                            1f,
                            y * m_CellSize
                        );
                        wall.transform.localScale = new Vector3(
                            m_CellSize,
                            2f,
                            m_CellSize
                        );
                        
                        m_Objects.Add(wall);
                    }
                }
            }
        }
        
        private void CreateExit()
        {
            Vector3 exitPos = new Vector3(
                (m_Width - 2) * m_CellSize,
                1f,
                (m_Height - 2) * m_CellSize
            );
            
            GameObject exit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            exit.name = "Exit";
            exit.transform.position = exitPos;
            exit.transform.localScale = new Vector3(m_CellSize, 2f, m_CellSize);
            
            exit.GetComponent<Renderer>().material.color = Color.green;
            exit.GetComponent<Collider>().isTrigger = true;
            
            m_Objects.Add(exit);
        }
        
        private void ClearMaze()
        {
            foreach (GameObject obj in m_Objects)
            {
                if (obj != null)
                {
                    DestroyImmediate(obj);
                }
            }
            m_Objects.Clear();
        }
    }
}