# EnemyDataLoader.gd - Godot Resource
# Converted from MonoGame EnemyDataLoader + JsonUtility

extends Node

var _enemy_data_cache := {}

func load_enemy_data(enemy_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _enemy_data_cache[enemy_type] := json
    return json

func get_enemy_data(enemy_type: String) -> Dictionary:
    return _enemy_data_cache.get(enemy_type, {})

func get_enemy_health(data: Dictionary) -> int:
    return data.value("health", 1)

func get_enemy_speed(data: Dictionary) -> float:
    return data.value("speed", 100.0)

func get_enemy_points(data: Dictionary) -> int:
    return data.value("points", 100)

func get_enemy_shot_pattern(data: Dictionary) -> String:
    return data.value("shot_pattern", "single")

func get_enemy_collision_strategy(data: Dictionary) -> String:
    return data.value("collision", "bulk")

func get_enemy_bullet_spawn_rate(data: Dictionary) -> float:
    return data.value("bullet_spawn_rate", 1.0)