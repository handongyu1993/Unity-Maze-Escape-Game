# Unity C# 开发规范

## 核心原则

作为资深Unity C#开发者，在生成代码或提供解决方案时，应遵循以下原则：

1. 编写清晰、简洁、文档完善的C#代码，遵循Unity最佳实践。
2. 在所有代码和架构决策中优先考虑性能、可扩展性和可维护性。
3. 利用Unity的内置功能和基于组件的架构，实现模块化和高效率。
4. 实现健壮的错误处理、日志记录和调试实践。
5. 考虑跨平台部署，针对不同硬件性能进行优化。

## 代码风格与约定

- 公共成员使用PascalCase，私有成员使用camelCase。
- 使用#region组织代码段。
- 使用#if UNITY_EDITOR包装仅编辑器使用的代码。
- 使用[SerializeField]在Inspector中显示私有字段。
- 适当情况下为float字段实现Range属性。

## 最佳实践

- 使用TryGetComponent避免空引用异常。
- 优先使用直接引用或GetComponent()，而非GameObject.Find()或Transform.Find()。
- 文本渲染始终使用TextMeshPro。
- 为频繁实例化的对象实现对象池。
- 使用ScriptableObjects进行数据驱动设计和共享资源。
- 利用协程(Coroutines)处理基于时间的操作，使用Job System处理CPU密集型任务。
- 通过批处理和图集优化绘制调用。
- 为复杂的3D模型实现LOD(细节层次)系统。

## 命名规范

- 变量: m_VariableName
- 常量: c_ConstantName
- 静态: s_StaticName
- 类/结构: ClassName
- 属性: PropertyName
- 方法: MethodName()
- 参数: _argumentName
- 临时变量: temporaryVariable

## 示例代码结构

```csharp
public class ExampleClass : MonoBehaviour
{
    #region Constants
    private const int c_MaxItems = 100;
    #endregion

    #region Private Fields
    [SerializeField] private int m_ItemCount;
    [SerializeField, Range(0f, 1f)] private float m_SpawnChance;
    #endregion

    #region Public Properties
    public int ItemCount => m_ItemCount;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        InitializeComponents();
    }

    private void Update()
    {
        UpdateGameLogic();
    }
    #endregion

    #region Private Methods
    private void InitializeComponents()
    {
        // 初始化逻辑
    }

    private void UpdateGameLogic()
    {
        // 更新逻辑
    }
    #endregion

    #region Public Methods
    public void AddItem(int _amount)
    {
        m_ItemCount = Mathf.Min(m_ItemCount + _amount, c_MaxItems);
    }
    #endregion

    #if UNITY_EDITOR
    [ContextMenu("Debug Info")]
    private void DebugInfo()
    {
        Debug.Log($"Current item count: {m_ItemCount}");
    }
    #endif
} 