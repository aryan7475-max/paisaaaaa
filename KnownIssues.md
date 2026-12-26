# Known Issues - FPS Project Integration
Version: 1.0.0

## 1. Gameplay & AI
- **AI Pathfinding**: In complex interiors, enemies may occasionally get stuck on thin geometry. Recommend adding NavMesh obstacles or increasing NavMesh Agent radius.
- **Physics Clipping**: High-velocity projectiles may occasionally pass through very thin colliders if frame rate drops significantly. (Addressed with Continuous Collision Detection on Projectile rigidbodies).
- **Stamina Recovery**: If sprinting is held while stamina is zero, recovery might stutter until the key is released.

## 2. Technical & Performance
- **WebGL Memory**: Browser memory limits (approx. 2GB for 32-bit browsers) may cause crashes if high-res textures are not properly downscaled in Addressables.
- **Input Lag (WebGL)**: Small input delay may be perceived in some browsers. Desktop standalone builds are the recommended platform for competitive play.
- **Mac Silicon Support**: Universal builds are supported, but debugging via Rosetta may show slight performance overhead compared to native ARM64.

## 3. Save / Load
- **Checkpoint Overlap**: If multiple checkpoints are triggered in rapid succession, the save system might prioritize the first one while the second is still being serialized.
- **Level Transitions**: Loading a scene from a checkpoint in Level 2 while the player is currently in Level 3 may require a manual inventory cleanup if specific story items were held.

## 4. UI / UX
- **Ultrawide Monitors**: HUD elements may appear stretched or misplaced on aspect ratios wider than 21:9 if the UI Toolkit Flexbox is not configured with fixed aspect ratios for certain sub-panels.
- **Settings Persistence**: Some graphics changes (like Resolution) may require a game restart on Linux depending on the window manager (Wayland/X11).

## 5. Upcoming Optimizations
- **Compute Shader Particle System**: Plan to migrate current VFX system to Compute Shaders for massive-scale battles.
- **Audio Spatialization**: Advanced HRTF spatialization is currently disabled to maintain WebGL compatibility; planned for Standalone-only branch.

Co-Authored-By: Claude Opus 4.5 <noreply@anthropic.com>
