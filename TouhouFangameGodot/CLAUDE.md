# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Structure

**Godot 4.8 project converted from MonoGame C# bullet hell fangame.**
Original project: 185 C# files, MonoGame 3.8, net8.0, WinExe.
This Godot version: GDScript, Godot 4.8, resource-based architecture.

## Project Setup

**Open in Godot:** Open `TouhouFangameGodot/project.godot` in Godot 4.8 editor.
**Directory:** `TouhouFangameGodot/` — this is the Godot project root.
**Scenes:** `res://Scenes/` — all game scenes.
**Scripts:** `res://Scripts/` — GDScript modules.
**Data:** `res://Data/` — JSON and resource files.
**UI:** `res://UI/` — control nodes and interfaces.

## Build & Run

**Editor:** Open `project.godot` in Godot 4.8 and press **Run** (F5).
**Export:** Project → Export → Export preset → Export as `.pck` or `.app` bundle.
**Platforms:** PC (Linux/macOS/Windows), Mobile (Android/iOS via GDExtension).

## GDScript Development

**GDScript version:** 4.0 (Godot 4.8 native).
**Typing:** Optional static typing encouraged — use `var`, `int`, `float`, `NodePath`, `Array`, `Dictionary`.
**Functions:** `_ready()`, `_process(delta)`, `_unhandled_input(event)`, `_physics_process(delta)`.
**Signals:** Connect via node icons or `emit_signal("name", args)`.
**Resources:** Use `ResourceLoader.load("res://path")` or `preload("res://path")`.

## Data-Driven Development

This project is resource-driven. Godot resources replace the MonoGame JSON loaders:

- **Character data:** `res://Data/Characters/` — preload as `PackedScene` or `Resource`
- **Enemy data:** `res://Data/Enemies/EnemyData.json` → `Resource` or `PackedScene`
- **Bullet patterns:** `res://Data/BulletPatterns/` — `Resource` files
- **Level data:** `res://Data/Levels/` — `Resource` files (levels, waves, weapons, loots)
- **Shot types:** `res://Data/ShotTypes/` — `Resource` files
- **Movement patterns:** `res://Data/MovementPatterns/` — `Resource` files
- **Sprite sheets:** `res://Data/SpriteSheets/` → `Texture2D` + metadata
- **Shot data:** `res://Data/Shots/` — `Resource` files

**Data loading:** Replace MonoGame `DataAccess/Loaders` with Godot `preload()` / `ResourceLoader.load()`.
**DTOs** replaced by Godot `Resource` classes or `Dictionary` objects.

## Architecture: Node-Based Scene System

Replaces MonoGame's 4-layer + ECS:

1. **Scenes** (`res://Scenes/`) — each Scene is a `Control` or `Node2D` with `_ready()`, `_process()`, `_unhandled_input()`.
2. **SceneManager** — `get_tree().change_scene_to_packed("res://Scenes/X.tscn")` replaces MonoGame's `SceneManager.Instance.AddScene()`.
3. **Singletons (Autoload)** — register these in Project Settings → Autoload:
   - `InputManager` → Custom input processing
   - `TextureManager` → Texture cache / `ResourceCache`
   - `BGMManager` → `AudioStreamPlayer2D` / `AudioPlayer`
   - `SFXManager` → `AudioStreamPlayer2D` pool
   - `ShaderManager` → `ShaderResource` / material cache
4. **UI** — `Control` nodes (`Menu`, `Button`, `Label`) hosted in scenes.
5. **Resources** — Godot `.tres` or `.resource` files replace JSON DTOs.

## Key Conversions from MonoGame

