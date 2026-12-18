# TextureManager.gd - Godot Autoload
# Converted from MonoGame TextureManager (Flyweight pattern)

extends Node

# Texture cache: maps string keys to Texture2D
var _texture_cache := {}

# Sprite sheet metadata: maps string keys to parsed JSON data
var _sprite_sheet_cache := {}

func _ready():
    pass

func load_font(font_name: String, font_path: String):
    var font := load(font_path)
    _texture_cache["font:" + font_name] = font
    push_font(font)  # Godot API call

func load_sprite_sheet(sheet_name: String, sheet_path: String):
    var json_data := parse_json_file(sheet_path)
    _sprite_sheet_cache["sheet:" + sheet_name] = json_data
    # In Godot, sprite sheet textures are loaded separately
    # This just stores the metadata

func get_texture(texture_key: String) -> Texture2D:
    return _texture_cache.get(texture_key, null)

func get_sprite_sheet(sheet_key: String) -> Dictionary:
    return _sprite_sheet_cache.get(sheet_key, {})

# Flyweight pattern: extrinsic state carried by Sprite2D nodes
# intrinsic state (texture) stored here, extrinsic state (position, scale, rotation)
# set on Sprite2D nodes in the scene
