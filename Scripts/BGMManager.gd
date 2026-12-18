# BGMManager.gd - Godot Autoload
# Converted from MonoGame BGMManager

extends Node

var _bgm_player := null
var _current_bgm := null

func _ready():
    # Create AudioStreamPlayer2D for BGM
    _bgm_player = AudioStreamPlayer2D.new()
    add_child(_bgm_player)

func play(bgm_name: String, loop: bool = true):
    # Stop current BGM if playing
    if _current_bgm and _bgm_player.playing:
        _bgm_player.stop()

    # Load and play BGM
    var stream := load("res://Content/Music/" + bgm_name + ".ogg")
    if stream:
        _bgm_player.stream = stream
        _bgm_player.playing = true
        _bgm_player.loop = loop
        _current_bgm = bgm_name

func stop():
    if _bgm_player and _bgm_player.playing:
        _bgm_player.stop()
    _current_bgm = null

func set_volume(volume: float):
    if _bgm_player:
        _bgm_player.volume_db = volume - 1.0  # Convert to dB

func is_playing() -> bool:
    return _bgm_player and _bgm_player.playing
