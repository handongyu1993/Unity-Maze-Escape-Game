using UnityEngine;

namespace MazeEscape
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float m_MoveSpeed = 10f;
        [SerializeField] private float m_RunSpeed = 15f;
        [SerializeField] private float m_JumpHeight = 2f;
        
        [Header("Mouse Look Settings")]
        [SerializeField] private float m_MouseSensitivity = 100f;
        [SerializeField] private float m_MaxLookAngle = 80f;
        
        private CharacterController m_CharacterController;
        private Camera m_PlayerCamera;
        private Vector3 m_Velocity;
        private bool m_IsGrounded;
        private float m_XRotation = 0f;
        private bool m_IsMouseLookEnabled = true;
        
        private void Awake()
        {
            m_CharacterController = GetComponent<CharacterController>();
            m_PlayerCamera = GetComponentInChildren<Camera>();
        }
        
        private void Start()
        {
            // 默认不锁定鼠标，让玩家可以操作UI
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        private void Update()
        {
            HandleMovement();
            HandleJump();
            HandleMouseToggle();
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log("Space key pressed - Player movement working!");
            }
        }
        
        private void HandleMouseToggle()
        {
            // 按ESC键切换鼠标锁定状态
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Cursor.lockState == CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    m_IsMouseLookEnabled = false;
                    Debug.Log("Mouse unlocked - UI mode");
                }
                else
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    m_IsMouseLookEnabled = true;
                    Debug.Log("Mouse locked - Game mode");
                }
            }
            
            // 只有在鼠标锁定时才处理鼠标视角
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                HandleMouseLook();
            }
        }
        
        private void HandleMouseLook()
        {
            if (!m_IsMouseLookEnabled || m_PlayerCamera == null) return;
            
            float mouseX = Input.GetAxis("Mouse X") * m_MouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * m_MouseSensitivity * Time.deltaTime;
            
            transform.Rotate(Vector3.up * mouseX);
            
            m_XRotation -= mouseY;
            m_XRotation = Mathf.Clamp(m_XRotation, -m_MaxLookAngle, m_MaxLookAngle);
            m_PlayerCamera.transform.localRotation = Quaternion.Euler(m_XRotation, 0f, 0f);
        }
        
        private void HandleMovement()
        {
            if (m_CharacterController == null) return;
            
            m_IsGrounded = m_CharacterController.isGrounded;
            
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            
            Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
            moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);
            
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentSpeed = isRunning ? m_RunSpeed : m_MoveSpeed;
            
            Vector3 move = moveDirection * currentSpeed * Time.deltaTime;
            m_CharacterController.Move(move);
            
            // Debug movement (reduced frequency)
            if (horizontal != 0 || vertical != 0)
            {
                if (Time.frameCount % 30 == 0) // Only log every 30 frames
                {
                    Debug.Log($"Player moving: H={horizontal:F2}, V={vertical:F2}");
                }
                
                // 播放脚步声
                PlayFootstepSound();
            }
            
            if (m_IsGrounded && m_Velocity.y < 0)
            {
                m_Velocity.y = -2f;
            }
            
            m_Velocity.y += -9.81f * Time.deltaTime;
            m_CharacterController.Move(m_Velocity * Time.deltaTime);
        }
        
        private void HandleJump()
        {
            if (m_CharacterController == null) return;
            
            if (Input.GetButtonDown("Jump") && m_IsGrounded)
            {
                m_Velocity.y = Mathf.Sqrt(m_JumpHeight * -2f * -9.81f);
                PlayJumpSound();
            }
        }
        
        private void PlayFootstepSound()
        {
            AudioManager audioManager = AudioManager.Instance;
            if (audioManager != null)
            {
                audioManager.PlayFootstepSound();
            }
        }
        
        private void PlayJumpSound()
        {
            AudioManager audioManager = AudioManager.Instance;
            if (audioManager != null)
            {
                // 这里可以添加跳跃音效
                Debug.Log("播放跳跃音效");
            }
        }
        
        public void SetMouseLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
            m_IsMouseLookEnabled = locked;
        }
        
        public void ResetPosition(Vector3 position)
        {
            if (m_CharacterController == null) return;
            
            m_CharacterController.enabled = false;
            transform.position = position;
            m_CharacterController.enabled = true;
            m_Velocity = Vector3.zero;
        }
    }
}