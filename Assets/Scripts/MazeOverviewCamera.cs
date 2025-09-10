using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// 迷宫全景摄像机控制脚本
    /// </summary>
    public class MazeOverviewCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private float m_Height = 25f;
        [SerializeField] private float m_Distance = 15f;
        [SerializeField] private float m_Angle = 30f;
        [SerializeField] private float m_FieldOfView = 60f;
        
        private Camera m_Camera;
        
        private void Start()
        {
            m_Camera = GetComponent<Camera>();
            SetupCamera();
        }
        
        private void SetupCamera()
        {
            // 设置摄像机位置和角度
            Vector3 position = new Vector3(0, m_Height, -m_Distance);
            transform.position = position;
            transform.rotation = Quaternion.Euler(m_Angle, 0, 0);
            
            // 设置视野
            if (m_Camera != null)
            {
                m_Camera.fieldOfView = m_FieldOfView;
                m_Camera.clearFlags = CameraClearFlags.SolidColor;
                m_Camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            }
            
            Debug.Log($"摄像机设置完成 - 位置: {position}, 角度: {m_Angle}°, 视野: {m_FieldOfView}°");
        }
        
        private void Update()
        {
            // 允许运行时调整摄像机
            if (Input.GetKey(KeyCode.LeftShift))
            {
                if (Input.GetKey(KeyCode.UpArrow))
                {
                    m_Height += Time.deltaTime * 10f;
                    SetupCamera();
                }
                if (Input.GetKey(KeyCode.DownArrow))
                {
                    m_Height -= Time.deltaTime * 10f;
                    SetupCamera();
                }
                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    m_Distance += Time.deltaTime * 10f;
                    SetupCamera();
                }
                if (Input.GetKey(KeyCode.RightArrow))
                {
                    m_Distance -= Time.deltaTime * 10f;
                    SetupCamera();
                }
            }
        }
        
        /// <summary>
        /// 设置摄像机参数
        /// </summary>
        public void SetCameraSettings(float height, float distance, float angle, float fieldOfView)
        {
            m_Height = height;
            m_Distance = distance;
            m_Angle = angle;
            m_FieldOfView = fieldOfView;
            SetupCamera();
        }
    }
}
