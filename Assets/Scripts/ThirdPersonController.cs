using UnityEngine;

namespace MazeEscape
{
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float m_Speed = 5f;
        [SerializeField] private float m_RunSpeed = 8f;
        [SerializeField] private float m_JumpHeight = 2f;
        
        [Header("Camera")]
        [SerializeField] private Transform m_CameraTarget;
        [SerializeField] private float m_CameraDistance = 5f;
        [SerializeField] private float m_CameraHeight = 2f;
        
        private CharacterController m_Controller;
        private Camera m_Camera;
        private Vector3 m_Velocity;
        private bool m_IsGrounded;
        
        private void Awake()
        {
            m_Controller = GetComponent<CharacterController>();
            m_Camera = GetComponentInChildren<Camera>();
            
            if (m_CameraTarget == null)
                m_CameraTarget = transform;
        }
        
        private void Start()
        {
            SetupCamera();
        }
        
        private void Update()
        {
            HandleMovement();
            HandleJump();
            HandleCamera();
        }
        
        private void HandleMovement()
        {
            if (m_Controller == null) return;
            
            m_IsGrounded = m_Controller.isGrounded;
            
            if (m_IsGrounded && m_Velocity.y < 0)
            {
                m_Velocity.y = -2f;
            }
            
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            
            Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
            
            if (direction.magnitude >= 0.1f)
            {
                float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? m_RunSpeed : m_Speed;
                m_Controller.Move(direction * currentSpeed * Time.deltaTime);
                
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
                }
            }
        }
        
        private void HandleJump()
        {
            if (m_Controller == null) return;
            
            if (Input.GetButtonDown("Jump") && m_IsGrounded)
            {
                m_Velocity.y = Mathf.Sqrt(m_JumpHeight * -2f * -9.81f);
            }
            
            m_Velocity.y += -9.81f * Time.deltaTime;
            m_Controller.Move(m_Velocity * Time.deltaTime);
        }
        
        private void HandleCamera()
        {
            if (m_Camera == null) return;
            
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            
            Vector3 currentRotation = m_Camera.transform.eulerAngles;
            float newX = currentRotation.x - mouseY;
            
            if (newX > 180f)
                newX -= 360f;
            newX = Mathf.Clamp(newX, -30f, 60f);
            
            m_Camera.transform.rotation = Quaternion.Euler(newX, currentRotation.y + mouseX, 0f);
            
            Vector3 targetPosition = m_CameraTarget.position - m_Camera.transform.forward * m_CameraDistance + Vector3.up * m_CameraHeight;
            m_Camera.transform.position = Vector3.Lerp(m_Camera.transform.position, targetPosition, Time.deltaTime * 5f);
        }
        
        private void SetupCamera()
        {
            if (m_Camera == null) return;
            
            m_Camera.transform.position = m_CameraTarget.position - Vector3.forward * m_CameraDistance + Vector3.up * m_CameraHeight;
            m_Camera.transform.LookAt(m_CameraTarget.position + Vector3.up * 1.5f);
        }
        
        public void ResetPosition(Vector3 position)
        {
            if (m_Controller != null)
            {
                m_Controller.enabled = false;
                transform.position = position;
                m_Controller.enabled = true;
            }
            else
            {
                transform.position = position;
            }
            
            m_Velocity = Vector3.zero;
        }
        
        public void SetMouseLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        }
    }
}