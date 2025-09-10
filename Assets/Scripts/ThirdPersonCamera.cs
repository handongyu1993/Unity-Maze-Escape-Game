using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// 第三人称摄像机跟随脚本
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private Transform m_Target;
        [SerializeField] private Vector3 m_Offset = new Vector3(0, 5, -8);
        [SerializeField] private float m_SmoothSpeed = 5f;
        [SerializeField] private bool m_LookAtTarget = true;
        
        private Camera m_Camera;
        
        private void Start()
        {
            m_Camera = GetComponent<Camera>();
            
            // 如果没有设置目标，自动查找Player
            if (m_Target == null)
            {
                GameObject player = GameObject.Find("Player");
                if (player != null)
                {
                    m_Target = player.transform;
                }
            }
            
            // 设置摄像机初始位置
            if (m_Target != null)
            {
                transform.position = m_Target.position + m_Offset;
                if (m_LookAtTarget)
                {
                    transform.LookAt(m_Target);
                }
            }
        }
        
        private void LateUpdate()
        {
            if (m_Target == null) return;
            
            // 计算目标位置
            Vector3 targetPosition = m_Target.position + m_Offset;
            
            // 平滑移动到目标位置
            transform.position = Vector3.Lerp(transform.position, targetPosition, m_SmoothSpeed * Time.deltaTime);
            
            // 看向目标
            if (m_LookAtTarget)
            {
                transform.LookAt(m_Target);
            }
        }
        
        /// <summary>
        /// 设置跟随目标
        /// </summary>
        public void SetTarget(Transform target)
        {
            m_Target = target;
        }
        
        /// <summary>
        /// 设置摄像机偏移
        /// </summary>
        public void SetOffset(Vector3 offset)
        {
            m_Offset = offset;
        }
    }
}
