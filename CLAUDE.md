# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a Unity 2022.3.23f1 project that integrates Model Context Protocol (MCP) for AI assistant interaction with Unity Editor. The project serves as a test environment for MCP functionality and includes sample game components following Unity best practices.

## MCP Integration

The project uses two MCP packages:
- `com.gamelovers.mcp-unity`: Main MCP Unity integration package
- `com.justinpbarnett.unity-mcp`: Unity MCP Bridge for editor interaction

MCP server configuration is in `.mcp.json` with Node.js server running on port 8090. MCP settings are configured in `ProjectSettings/McpUnitySettings.json`.

## Code Architecture

### Namespace Structure
- `CreativeGame`: Main namespace for game-specific components
- Global namespace: Used for MCP test scripts and utilities

### Key Components
- **GameManager**: Singleton pattern managing game state, cursor control, and scene operations
- **PlayerController**: Character movement with camera-relative controls, jumping, and interaction system
- **IInteractable Interface**: Contract for interactive objects in the scene
- Various interactive components (ColorChangingCube, MovingPlatform, etc.)

### Architecture Patterns
- Singleton pattern for GameManager
- Component-based architecture following Unity conventions
- Interface-based interaction system
- Region-organized code structure (#region directives)

## Development Commands

Since this is a Unity project, development is primarily done through Unity Editor:
- Open project in Unity Editor 2022.3.23f1
- Build: File → Build Settings → Build (or Ctrl+Shift+B)
- Play Mode: Enter/Exit play mode for testing (Space or Ctrl+P)
- Console: Window → General → Console for debug output

No external build systems (npm, gradle, etc.) are configured.

## Code Style Guidelines

Follows Unity C# conventions as defined in `.cursor/rules/unity-development.md`:

- **Naming**: PascalCase for public members, camelCase for private members
- **Field Prefixes**: `m_` for private fields, `c_` for constants, `s_` for static
- **Parameter Naming**: Underscore prefix (e.g., `_argumentName`)
- **Code Organization**: Use `#region` directives to organize code sections
- **Unity-Specific**: Use `[SerializeField]` for Inspector fields, `#if UNITY_EDITOR` for editor-only code
- **Performance**: Prefer `TryGetComponent()`, avoid `GameObject.Find()`, use object pooling for frequent instantiation

## Scene Structure

- **SampleScene.unity**: Default Unity scene
- **CreativeGame.unity**: Main game scene with interactive elements

## Key Scripts Location

All C# scripts are in `Assets/Scripts/`:
- Core systems: GameManager.cs, PlayerController.cs
- Interaction system: IInteractable.cs, InteractionButton.cs
- Game objects: ColorChangingCube.cs, MovingPlatform.cs, RotatingObject.cs
- MCP testing: TestMcpScript.cs, TestMcpScriptNew.cs

## Dependencies

Key Unity packages:
- TextMeshPro (3.0.6) - for all text rendering
- Newtonsoft JSON (3.2.1) - for JSON serialization
- Standard Unity modules for physics, UI, animation