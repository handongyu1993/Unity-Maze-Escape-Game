# Unity Maze Escape Game - 开发规则和最佳实践

## 🎯 项目概述
这是一个使用Unity 2022.3.23f1开发的3D迷宫逃脱游戏，具有完整的游戏循环和可自定义的迷宫生成系统。

## 🚨 常见问题及解决方案

### 1. 渲染问题 - 天空盒背景
**问题**: 游戏场景只显示天空盒，看不到3D对象
**原因**: 摄像机Clear Flags设置为Skybox，且3D对象缺少Mesh数据
**解决方案**:
- 使用CameraFixer.cs脚本设置Clear Flags为SolidColor
- 确保所有3D对象都有MeshRenderer和MeshFilter组件
- 为对象分配正确的Mesh（Cube, Sphere, Capsule等）
- 使用Unity内置材质或创建自定义材质

**代码示例**:
```csharp
// CameraFixer.cs
private void Start()
{
    Camera cam = GetComponent<Camera>();
    cam.clearFlags = CameraClearFlags.SolidColor;
    cam.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
}
```

### 2. 空引用异常 - PlayerController
**问题**: NullReferenceException in PlayerController.HandleMouseLook()
**原因**: m_PlayerCamera为null，GetComponent<Camera>()找不到摄像机
**解决方案**:
- 使用GetComponentInChildren<Camera>(true)查找子对象中的摄像机
- 添加空值检查
- 确保摄像机正确设置为Player的子对象

**代码示例**:
```csharp
private void Awake()
{
    m_CharacterController = GetComponent<CharacterController>();
    m_PlayerCamera = GetComponentInChildren<Camera>(true); // 包含非激活对象
}

private void HandleMouseLook()
{
    if (!m_IsMouseLookEnabled || m_PlayerCamera == null) return;
    // 处理鼠标视角逻辑
}
```

### 3. UI显示问题 - 字体太小和重叠
**问题**: UI文字显示很小，元素重叠
**解决方案**:
- 使用localPosition而不是anchoredPosition进行精确定位
- 设置合适的字体大小（48px以上）
- 配置CanvasScaler为ScaleWithScreenSize
- 使用一致的Y坐标，通过X坐标控制水平间距

**代码示例**:
```csharp
// 正确的UI定位方式
TimeText.localPosition = new Vector3(-741.7047f, 468.7f, 0f);
LevelText.localPosition = new Vector3(-458.0f, 468.7f, 0f);
ScoreText.localPosition = new Vector3(-157.0f, 468.7f, 0f);

// CanvasScaler配置
CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
scaler.referenceResolution = new Vector2(1920, 1080);
scaler.matchWidthOrHeight = 0.5f;
```

### 4. 迷宫生成逻辑错误
**问题**: 迷宫生成位置错误，出口不显示
**解决方案**:
- 修复InitializeMaze()逻辑：初始化为false（墙壁）
- 修复GenerateMazeRecursive()：设置路径为true
- 添加迷宫居中逻辑：计算centerOffset
- 确保出口正确创建并添加MazeExit脚本

**代码示例**:
```csharp
private void InitializeMaze()
{
    m_Maze = new bool[m_Width, m_Height];
    // 初始化为墙壁（false）
    for (int x = 0; x < m_Width; x++)
    {
        for (int y = 0; y < m_Height; y++)
        {
            m_Maze[x, y] = false;
        }
    }
}

private void CreateMazeGeometry()
{
    // 计算迷宫中心偏移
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
                CreateFloor(position); // true = 路径 = 地面
            }
            else
            {
                CreateWall(position); // false = 墙壁
            }
        }
    }
}
```

### 5. 鼠标控制问题
**问题**: 鼠标被锁定，无法操作UI
**解决方案**:
- 默认不锁定鼠标，允许UI操作
- 使用ESC键切换鼠标锁定状态
- 区分UI模式和游戏模式

**代码示例**:
```csharp
private void Start()
{
    // 默认不锁定鼠标，让玩家可以操作UI
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

private void HandleMouseToggle()
{
    if (Input.GetKeyDown(KeyCode.Escape))
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            m_IsMouseLookEnabled = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            m_IsMouseLookEnabled = true;
        }
    }
}
```

### 6. 编译错误处理
**问题**: CS1628, CS0122等编译错误
**解决方案**:
- 在lambda表达式中避免使用ref参数
- 将需要外部访问的方法设为public
- 使用局部变量而不是ref参数

