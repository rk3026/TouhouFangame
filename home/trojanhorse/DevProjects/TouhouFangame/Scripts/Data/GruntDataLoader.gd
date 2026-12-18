# GruntDataLoader.gd - Godot Resource
# Converted from MonoGame GruntDataLoader + JsonUtility

extends Node

var _grunt_data_cache := {}

func load_grunt_data(grunt_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _grunt_data_cache[grunt_type] := json
    return json

func get_grunt_data(grunt_type: String) -> Dictionary:
    return _grunt_data_cache.get(grunt_type, {})

func get_grunt_health(data: Dictionary) -> int:
    return data.value("health", 50)

func get_grunt_speed(data: Dictionary) -> float:
    return data.value("speed", 100.0)

func get_grunt_points(data: Dictionary) -> int:
    return data.value("points", 100)

func get_grunt_shot_pattern(data: Dictionary) -> String:
    return data.value("shot_pattern", "basic")

func get_grunt_collision_radius(data: Dictionary) -> float:
    return data.value("collision_radius", 20.0)

func get_grunt_spawn_chance(data: Dictionary) -> float:
    return data.value("spawn_chance", 1.0)