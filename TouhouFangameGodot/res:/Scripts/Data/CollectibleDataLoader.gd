# CollectibleDataLoader.gd - Godot Resource
# Converted from MonoGame CollectibleDataLoader + JsonUtility

extends Node

var _collectible_data_cache := {}

func load_collectible_data(collectible_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _collectible_data_cache[collectible_type] := json
    return json

func get_collectible_data(collectible_type: String) -> Dictionary:
    return _collectible_data_cache.get(collectible_type, {})

func get_collectible_type(data: Dictionary) -> String:
    return data.value("type", "power_up")

func get_collectible_score(data: Dictionary) -> int:
    return data.value("score", 100)

func get_collectible_power_bonus(data: Dictionary) -> int:
    return data.value("power_bonus", 0)

func get_collectible_texture(data: Dictionary) -> String:
    return data.value("texture", "Collectible")

func get_collectible_lifetime(data: Dictionary) -> float:
    return data.value("lifetime", 10.0)