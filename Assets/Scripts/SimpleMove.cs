using UnityEngine;

namespace MazeEscape
{
    public class SimpleMove : MonoBehaviour
    {
        [SerializeField] private float m_Speed = 5f;
        
        private CharacterController m_Controller;
        
        private void Awake()
        {
            m_Controller = GetComponent<CharacterController>();
        }
        
        private void Update()
        {
            if (m_Controller == null) return;
            
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            
            Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
            
            if (direction.magnitude >= 0.1f)
            {
                m_Controller.Move(direction * m_Speed * Time.deltaTime);
                
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
                }
            }
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log("Space key pressed - Player movement working!");
            }
        }
    }
}