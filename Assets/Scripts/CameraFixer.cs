using UnityEngine;

namespace MazeEscape
{
    public class CameraFixer : MonoBehaviour
    {
        private Camera m_Camera;
        
        private void Start()
        {
            m_Camera = GetComponent<Camera>();
            if (m_Camera != null)
            {
                m_Camera.clearFlags = CameraClearFlags.SolidColor;
                m_Camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
                Debug.Log("Camera clear flags set to SolidColor");
            }
        }
    }
}