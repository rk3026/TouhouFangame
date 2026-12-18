# LevelDataLoader.gd - Godot Resource
# Converted from MonoGame LevelDataLoader + JsonUtility

extends Node

var _level_data_cache := {}

func load_level_data(level_name: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _level_data_cache[level_name] := json
    return json

func get_level_data(level_name: String) -> Dictionary:
    return _level_data_cache.get(level_name, {})

func get_level_width(data: Dictionary) -> int:
    return data.value("width", 640)

func get_level_height(data: Dictionary) -> int:
    return data.value("height", 480)

func get_level_background(data: Dictionary) -> String:
    return data.value("background", "none")

func get_level_music(data: Dictionary) -> String:
    return data.value("music", "01. Ghostly Dream ~ Snow or Cherry Petal")

func get_level_enemies(data: Dictionary) -> Array:
    return data.value("enemies", [])

func get_level_waves(data: Dictionary) -> Array:
    return data.value("waves", [])

func get_level_loots(data: Dictionary) -> Array:
    return data.value("loots", [])

func get_level_weapons(data: Dictionary) -> Array:
    return data.value("weapons", [])