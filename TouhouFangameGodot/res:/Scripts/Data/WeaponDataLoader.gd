# WeaponDataLoader.gd - Godot Resource
# Converted from MonoGame WeaponDataLoader + JsonUtility

extends Node

var _weapon_data_cache := {}

func load_weapon_data(weapon_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _weapon_data_cache[weapon_type] := json
    return json

func get_weapon_data(weapon_type: String) -> Dictionary:
    return _weapon_data_cache.get(weapon_type, {})

func get_weapon_damage(data: Dictionary) -> int:
    return data.value("damage", 1)

func get_weapon_type(data: Dictionary) -> String:
    return data.value("weapon_type", "default")

func get_weapon_speed_bonus(data: Dictionary) -> float:
    return data.value("speed_bonus", 0.0)

func get_weapon_fire_rate(data: Dictionary) -> float:
    return data.value("fire_rate", 10.0)

func get_weapon_texture(data: Dictionary) -> String:
    return data.value("texture", "Weapon")