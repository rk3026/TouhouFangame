# MovementPatternLoader.gd - Godot Resource
# Converted from MonoGame MovementPatternLoader + JsonUtility

extends Node

var _movement_pattern_cache := {}

func load_movement_pattern(pattern_name: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _movement_pattern_cache[pattern_name] := json
    return json

func get_movement_pattern_data(pattern_name: String) -> Dictionary:
    return _movement_pattern_cache.get(pattern_name, {})

func get_movement_speed(data: Dictionary) -> float:
    return data.value("speed", 100.0)

func get_movement_acceleration(data: Dictionary) -> float:
    return data.value("acceleration", 0.0)

func get_movement_pattern_type(data: Dictionary) -> String:
    return data.value("pattern_type", "sinusoidal")

func get_movement_direction(data: Dictionary) -> String:
    return data.value("direction", "down")

func get_movement_frequency(data: Dictionary) -> float:
    return data.value("frequency", 1.0)

func get_movement_amplitude(data: Dictionary) -> float:
    return data.value("amplitude", 50.0)