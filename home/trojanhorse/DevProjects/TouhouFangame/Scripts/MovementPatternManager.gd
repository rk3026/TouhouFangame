# MovementPatternManager.gd - Godot Autoload
# Converted from MonoGame MovementPatternManager

extends Node

# Movement pattern management for enemies and bullets
var _pattern_cache := {}

func _ready():
    pass

func load_pattern(pattern_name: String, pattern_path: String):
    var data := parse_json_file(pattern_path)
    _pattern_cache[pattern_name] = data

func get_pattern(pattern_name: String) -> Dictionary:
    return _pattern_cache.get(pattern_name, {})

func get_movement_vector(pattern_name: String, time: float) -> Vector2:
    var pattern := get_pattern(pattern_name)
    var speed := pattern.value("speed", 100.0)
    var direction := pattern.value("direction", Vector2.RIGHT)
    var period := pattern.value("period", 1.0)

    # Calculate position based on time and pattern parameters
    var t := time / period
    var offset := pattern.value("offset", 0.0)

    # Simple circular/sinusoidal movement conversion
    var x := speed * cos(t * 2 * PI + offset) * period
    var y := speed * sin(t * 2 * PI + offset) * period

    return Vector2(x, y)

# Original MonoGame MovementPatternLoader data converted
# - Sinusoidal, circular, linear, random, homing patterns
# - Parameters: speed, direction, acceleration, frequency, amplitude

func register_default_patterns():
    # Load from original JSON data files
    var patterns_dir := "res://Data/MovementPatterns"
    if Directory.exists(patterns_dir):
        var files := Directory.get_files(patterns_dir)
        for f in files:
            if f.endswith(".json"):
                var name := base.file_get_extension(f).remove_suffix(".json")
                load_pattern(name, patterns_dir + "/" + f)