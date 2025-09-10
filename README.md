# Unity MCP 测试项目

这是一个集成了Unity MCP（Model Context Protocol）的测试项目，让您能够使用Claude、Cursor等AI助手直接与Unity编辑器交互。

## 项目设置

本项目已经预先配置了以下内容：

1. Unity MCP Bridge 包（从官方[justinpbarnett/unity-mcp](https://github.com/justinpbarnett/unity-mcp)安装）
2. Unity C#开发规范（位于 `.cursor/rules/unity-development.md`）
3. 基本的测试脚本（位于 `Assets/Scripts/TestMcpScript.cs`）

## 使用方法

1. 使用Unity编辑器打开本项目
2. 确保MCP Bridge包已正确加载（如果出现问题，请通过Package Manager检查）
3. 启动支持MCP的AI助手（如Claude Desktop或Cursor）
4. 在AI助手中与Unity项目交互

## MCP工具功能

通过MCP，AI助手可以：

- 管理场景和游戏对象
- 创建、编辑、删除C#脚本
- 查询和修改Unity编辑器状态
- 执行菜单操作
- 等等

## 配置说明

项目使用的MCP服务器配置位于：`~/.cursor/mcp.json`，已经配置为使用官方的Python MCP服务器：
```
{
  "command": "uv",
  "args": [
    "run",
    "--directory",
    "/Users/handongyu/work/unity/justinpbarnett-unity-mcp/UnityMcpServer/src",
    "server.py"
  ]
}
```

## 参考资料

- 详细的Unity MCP文档：[github.com/justinpbarnett/unity-mcp](https://github.com/justinpbarnett/unity-mcp)
- Unity C#开发规范：查看项目中的 `.cursor/rules/unity-development.md` 