# ShotTypeDataLoader.gd - Godot Resource
# Converted from MonoGame ShotTypeDataLoader + JsonUtility

extends Node

var _shot_type_data_cache := {}

func load_shot_type_data(shot_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _shot_type_data_cache[shot_type] := json
    return json

func get_shot_type_data(shot_type: String) -> Dictionary:
    return _shot_type_data_cache.get(shot_type, {})

func get_shot_type_speed(data: Dictionary) -> float:
    return data.value("speed", 200.0)

func get_shot_type_pattern(data: Dictionary) -> String:
    return data.value("pattern", "spread")

func get_shot_type_texture(data: Dictionary) -> String:
    return data.value("texture", "Shot")

func get_shot_type_damage(data: Dictionary) -> int:
    return data.value("damage", 1)

func get_shot_type_lifetime(data: Dictionary) -> float:
    return data.value("lifetime", 5.0)

func get_shot_type_width(data: Dictionary) -> int:
    return data.value("width", 10)

func get_shot_type_height(data: Dictionary) -> int:
    return data.value("height", 10)

func get_shot_type_speed_variance(data: Dictionary) -> float:
    return data.value("speed_variance", 0.0)