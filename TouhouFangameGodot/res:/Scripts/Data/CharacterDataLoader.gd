# CharacterDataLoader.gd - Godot Resource
# Converted from MonoGame CharacterDataLoader + JsonUtility

extends Node

var _character_data_cache := {}

func load_character_data(character_name: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _character_data_cache[character_name] := json
    return json

func get_character_data(character_name: String) -> Dictionary:
    return _character_data_cache.get(character_name, {})

func get_character_health(data: Dictionary) -> int:
    return data.value("health", 150)

func get_character_speed(data: Dictionary) -> float:
    return data.value("speed", 3.0)

func get_character_shot_type(data: Dictionary) -> String:
    return data.value("default_shot_type", "ReimuA")

func get_character_bombs(data: Dictionary) -> int:
    return data.value("bombs", 3)

func get_character_power(data: Dictionary) -> int:
    return data.value("power", 1)

func get_character_graze_bonus(data: Dictionary) -> int:
    return data.value("graze_bonus", 0)

func get_character_sprites(data: Dictionary) -> Array:
    return data.value("sprites", [])

func get_character_animations(data: Dictionary) -> Dictionary:
    return data.value("animations", {"idle": [], "move": [], "shoot": []})