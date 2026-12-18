# Touhou Fangame - Godot 4.8 Project
# Converted from MonoGame C# project
# 
# This project converts the bullet hell fangame from MonoGame to Godot Engine.
# 
# Original MonoGame features converted:
# - ECS architecture → Node-based scene system
# - JSON data loaders → ResourcePreload / PackedScene
# - Sprite sheets → Texture2D + Sprite3D/Sprite2D
# - Managers (Input, Texture, BGM, SFX) → Singleton autoload scripts
# - Content Pipeline → Godot Resources / load()
# - Shaders → GDScript shader materials
# - Game1.cs → Main loop in auto-load or SceneTree
#
# Scene hierarchy:
# - MainMenu (Control) → CharacterSelect (Control) → Gameplay (Node2D)
# - Settings, Paused, Win/Loss menus
#
# Key singletons (autoload):
# - InputManager → Input singleton
# - TextureManager → ResourceLoader / Cache
# - BGMManager → AudioServer / AudioStreamPlayer
# - SFXManager → AudioStreamPlayer2D pool
# - ShaderManager → ShaderResource
#
# Data files (JSON → Godot Resources):
# - Data/Characters/*.json → PackedScene or Resource
# - Data/Enemies/EnemyData.json → PackedScene
# - Data/BulletPatterns/*.json → Resource
# - Data/Levels/*.json → Resource
# - Data/ShotTypes/*.json → Resource
# - Data/MovementPatterns/*.json → Resource
# - Data/SpriteSheets/*.json → Texture metadata
#
# Original developers: Ross Kugler, Huy Ky, Dylan Gyori, Linh Nguyen, Toufic Majdalani, Ben Bordon
# Engine: MonoGame → Godot 4.8
# Inspiration: ZUN / Touhou Project
