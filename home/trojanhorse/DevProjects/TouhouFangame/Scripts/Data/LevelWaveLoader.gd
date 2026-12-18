# LevelWaveLoader.gd - Godot Resource
# Converted from MonoGame LevelWaveLoader + JsonUtility

extends Node

var _wave_data_cache := {}

func load_wave_data(wave_name: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _wave_data_cache[wave_name] := json
    return json

func get_wave_data(wave_name: String) -> Dictionary:
    return _wave_data_cache.get(wave_name, {})

func get_wave_enemy_count(data: Dictionary) -> int:
    return data.value("enemy_count", 10)

func get_wave_spawn_interval(data: Dictionary) -> float:
    return data.value("spawn_interval", 1.0)

func get_wave_enemy_types(data: Dictionary) -> Array:
    return data.value("enemy_types", [])

func get_wave_background_music(data: Dictionary) -> String:
    return data.value("music", "")