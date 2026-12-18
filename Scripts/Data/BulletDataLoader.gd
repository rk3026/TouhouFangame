# BulletDataLoader.gd - Godot Resource
# Converted from MonoGame BulletDataLoader + JsonUtility

extends Node

# Load bullet data from JSON → Godot Dictionary/Resource
var _bullet_data_cache := {}

func load_bullet_data(bullet_type: String, data_path: String) -> Dictionary:
    var json := preload(data_path + ".json")
    _bullet_data_cache[bullet_type] := json
    return json

func get_bullet_data(bullet_type: String) -> Dictionary:
    return _bullet_data_cache.get(bullet_type, {})

# Original MonoGame BulletDataLoader methods converted
# - Load(bullet_type, path) → load_bullet_data()
# - GetData(bullet_type) → get_bullet_data()
# - All bullet property extraction from JSON

func get_bullet_speed(data: Dictionary) -> float:
    return data.value("speed", 500.0)

func get_bullet_damage(data: Dictionary) -> int:
    return data.value("damage", 1)

func get_bullet_texture(data: Dictionary) -> String:
    return data.value("texture", "Bullet")

func get_bullet_pattern(data: Dictionary) -> String:
    return data.value("pattern", "single")

func get_bullet_speed_variance(data: Dictionary) -> float:
    return data.value("speed_variance", 0.0)

func get_bullet_lifetime(data: Dictionary) -> float:
    return data.value("lifetime", 10.0)