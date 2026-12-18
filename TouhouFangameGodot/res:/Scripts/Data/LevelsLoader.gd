# LevelsLoader.gd - Godot Resource
# Converted from MonoGame LevelsLoader + JsonUtility + LevelDataLoader + LevelWaveLoader

extends Node

var _levels_cache := {}

func load_levels(data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _levels_cache := json
    return json

func get_levels_data() -> Dictionary:
    return _levels_cache

func get_level(name: String) -> Dictionary:
    return _levels_cache.value(name, {})

func get_all_level_names() -> Array:
    var names := []
    for key in _levels_cache.keys():
        names.append(key)
    return names