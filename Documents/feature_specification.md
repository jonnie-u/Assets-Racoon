# Feature Specification Document for Unity VRChat Avatar Automation Tool “VRC Racoon”

## Overview  
VRC Racoon is a Unity editor extension tool that automates the workflow for VRChat avatar creation, from FBX import to final upload.

## Key Features

### Automatic FBX File Placement  
Creates an `FBX` folder under the `Assets` directory and copies the imported FBX files into it.

### Automatic FBX Import Settings Configuration  
Automatically optimizes the import settings for the copied FBX files.

#### Model Settings  
- Do not import cameras from FBX  
- Do not import lights from FBX  
- Enable mesh read/write  
- Set Blend Shape Normals to None  

#### Rig Settings  
- Set Animation Type to Humanoid  

### Automatic Prefab Placement in Hierarchy  
Creates a prefab object based on the configured FBX and places it into the scene hierarchy.

### Material Extraction  
Extracts materials from the FBX and copies them to the `Assets` folder  
- Automatically assigns texture files  
- Optimizes material properties  

### Automatic Texture Folder Placement  
Creates a `Textures` folder under the `Assets` directory and copies the imported folders into it.

### Texture Processing  
- Optimizes texture size  
- Automatically adjusts compression settings  
- Configures mipmap settings  

### VRC SDK Avatar Configuration Automation  
Automatically sets up the VRC Avatar Descriptor  
- Sets the view position  
- Automatically assigns lip sync  
- Configures eye look settings  

### Physics Bone Component Configuration  
- Automatically adds and configures Physics Bone components  
  Creates a directory named `PhysBone` under the avatar object in the hierarchy for bones starting with `pb_root`, and sets PhysBone components.  
  For example, a GameObject named `pb_root_hair` will be set as `hair`.

## Technical Requirements

### Architecture  
- Unity project framework based on best practices  
- Test-driven development  
- Lightweight MVVM architecture

```
Model  
├── Data management  
└── Business logic  

View  
├── EditorWindow UI  
├── Inspector GUI  
└── Scene View rendering  

ViewModel/Controller  
├── Mediates between View and Model  
├── Command processing  
└── Data binding  
```

### Development Environment  
- Unity 2022.3 LTS or later  
- VRChat SDK3 - Avatars  
- C# (.NET Framework)  

### Required Packages  
- VRChat SDK - Avatars  
- Unity Timeline  

## Error Handling

- Displays error messages in the log output area  
- Expected errors are logged at the Warn level  

### Expected Errors  
- Corrupted or invalid FBX files  
- Missing required shader packages  
- Out of memory  

### Handling Methods  
- Output detailed error logs  
- Stepwise rollback of processing  
- Show user suggestions for correction  
- Auto-repair functionality (where possible)  

## Quality Assurance

Ensures quality through unit testing based on test-driven development and manual visual testing.