| MonoGame | Godot Equivalent |
|----------|------------------|
| `GraphicsDevice` | `VisualServer` / `CanvasItem` |
| `SpriteBatch` | `CanvasItem.batch_draw()` or `Sprite2D` |
| `ContentManager` | `ResourceLoader.load()` / `preload()` |
| `GameTime` | `delta` parameter in `_process()` |
| `IScene` interface | `extends Control` with `_ready/_process/_unhandled_input` |
| `EntityManager` / ECS | Node hierarchy + signals + groups |
| `JsonUtility` / DataLoaders | `ResourceLoader.load()` / `JSON.parse()` |
| `SpriteSheet` + `TextureManager` | `Texture2D` + `Sprite2D` nodes |
| `Content.mgcb` pipeline | Godot import settings / `.import` files |
| `MonoGame.Framework` packages | Godot built-in modules |

## Design Patterns (Godot idioms)

- **Singleton** — Autoload nodes (register in Project Settings). Replaces MonoGame `InputManager`, `TextureManager`.
- **State** — Scenes as game states. `SceneManager` handles transitions via `change_scene_to_packed()`.
- **Observer** — Godot signals (`emit_signal`, `connect`). UI updates respond to node changes.
- **Builder** — `PackedScene` instances. `preload("res://Enemies/Grunt.tscn").instantiate()` replaces `EntityBuilder`.
- **Flyweight** — Shared `Texture2D` resources. `get_node("/root/TextureCache").get_texture("key")`.
- **Strategy** — `if/else` or `match` on node types, or export enum for behavior selection.

## Commonly Used Paths

- `res://Scenes/` — all game scenes (MainMenu, CharacterSelect, Gameplay, Settings, Paused, Win, Lose)
- `res://Scripts/` — GDScript modules (managers, utilities, systems)
- `res://Data/` — JSON and resource definitions
- `res://Fonts/` — `.font` files (DFPPOPCorn-W12.spritefont → Godot `.font`)
- `res://Data/SpriteSheets/` — texture metadata and `Texture2D` resources
- `res://Content/Music/` — `.ogg` or `.wav` audio files
- `res://Content/Sounds/` — sound effects
- `res://UI/` — reusable UI controls

## Scene Reference

**MainMenu** — Scene with 3 options: Start Game, Settings, Exit. Uses font, background from sprite sheet, BGM playback. Input: Up/Down/Enter keys.

**CharacterSelect** — Select character (Reimu, Marisa, Sakuya) and attack type. Transitions to gameplay.

**Gameplay** — Main game scene with player, enemy spawners, bullet patterns, rendering to render target, scanline shader.

**Settings** — Key binding, volume management, display options.

**Paused** — Pause menu overlay.

**Win/Lose** — End-of-level result screen.

## Project History

**Original MonoGame (C#):**
- Built in MonoGame 3.8, net8.0, WinExe output
- 185 C# files, ECS architecture, 4-layer design
- JSON-driven: characters, enemies, bullet patterns, levels, shot types, movement patterns
- 14+ Data-Access loaders converting JSON → DTOs → Entities via Builders
- Design patterns: Builder, Singleton, Observer, State, Facade, Flyweight, Strategy
- 6 developers: Ross Kugler, Huy Ky, Dylan Gyori, Linh Nguyen, Toufic Majdalani, Ben Bordon
- Issues: ECS design could improve (struct components, integer Entity IDs), animation system, collision detection

**Godot Conversion:**
- GDScript 4.0, Godot 4.8
- Node-based scene system replaces ECS
- Resources replace JSON DTOs + DataLoaders
- Signals replace event handlers
- AutoLoad singletons replace static manager classes
- Shaders ported from MonoGame `.fx` to Godot `.glsl` shader materials
- Audio: AudioStreamPlayer2D replaces `SpriteBatch` + `SoundEffect`

## Credits

- **Original developers:** Ross Kugler, Huy Ky, Dylan Gyori, Linh Nguyen, Toufic Majdalani, Ben Bordon
- **Original engine:** MonoGame 3.8
- **Conversion target:** Godot 4.8
- **Inspiration:** ZUN / Touhou Project
- **This CLAUDE.md:** Generated for future Claude Code / GDScript development
