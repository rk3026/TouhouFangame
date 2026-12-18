# SFXManager.gd - Godot Autoload
# Converted from MonoGame SFXManager

extends Node

# Sound effects cache: maps name to AudioStream
var _sfx_cache := {}

# Playing sound instances: maps name to Array of AudioStreamPlayer2D
var _playing_sounds := {}

func _ready():
    pass

func load_sound(sound_name: String, sound_path: String):
    var stream := load(sound_path)
    if stream:
        _sfx_cache[sound_name] = stream

func play(sound_name: String, loop: bool = false, volume: float = 1.0) -> AudioStreamPlayer2D:
    # Get or create a player instance
    if not _playing_sounds.has(sound_name):
        var player := AudioStreamPlayer2D.new()
        add_child(player)
        _playing_sounds[sound_name] = [player]
    else:
        var players := _playing_sounds[sound_name]
        # Reuse first available player
        for player in players:
            if not player.playing:
                # Use existing player
                player.stream = _sfx_cache[sound_name]
                player.play()
                player.loop = loop
                player.volume_db = volume - 1.0
                return player
        # All players busy, add new one
        var player := AudioStreamPlayer2D.new()
        add_child(player)
        player.stream = _sfx_cache[sound_name]
        player.play()
        player.loop = loop
        player.volume_db = volume - 1.0
        _playing_sounds[sound_name].append(player)
        return player

    # Play the first player in the list
    var players := _playing_sounds[sound_name]
    players[0].stream = _sfx_cache[sound_name]
    players[0].play()
    players[0].loop = loop
    players[0].volume_db = volume - 1.0
    return players[0]

func stop(sound_name: String):
    if _playing_sounds.has(sound_name):
        for player in _playing_sounds[sound_name]:
            player.stop()
        _playing_sounds[sound_name].clear()

func stop_all():
    for sound_name in _playing_sounds.keys():
        stop(sound_name)

func set_volume(sound_name: String, volume: float):
    if _playing_sounds.has(sound_name):
        for player in _playing_sounds[sound_name]:
            player.volume_db = volume - 1.0

func is_playing(sound_name: String) -> bool:
    if _playing_sounds.has(sound_name):
        return _playing_sounds[sound_name][0].playing
    return false
