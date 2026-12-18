# LootTableLoader.gd - Godot Resource
# Converted from MonoGame LootTableLoader + JsonUtility

extends Node

var _loot_table_cache := {}

func load_loot_table(loot_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _loot_table_cache[loot_type] := json
    return json

func get_loot_table_data(loot_type: String) -> Dictionary:
    return _loot_table_cache.get(loot_type, {})

func get_loot_item_type(data: Dictionary) -> String:
    return data.value("item_type", "power_up")

func get_loot_item_chance(data: Dictionary) -> float:
    return data.value("chance", 0.1)

func get_loot_power_bonus(data: Dictionary) -> int:
    return data.value("power_bonus", 1)

func get_loot_score_bonus(data: Dictionary) -> int:
    return data.value("score_bonus", 100)

func get_loot_item_texture(data: Dictionary) -> String:
    return data.value("texture", "Loot")