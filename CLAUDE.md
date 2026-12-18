# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

**Build:** `dotnet build` (from `BulletHellGame/`)
**Run:** `dotnet run` (from `BulletHellGame/`)
**Clean:** `dotnet clean`
**Restore:** `dotnet restore`

**Platform:** Targets net8.0 with MonoGame 3.8. Output type: `WinExe` (Windows executable). Debug/Release via `dotnet build -c Debug|Release`.

## Test Suite

**Unit tests:** `dotnet test` (from `BulletHellGame/`)
**Single test:** `dotnet test --filter "FullyQualifiedName~TestName"`
**Test discovery:** Main project + `TestECS` subdirectory.

## Data-Driven Development

JSON definitions power most game content. All Data-Access layer loaders live in `BulletHellGame/Logic/DataAccess/`:

- **Character data:** `Data/Characters/*.json` (Reimu, Marisa, Sakuya) — `CharacterDataLoader`
- **Enemy data:** `Data/Enemies/EnemyData.json` — `EnemyDataLoader`
- **Bullet patterns:** `Data/BulletPatterns/BulletPatterns.json`, `Data/Levels/bulletPatterns.json` — `BulletPatternLoader`
- **Level data:** `Data/Levels/levels.json`, `waves.json`, `weapons.json`, `loots.json` — `LevelDataLoader`, `LevelWaveLoader`
- **Shot types:** `Data/ShotTypes/*.json` — `ShotTypeLoader`
- **Movement patterns:** `Data/MovementPatterns/MovementPatterns.json` — `MovementPatternLoader`
- **Sprite sheet definitions:** `Data/SpriteSheets/*.json` — `TextureManager` (Flyweight: intrinsic state = texture; extrinsic state = `SpriteComponent` position/scale)
- **Shot data:** `Data/Shots/*.json` — `ShotDataLoader`

**DTOs** (Data Transfer Objects) reside in `BulletHellGame/BulletHell.ECS/`: `BombData`, `BossData`, `BulletData`, `CharacterData`, `CollectibleData`, `EnemySpawnData`, `GruntData`, `LevelData`, `MovementData`, `PowerLevelData`, `ShootingPatternData`, `ShotData`, `ShotTypeData`, `SpawnerData`, `SpriteData`, `WaveData`, `WeaponData`.

## Architecture Overview

**Multi-layered + ECS:**

1. **Presentation Layer** (`Presentation/`) — Scenes, UI, rendering. Each Scene has `Draw()`.
2. **Logic Layer** (`Logic/`) — ECS architecture. Entities = entities composed of Components. Systems manipulate entities based on component combinations.
3. **Data-Access Layer** (`Logic/DataAccess/`) — JSON → DTO conversion. 14+ loader classes using shared `JsonUtility`.
4. **Data Layer** (`Data/`) — Raw JSON definitions.

**Key Design Patterns (from README):**

- **Builder** — `EntityBuilder`, `PlayerBuilder`, `EnemyBuilder`, etc. for step-by-step entity construction.
- **Singleton** — `InputManager`, `TextureManager` (ensures one global instance).
- **Observer** — UI elements update in response to internal changes/events.
- **State** — Scenes represent "states"; `SceneManager` acts as context managing scene transitions.
- **Facade** — `EntityDataGenerator` provides a simplified interface to multiple generator classes.
- **Flyweight** — `TextureManager` stores/reuses textures (intrinsic state); `SpriteComponent` carries extrinsic state (position, scale).
- **Strategy** — `ICollisionStrategy` for type-specific collision responses (bullets, enemies, player).

**ECS design note:** Current implementation uses an `Entity` class with Component classes. For a more performant traditional ECS, components would be structs and Entity would be an integer ID. The `EntityManager` currently has too many responsibilities (could be split into: World/Archetype, EntityManager, SystemManager).

## Commonly Used Paths

- `BulletHellGame/Logic/Components/` — all component definitions (Health, Position, Velocity, Shooting, etc.)
- `BulletHellGame/Logic/Builders/` — `EntityBuilder`, `PlayerBuilder`, `EnemyBuilder`, `SpawnerBuilder`, `BulletBuilder`, `CollectibleBuilder`, `BossBuilder`
- `BulletHellGame/Logic/Commands/` — command pattern: `CommandManager`, `ICommand`, `MovementCommand`, `ShootCommand`, `SpawnBulletCommand`
- `BulletHellGame/Logic/DataAccess/` — JSON loaders (`JsonUtility`, `BulletDataLoader`, `BulletPatternLoader`, `CharacterDataLoader`, `EnemyDataLoader`, `LevelDataLoader`, `LevelWaveLoader`, `LootTableLoader`, `MovementPatternLoader`, `ShotDataLoader`, `ShotTypeLoader`, `WeaponDataLoader`)
- `BulletHellGame/Data/` — JSON definition files (characters, enemies, bullet patterns, levels, shot types, movement patterns, sprite sheets, shots)
- `BulletHellGame/Content/` — MonoGame content pipeline input (spritesheets, fonts, music .mp3s)
- `BulletHellGame/BulletHell.ECS/` — ECS core: `World.cs`, `QueryDescription.cs`, `Archetype.cs`, `ComponentRegistry.cs`, `ComponentStorage.cs`, `Entity.cs`

## Build Pipeline

MonoGame Content Builder (`MonoGame.Content.Builder.Task` v3.8.2.1105) processes `.mgcb` project file. Content files (*.spritefont, *.wav, *.png) are compiled into the game at build time via `dotnet build`. Content.mgcb references all embedded resources.

## Project History (from README)

**What went well:** Scenes as state pattern, BGM/SFX managers, textures on spritesheets, reusable UI components, Builder classes, Strategy pattern for collision types.

**What could improve:** ECS design (move to struct-based components + integer Entity IDs), animation system, collision detection for more bullets on screen.

## Credits

- **Developers:** Ross Kugler, Huy Ky, Dylan Gyori, Linh Nguyen, Toufic Majdalani, Ben Bordon
- **Engine:** MonoGame 3.8
- **Inspiration:** ZUN / Touhou Project