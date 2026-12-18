# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Status

Branch `godot-conversion`: the game is ported from MonoGame to **Godot 4.8 (.NET / C#)** and MonoGame is gone. The original MonoGame source is in git history (before the port commit) if a behavior needs checking.

## Rules

- **C# only.** No GDScript (`.gd`) files.
- The Godot project lives at the **repo root**: scenes in `res://Scenes`, scripts in `res://Scripts`. Keep subfolders to a minimum.
- Keep the game's architecture (layers, ECS, design patterns below).
- Commits, pushes, issues and PRs go out under the user's name only, with no Claude attribution lines.

## Build & Run

From the repo root:

- **Build C#:** `dotnet build TouhouFangame.csproj`
- **Open editor:** `godot-mono --editor --path .`
- **Run game:** `godot-mono --path .`
- **Headless import check:** `godot-mono --headless --editor --quit-after 60 --path .`
- **Tests:** `godot-mono --headless --path . --fixed-fps 60 res://Scenes/GameTests.tscn` (exit code 0 = pass)
- **Tests with screenshots:** add `-- --screenshots=DIR` and drop `--headless`. Godot skips rendering while its window is minimized (e.g. screen locked); then run it inside `kwin_wayland --virtual --xwayland --width 640 --height 480 <script>` with `--display-driver x11`.

Project files: `project.godot` (main scene `res://Scenes/Main.tscn`, 640×480 viewport, stretch mode `viewport`, nearest filtering), `TouhouFangame.csproj` (`Godot.NET.Sdk/4.8.0`, `net10.0`, Newtonsoft.Json), `TouhouFangame.sln`.

`Scripts/GameTests.cs` subclasses `Main`, plays the real game with simulated key presses (all three heroines, pause, settings, key/shader config, retry/win screens, every shader), checks that all data and sprites load, and fails on any exception or engine error.

## Layout

- `Scenes/Main.tscn` + `Scripts/Main.cs` — entry node (was `Game1`): loads fonts, sprite sheets, shaders and sounds, then runs `SceneManager.Update`/`Draw` each frame. Game scenes are code-driven `IScene` classes, not `.tscn` files.
- `Scripts/Canvas.cs` — `Canvas` (the SpriteBatch replacement: immediate-mode drawing on a `CanvasItem` from `_Draw`), `GameFont`, `SpriteFlip`, and `Rect2I`/`Texture2D` extension members (`X`, `Width`, `Bottom`, `Bounds`, …). Tints use premultiplied alpha (`Colors.White * 0.5f`); `Canvas.Straight` converts.
- `Scripts/DataAccess/` — JSON loaders (read `res://Data/...` through `Godot.FileAccess`) and DTOs.
- `Scripts/Logic/` — ECS (`Components/`, `Systems/LogicSystems/`, `Systems/RenderingSystems/`, `Entities/`), `Builders/`, `Commands/`, `Controllers/`, `Managers/`, `Strategies/`, `Utilities/` (`EntityDataGenerator`, particles, transitions). `Utilities/Usings.cs` holds the global usings (System, Godot, BulletHellGame).
- `Scripts/Presentation/` — `Scenes/` (`MainMenuScene`, `CharacterSelectScene`, `TestLMScene` = the playable level, `PausedScene`, `SettingsScene`, `WinScene`, …) and `UI/`.
- `Scripts/BulletHell.ECS/` — separate struct-style ECS experiment (`World`, `Archetype`, …), not used by the game.
- `Data/` — game content JSON (characters, shots, shot types, bombs, enemies, levels/waves, movement and bullet patterns, sprite sheet rects).
- `Content/` — `SpriteSheets/` (+ rects in `Data/SpriteSheets/*.json`), `Sprites/`, `Music/`, `Sounds/`, `Fonts/`, `Shaders/*.gdshader` (CRT, Glitch, MagicAura post-process shaders, shown on a full-screen `ColorRect` when enabled). Commit `.import` files.

Engine mapping from the MonoGame original: `GameTime` → `double delta`; `Rectangle` → `Rect2I`; `SpriteBatch` → `Canvas`; `SpriteFont` → `GameFont`; `Keys` → `Key` (polled by `InputManager`); `Song`/`SoundEffect` → `AudioStreamPlayer` nodes under `Main`; `Effect` → `ShaderMaterial`; keybindings saved to `user://keybindings.json`.

**Design patterns to keep:** Builder (entity construction), Singleton (`InputManager`, `TextureManager`, …), Observer (UI updates), State (scenes + `SceneManager`), Facade (`EntityDataGenerator`), Flyweight (`TextureManager` textures vs. per-sprite state), Strategy (`ICollisionStrategy`).

## Known content gaps (from the original game)

- Only Reimu's shots are defined in `Data/Shots`; Marisa's and Sakuya's shot files contain only a description, so their loaders log "PowerLevels" errors and those characters come from `EntityDataGenerator` instead.
- Some enemies have no movement pattern ("Movement pattern '' not found").

## Assets

WAV files must not contain data past their declared RIFF size: Godot 4.8's WAV importer misreads it, floods errors and crashes the editor. The Touhou SE `.wav` files were truncated to their RIFF size for this reason.

## Credits

- **Developers:** Ross Kugler, Huy Ky, Dylan Gyori, Linh Nguyen, Toufic Majdalani, Ben Bordon
- **Inspiration:** ZUN / Touhou Project
