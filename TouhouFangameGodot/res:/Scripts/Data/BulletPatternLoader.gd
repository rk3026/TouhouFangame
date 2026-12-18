# BulletPatternLoader.gd - Godot Resource
# Converted from MonoGame BulletPatternLoader + JsonUtility

extends Node

var _bullet_pattern_cache := {}

func load_bullet_pattern(pattern_name: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _bullet_pattern_cache[pattern_name] := json
    return json

func get_bullet_pattern_data(pattern_name: String) -> Dictionary:
    return _bullet_pattern_cache.get(pattern_name, {})

func get_pattern_spawn_rate(data: Dictionary) -> float:
    return data.value("spawn_rate", 60.0)

func get_pattern_bullet_type(data: Dictionary) -> String:
    return data.value("bullet_type", "default")

func get_pattern_max_bullets(data: Dictionary) -> int:
    return data.value("max_bullets", 10)

func get_pattern_cooldown(data: Dictionary) -> float:
    return data.value("cooldown", 0.5)