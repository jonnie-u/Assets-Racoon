# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Assets Racoon is a Unity Editor tool that automates 3D model and texture setup for VRChat avatar creation. It streamlines the import process by automatically configuring FBX files for VRChat compatibility and organizing assets into proper directory structures.
Refer to the following file for detailed requirements and features: `./Documents/feature_specification.md`

## Development Commands

### Unity Development
- Open project in Unity 2022.3+ (VRChat compatible version)
- Access tool via Unity menu: `Tools > Setup Wizard`
- Test changes by using the Setup Wizard with sample FBX and texture files

### Package Management
- Package version is controlled in `Packages/jp.jonnie-u.assets-racoon/package.json`
- VRChat packages are managed through VPM resolver (automatically handled)
- Update dependencies using VRChat Creator Companion (VCC)

### Build and Release
- GitHub Actions automatically builds releases when version in package.json changes
- Release workflow creates both ZIP and UnityPackage formats
- VPM listing workflow builds package listing for VRChat Creator Companion distribution

## Architecture

### Core Components
- **FBXProcessor**: Handles FBX import settings and material extraction for VRChat compatibility
- **TextureProcessor**: Manages texture file organization and copying
- **SetupWizard**: Main UI window that orchestrates the entire setup process
- **StartUp**: Auto-launches wizard on first project open when FBX directory is missing

### VRChat Integration
- Uses official VRChat packages (`com.vrchat.core.bootstrap` and `com.vrchat.core.vpm-resolver`)
- Bootstrap package automatically installs VPM resolver on Unity startup
- VPM resolver handles VRChat package dependencies and provides package management UI

### Key Patterns
- Static processor classes for easy invocation from UI
- Constants class centralizes all configuration (paths, messages, UI text)
- Editor-only assembly definition prevents runtime inclusion
- Event-driven IMGUI UI with proper state management

### File Organization
- Main tool code: `Packages/jp.jonnie-u.assets-racoon/Editor/`
- VRChat packages: `Packages/com.vrchat.core.*/`
- Web distribution: `Website/` (VCC-compatible package listing)
- User assets organized into: `Assets/FBX/`, `Assets/Materials/`, `Assets/Textures/`

## Important Implementation Details

### FBX Processing Requirements
- Must set Animation Type to Humanoid for VRChat avatar compatibility
- Blend Shape Normals must be set to None
- Mesh read/write must be enabled
- Materials should be extracted to separate files

### VRChat Package Dependencies
- Bootstrap package must run before any VRChat-specific operations
- Package resolver provides UI at `VRChat SDK > Utilities > Package Manager`
- Always check VRChat SDK compatibility when updating Unity version

### Distribution Workflow
- Version changes in package.json trigger automatic GitHub releases
- Website builds VCC-compatible package listing deployed to GitHub Pages
- Package can be installed via VCC using repository URL or direct package import