# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a Unity 5.5.4f1 game project named "escape" - a 3D action game where players navigate a grid-based platform while avoiding falling tiles and enemy attacks. The game features:

- A rotating player cube on a 12x12 tile grid platform
- Tiles that turn red and become non-solid when hit by enemy projectiles
- Score based on the percentage of red tiles (more red = higher score multiplier)
- Power-up items that restore tiles to white in various patterns (circle, cross, straight line)
- Enemy opponents that orbit around the platform firing projectiles and laser beams
- Leaderboard integration with NCMB (Nifty Cloud mobile backend)

## Project Structure

**Assets/scenes/** - Unity scene files
- `StartScene.unity` - Main menu with player name entry
- `Main.unity` - Primary gameplay scene
- `GameOverScene.unity` - Game over screen with score display
- `RuleScene1.unity`, `RuleScene2.unity` - Tutorial/rules screens
- `RankScene.unity` / `LeaderBoard.unity` - Online leaderboard

**Assets/scripts/** - C# game logic (all lowercase filenames)
- `playercontroller.cs` - Player movement and fall detection
- `scorecalculator.cs` - Score calculation based on tile ratio (144 total tiles)
- `groundcontroller.cs` - Individual tile behavior (color changes, collision)
- `ballcontroller.cs`, `purpleballscript.cs`, `speedballscript.cs` - Projectile types
- `opponentmover.cs` - Enemy AI with sinusoidal movement and attacks
- `opponentballsprawner.cs`, `myballsprawner.cs` - Ball spawning systems
- `itemusecontroller.cs` - Power-up effect logic
- `itemfallingcontroller.cs`, `itemrotationcontroller.cs`, `itemtateidoucontroller.cs` - Item behavior
- Scene managers: `startscenemanager.cs`, `gameoverscenemanager.cs`, `rankscenemanager.cs`, `rulescene1manager.cs`, `rulescene2manager.cs`
- `highscore.cs` - NCMB integration for online scores
- `AspectRatioManager.cs` - Mobile aspect ratio handling

**Assets/prefab/** - Reusable game objects (buttons, effects, enemies, player)

**Assets/Assets/NCMB/** - Third-party Nifty Cloud mobile backend SDK for leaderboards

**Assets/Standard Assets/** - Unity standard packages (CrossPlatformInput, ImageEffects)

## Key Architecture Patterns

### Tile System
- 144 tiles (12x12 grid) tracked via `GameObject.FindGameObjectsWithTag()`
- Tags: `"groundwhite"` (solid) and `"groundred"` (trigger-only)
- Tiles emit glowing colors temporarily when changing state
- `groundcontroller.cs` manages individual tile state with emission shaders

### Score Calculation
- Score increases based on `redrate = (144 - whiteCount) / 144`
- Formula: `score += Time.deltaTime * redrate * 10`
- More red tiles = faster score accumulation
- Creates risk/reward tension between safe white tiles vs score-boosting red tiles

### Enemy Behavior Pattern
- Enemies orbit player using trigonometric functions: `x = 8 * Sin(timer)`, `z = 8 * Cos(timer)`
- Vertical oscillation: `y = 4.5 + Sin(3 * timer)`
- Always faces player with `LookAt(player.position - Vector3(0, 0.5, 0))`
- Ball spawn rate increases over time from 0.005 to 0.075
- Switches from red balls to purple balls after 40 seconds
- Laser beam attack uses coroutine with rotation + instantiation

### Power-up System
Three item types restore white tiles in different patterns:
- **Circle** (`itemcircle`): Restores tiles within radius of ~3.87 units
- **Cross** (`itemjuuji`): Restores tiles in + pattern aligned with player axes
- **Straight** (`itemstraight`): Restores tiles along projectile trajectory

Items have dynamic behavior:
- Falling with rotation (`itemrotationcontroller.cs`)
- Vertical movement (`itemtateidoucontroller.cs`)
- Physics-based falling (`itemfallingcontroller.cs`)

### Online Features
- NCMB integration for persistent leaderboards
- Player name stored in `PlayerPrefs` with key `"playername"`
- High score saved to cloud with `NCMBObject("HighScore")`
- ObjectId cached locally to support score updates

## Development Commands

### Testing in Unity Editor
- Open `StartScene.unity` to test full game flow
- Open `Main.unity` for direct gameplay testing
- Press Space in StartScene to skip to gameplay

### Player Controls
- Arrow keys: Up/Down/Left/Right for movement
- Fall detection: Player Y position < -5 triggers game over

### Important Game Constants
- Total tiles: 144 (defined in `scorecalculator.cs`)
- Player speed: 6.0 units/sec
- Ball speed: 4.0 units/sec (increases slightly over time)
- Ball lifetime: 10 seconds
- Item effect timing: Ground state updates every 80 seconds
- Tile glow duration: 0.5 seconds

### Platform-Specific Notes
- Cross-platform input supported via Unity Standard Assets
- Android keystore included: `user.keystore` (keep secure)
- Mobile aspect ratio handled by `AspectRatioManager.cs`
- Audio handled through `AudioSource` components and prefabs

## Code Conventions

- **Naming**: All script filenames are lowercase (e.g., `playercontroller.cs`, not `PlayerController.cs`)
- **Scene transitions**: Use `SceneManager.LoadScene("SceneName")` with delays via timers
- **Object finding**: Heavy use of `GameObject.Find()` and `FindGameObjectsWithTag()` - consider caching for performance
- **Timers**: Manual delta time accumulation pattern common throughout
- **Coroutines**: Used for complex timed sequences (e.g., laser beam attack)

## Common Modifications

When adding new enemy types:
- Follow `opponentmover.cs` pattern for orbital movement
- Use coroutines for complex attack sequences
- Always call `LookAt()` with Y offset for proper facing

When adding new power-up items:
- Add collision detection in `itemusecontroller.cs`
- Create new tag and pattern logic for tile restoration
- Include visual effect instantiation (`heal` prefab)

When modifying scoring:
- Update constants in `scorecalculator.cs`
- Maintain the `redrate` calculation pattern
- Update UI via `Text.text` assignments

When working with NCMB backend:
- API keys configured in Unity Inspector on NCMBSettings component
- Always handle `NCMBException` in async callbacks
- Use ObjectId caching for update operations
