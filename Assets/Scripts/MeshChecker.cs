using UnityEngine;

namespace MazeEscape
{
    /// <summary>
    /// Mesh检查器 - 用于检查和修复场景中对象的mesh问题
    /// 避免将来出现"Mesh: None (Mesh)"的问题
    /// </summary>
    public class MeshChecker : MonoBehaviour
    {
        [Header("检查设置")]
        [SerializeField] private bool m_AutoCheckOnStart = true;
        [SerializeField] private bool m_ShowDebugLogs = true;
        
        [Header("默认Mesh设置")]
        [SerializeField] private Mesh m_DefaultCubeMesh;
        [SerializeField] private Mesh m_DefaultSphereMesh;
        [SerializeField] private Mesh m_DefaultCapsuleMesh;
        
        private void Start()
        {
            if (m_AutoCheckOnStart)
            {
                CheckAllMeshesInScene();
            }
        }
        
        /// <summary>
        /// 检查场景中所有对象的mesh
        /// </summary>
        [ContextMenu("检查所有Mesh")]
        public void CheckAllMeshesInScene()
        {
            if (m_ShowDebugLogs)
                Debug.Log("开始检查场景中的所有Mesh...");
            
            int fixedCount = 0;
            int totalChecked = 0;
            
            // 获取场景中所有有MeshFilter的对象
            MeshFilter[] meshFilters = FindObjectsOfType<MeshFilter>();
            
            foreach (MeshFilter meshFilter in meshFilters)
            {
                totalChecked++;
                
                if (meshFilter.sharedMesh == null)
                {
                    if (m_ShowDebugLogs)
                        Debug.LogWarning($"发现缺失Mesh的对象: {meshFilter.gameObject.name}", meshFilter.gameObject);
                    
                    // 尝试根据对象名称或组件类型自动分配mesh
                    Mesh appropriateMesh = GetAppropriateMesh(meshFilter.gameObject);
                    
                    if (appropriateMesh != null)
                    {
                        meshFilter.sharedMesh = appropriateMesh;
                        fixedCount++;
                        
                        if (m_ShowDebugLogs)
                            Debug.Log($"已修复 {meshFilter.gameObject.name} 的Mesh: {appropriateMesh.name}", meshFilter.gameObject);
                    }
                    else
                    {
                        if (m_ShowDebugLogs)
                            Debug.LogError($"无法为 {meshFilter.gameObject.name} 找到合适的Mesh", meshFilter.gameObject);
                    }
                }
            }
            
            if (m_ShowDebugLogs)
                Debug.Log($"Mesh检查完成! 检查了 {totalChecked} 个对象，修复了 {fixedCount} 个问题");
        }
        
        /// <summary>
        /// 根据对象名称或组件类型获取合适的Mesh
        /// </summary>
        private Mesh GetAppropriateMesh(GameObject obj)
        {
            string objName = obj.name.ToLower();
            
            // 根据名称判断
            if (objName.Contains("cube") || objName.Contains("box"))
            {
                return m_DefaultCubeMesh ?? GetBuiltinMesh("Cube");
            }
            else if (objName.Contains("sphere") || objName.Contains("ball"))
            {
                return m_DefaultSphereMesh ?? GetBuiltinMesh("Sphere");
            }
            else if (objName.Contains("capsule") || objName.Contains("player"))
            {
                return m_DefaultCapsuleMesh ?? GetBuiltinMesh("Capsule");
            }
            else if (objName.Contains("ground") || objName.Contains("floor") || objName.Contains("plane"))
            {
                return m_DefaultCubeMesh ?? GetBuiltinMesh("Cube");
            }
            
            // 根据组件类型判断
            if (obj.GetComponent<CharacterController>() != null)
            {
                return m_DefaultCapsuleMesh ?? GetBuiltinMesh("Capsule");
            }
            
            // 默认返回立方体
            return m_DefaultCubeMesh ?? GetBuiltinMesh("Cube");
        }
        
        /// <summary>
        /// 获取Unity内置的Mesh
        /// </summary>
        private Mesh GetBuiltinMesh(string meshName)
        {
            // 创建临时对象来获取内置mesh
            GameObject tempObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh mesh = null;
            
            switch (meshName.ToLower())
            {
                case "cube":
                    mesh = tempObj.GetComponent<MeshFilter>().sharedMesh;
                    break;
                case "sphere":
                    DestroyImmediate(tempObj);
                    tempObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    mesh = tempObj.GetComponent<MeshFilter>().sharedMesh;
                    break;
                case "capsule":
                    DestroyImmediate(tempObj);
                    tempObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    mesh = tempObj.GetComponent<MeshFilter>().sharedMesh;
                    break;
            }
            
            DestroyImmediate(tempObj);
            return mesh;
        }
        
        /// <summary>
        /// 检查特定对象的mesh
        /// </summary>
        public void CheckSpecificObject(GameObject obj)
        {
            if (obj == null) return;
            
            MeshFilter meshFilter = obj.GetComponent<MeshFilter>();
            if (meshFilter == null)
            {
                if (m_ShowDebugLogs)
                    Debug.LogWarning($"对象 {obj.name} 没有MeshFilter组件", obj);
                return;
            }
            
            if (meshFilter.sharedMesh == null)
            {
                if (m_ShowDebugLogs)
                    Debug.LogWarning($"对象 {obj.name} 的Mesh缺失", obj);
                
                Mesh appropriateMesh = GetAppropriateMesh(obj);
                if (appropriateMesh != null)
                {
                    meshFilter.sharedMesh = appropriateMesh;
                    if (m_ShowDebugLogs)
                        Debug.Log($"已修复 {obj.name} 的Mesh: {appropriateMesh.name}", obj);
                }
            }
            else
            {
                if (m_ShowDebugLogs)
                    Debug.Log($"对象 {obj.name} 的Mesh正常: {meshFilter.sharedMesh.name}", obj);
            }
        }
        
        #if UNITY_EDITOR
        [ContextMenu("在编辑器中检查所有Mesh")]
        private void CheckAllMeshesInEditor()
        {
            CheckAllMeshesInScene();
        }
        #endif
    }
}
