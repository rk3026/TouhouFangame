# ShaderManager.gd - Godot Autoload
# Converted from MonoGame ShaderManager

extends Node

var _shader_cache := {}

func _ready():
    pass

func store_shader(name: String, shader: ShaderMaterial):
    _shader_cache[name] = shader

func get_shader(name: String) -> ShaderMaterial:
    return _shader_cache.get(name, null)

func has_shader(name: String) -> bool:
    return _shader_cache.has_key(name)

func remove_shader(name: String):
    _shader_cache.erase(name)

# Original MonoGame shader parameters converted
# - textureSize: Vector2 (render target size)
# - videoSize: Vector2 (original video size)
# - outputSize: Vector2 (output size after processing)
# - hardScan: float (scanline sharpness)
# - hardPix: float (pixel sharpness)
# - warpX, warpY: float (screen curvature)
# - maskDark, maskLight: float (shadow mask contrast)
# - brightboost: float (brightness boost)
# - shadowMask: float (shadow mask visibility)
# - bloomAmount: float (glow effect)
# - shape: float (screen curvature)

func set_shader_parameter(name: String, param_name: String, value):
    var shader := get_shader(name)
    if shader:
        shader.set_shader_parameter(param_name, value)
