# FontManager.gd - Godot Autoload
# Converted from MonoGame FontManager + SpriteFont loading

extends Node

# Font cache: maps font name to Godot .font resource
var _font_cache := {}

# Sprite sheet font mapping: original MonoGame .spritefont files
# Godot converts these to .font resources via import settings
var _font_sprite_sheets := {}

func _ready():
    pass

func load_font(font_name: String, font_path: String) -> Object:
    # Try to load existing .font resource first
    var font_resource := load(font_path)
    if font_resource:
        _font_cache[font_name] = font_resource
        return font_resource

    # If .font not found, create from .spritefont equivalent
    # Godot handles .spritefont → .font conversion via import settings
    # This function serves as wrapper for preload() or ResourceLoader.load()
    var font := preload(font_path + ".font")
    _font_cache[font_name] = font
    return font

func get_font(font_name: String) -> Object:
    return _font_cache.get(font_name, null)

func has_font(font_name: String) -> bool:
    return _font_cache.has_key(font_name)

# Original MonoGame FontManager.LoadFont equivalent
# MonoGame: Content.Load<SpriteFont>(fontName)
# Godot: preload("res://Fonts/font.font") or load("res://Fonts/font.font")

func load_sprite_sheet_font(sheet_name: String, sheet_path: String):
    # Store reference to sprite sheet metadata for pixel-perfect font rendering
    _font_sprite_sheets[sheet_name] = sheet_path
    # Godot .font resources handle character mapping automatically
    # Additional mapping may be needed for custom character sets

func register_default_fonts():
    # Load original project fonts: DFPPOPCorn-W12
    var fonts_dir := "res://Fonts"
    if Directory.exists(fonts_dir):
        var files := Directory.get_files(fonts_dir)
        for f in files:
            if f.contains("DFPPOPCorn") or f.contains("Arial"):
                var font_name := base.file_get_extension(f).capitalize()
                var font_path := fonts_dir + "/" + f
                load_font(font_name, font_path)