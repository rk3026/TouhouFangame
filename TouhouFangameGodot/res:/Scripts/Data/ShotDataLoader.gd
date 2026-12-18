# ShotDataLoader.gd - Godot Resource
# Converted from MonoGame ShotDataLoader + JsonUtility

extends Node

var _shot_data_cache := {}

func load_shot_data(shot_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _shot_data_cache[shot_type] := json
    return json

func get_shot_data(shot_type: String) -> Dictionary:
    return _shot_data_cache.get(shot_type, {})

func get_shot_speed(data: Dictionary) -> float:
    return data.value("speed", 500.0)

func get_shot_damage(data: Dictionary) -> int:
    return data.value("damage", 1)

func get_shot_texture(data: Dictionary) -> String:
    return data.value("texture", "Bullet")

func get_shot_lifetime(data: Dictionary) -> float:
    return data.value("lifetime", 10.0)

func get_shot_width(data: Dictionary) -> int:
    return data.value("width", 10)

func get_shot_height(data: Dictionary) -> int:
    return data.value("height", 10)

func get_shot_pattern(data: Dictionary) -> String:
    return data.value("pattern", "single")