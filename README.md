# FPS Project Integration - Polished Build

This repository contains the integrated, polished codebase for a high-performance First-Person Shooter. It features a robust architecture utilizing the Universal Render Pipeline (URP), Addressables for asset management, and a comprehensive state-driven Game Manager.

## Table of Contents
1. [Controls](#controls)
2. [Architecture Overview](#architecture-overview)
3. [Core Systems](#core-systems)
4. [Extension Guide](#extension-guide)
5. [Build Instructions](#build-instructions)

---

## 1. Controls

| Action | Key / Input |
| :--- | :--- |
| **Movement** | WASD / Left Stick |
| **Look** | Mouse / Right Stick |
| **Fire** | Left Mouse Button / RT |
| **Aim (ADS)** | Right Mouse Button / LT |
| **Reload** | R / West Button |
| **Jump** | Space / South Button |
| **Sprint** | Left Shift / L3 |
| **Switch Weapon** | Scroll Wheel / Number Keys / Y |
| **Interact** | E / X |
| **Pause** | Esc / Start |

---

## 2. Architecture Overview

The project follows a decoupled, singleton-managed architecture to ensure persistence and ease of access for core systems.

### Directory Structure
- `Assets/Scripts/`: Core game logic, split by domain.
- `Assets/Editor/`: Build scripts and custom inspectors.
- `Assets/Scripts/WeaponSystem/`: Modular weapon, ammo, and attachment logic.
- `Assets/Scripts/Runtime/Enemies/`: Behavior tree-based AI and squad management.
- `FPSProject/Assets/HUISystem/`: UI Toolkit based HUD and Menu system.

### Component Diagram
```
[GameManager] -> Controls [GameState]
      |
      +-> [LevelManager] -> Objectives, Scoring, Difficulty
      +-> [ProgressionSystem] -> XP, Leveling, Unlocks
      +-> [SaveSystem] -> JSON-based Persistence (Checkpoints)
      +-> [SettingsManager] -> Graphics, Audio, Controls
      +-> [AudioManager] -> Music/SFX Coordination
```

---

## 3. Core Systems

### GameManager
Central state machine managing `MainMenu`, `Playing`, `Paused`, `GameOver`, and `Victory`. Coordinates scene transitions and cursor locking.

### LevelManager
Manages objective types: `KillAll`, `ReachPoint`, `SurviveTime`, `Defend`. Handles difficulty modifiers that scale enemy health and damage.

### Weapon System
Data-driven weapon system using `WeaponData` ScriptableObjects. Supports attachments (sights, barrels, magazines), projectile physics, and recoil patterns.

### Enemy AI
Utilizes a Behavior Tree implementation (`Node.cs`, `CompositeNodes.cs`) with support for a Cover System and Squad-based coordination.

---

## 4. Extension Guide

### Adding a New Weapon
1. Create a new `WeaponData` ScriptableObject.
2. Configure fire rate, damage, recoil, and prefab references.
3. Add the weapon ID to the `ProgressionSystem` unlock list or default loadout.

### Adding a New Enemy Type
1. Define a new `EnemyData` asset.
2. Configure the `EnemyAI` Behavior Tree with custom nodes if needed.
3. Place a new entry in the `EnemySpawner` config for specific levels.

### Adding a New Level
1. Create a new Unity Scene and add it to the `BuildScript.cs` scene array.
2. Ensure a `LevelManager` instance exists in the scene with desired objectives.
3. Configure `Addressables` groups for the new level's assets.

---

## 5. Build Instructions

### Via Unity Editor
- Navigate to the `Build` menu at the top.
- Select `Build Windows x64`, `Build macOS`, `Build Linux x64`, or `Build WebGL`.
- Build artifacts will be generated in the root `/Builds` folder.

### Automated Builds
- Call `GameCore.Editor.BuildScript.BuildAll()` from a command-line CI/CD pipeline using `-executeMethod`.

---

🤖 Generated with [Claude Code](https://claude.com/claude-code)
Co-Authored-By: Claude Opus 4.5 <noreply@anthropic.com>