**代码示例**:
```csharp
// 错误写法
slider.onValueChanged.AddListener((value) => {
    text.text = label + ": " + value.ToString("F1"); // text是ref参数
});

// 正确写法
slider.onValueChanged.AddListener((value) => {
    labelText.text = label + ": " + value.ToString("F1"); // 直接使用局部变量
});
```

### 7. RectTransform组件缺失
**问题**: MissingComponentException: There is no 'RectTransform' attached to the "Fill Area" game object
**解决方案**:
- 在创建UI对象时，确保添加RectTransform组件
- 使用AddComponent<RectTransform>()而不是GetComponent<RectTransform>()

**代码示例**:
```csharp
GameObject fillArea = new GameObject("Fill Area");
fillArea.transform.SetParent(sliderObj.transform, false);
RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>(); // 添加组件
fillAreaRect.anchorMin = Vector2.zero;
fillAreaRect.anchorMax = Vector2.one;
```

### 8. 中文乱码问题
**问题**: UI中文字符显示为乱码
**解决方案**:
- 将中文文本改为英文，避免字体兼容性问题
- 或者使用支持中文的字体资源

## 🛠️ 开发最佳实践

### 1. 组件检查
- 在修改GameObject之前，先检查其组件状态
- 使用MeshChecker.cs自动检查和修复Mesh问题
- 确保所有必要的组件都已添加

### 2. UI开发规范
- 使用TextMeshPro而不是UnityEngine.UI.Text
- 设置合适的字体大小（最小48px）
- 使用localPosition进行精确定位
- 配置CanvasScaler实现自适应缩放

### 3. 脚本架构
- 使用命名空间MazeEscape组织代码
- 实现单例模式用于管理器类
- 添加详细的注释和文档
- 使用#region组织代码段

### 4. 调试技巧
- 使用Debug.Log输出关键信息
- 在关键方法中添加空值检查
- 使用try-catch处理可能的异常
- 定期检查Unity控制台错误

### 5. 性能优化
- 减少不必要的Debug.Log调用
- 使用对象池管理频繁创建的对象
- 优化UI更新频率
- 合理使用协程和异步操作

## 📁 项目结构规范

```
Assets/
├── Scripts/           # 游戏脚本
│   ├── Core/              # 核心系统
│   ├── UI/                # UI相关
│   ├── Gameplay/          # 游戏逻辑
│   └── Utils/             # 工具类
├── Scenes/            # 游戏场景
├── Materials/         # 材质文件
├── Prefabs/           # 预制体
└── Audio/             # 音频文件
```

## 🎮 游戏设计原则

### 1. 用户体验
- 提供清晰的控制说明
- 实现直观的UI交互
- 支持多种输入方式
- 提供实时反馈

### 2. 可扩展性
- 模块化设计
- 参数化配置
- 插件式架构
- 数据驱动

### 3. 稳定性
- 全面的错误处理
- 边界条件检查
- 优雅的降级处理
- 完整的测试覆盖

## 🔧 工具和插件

### 1. 必需插件
- TextMeshPro: UI文本渲染
- Unity MCP: 开发辅助工具

### 2. 推荐插件
- ProBuilder: 3D建模
- Cinemachine: 摄像机控制
- Post Processing: 后处理效果

## 📝 版本控制规范

### 1. Git提交规范
- 使用清晰的提交信息
- 按功能分组提交
- 定期同步到远程仓库
- 使用分支管理功能开发

### 2. 文件管理
- 使用.gitignore忽略临时文件
- 定期清理无用文件
- 保持项目结构清晰
- 文档与代码同步更新

## 🚀 部署和发布

### 1. 构建配置
- 设置正确的构建设置
- 优化构建参数
- 测试多平台兼容性
- 处理依赖关系

### 2. 发布准备
- 创建发布说明
- 准备截图和视频
- 编写用户手册
- 设置版本号

## 🎯 开发流程

### 1. 问题排查顺序
1. 检查Unity控制台错误
2. 验证组件是否正确添加
3. 检查对象引用是否为空
4. 确认脚本编译无错误
5. 测试功能是否正常工作

### 2. 功能开发流程
1. 设计功能架构
2. 创建基础脚本
3. 实现核心逻辑
4. 添加UI交互
5. 测试和调试
6. 优化性能
7. 文档更新

### 3. 代码审查要点
- 空值检查是否完整
- 错误处理是否合理
- 性能是否优化
- 代码是否可读
- 注释是否充分

---

**最后更新**: 2024年9月
**维护者**: handongyu
**Unity版本**: 2022.3.23f1
