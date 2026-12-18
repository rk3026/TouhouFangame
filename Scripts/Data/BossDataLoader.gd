# BossDataLoader.gd - Godot Resource
# Converted from MonoGame BossDataLoader + JsonUtility

extends Node

var _boss_data_cache := {}

func load_boss_data(boss_name: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _boss_data_cache[boss_name] := json
    return json

func get_boss_data(boss_name: String) -> Dictionary:
    return _boss_data_cache.get(boss_name, {})

func get_boss_health(data: Dictionary) -> int:
    return data.value("health", 1000)

func get_boss_max_health(data: Dictionary) -> int:
    return data.value("max_health", 1000)

func get_boss_speed(data: Dictionary) -> float:
    return data.value("speed", 50.0)

func get_boss_shot_pattern(data: Dictionary) -> String:
    return data.value("shot_pattern", "complex")

func get_boss_phases(data: Dictionary) -> Array:
    return data.value("phases", [])

func get_boss_collision(data: Dictionary) -> Dictionary:
    return data.value("collision", {"type": "bulk", "radius": 50})