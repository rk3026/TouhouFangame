# Paused.gd - Godot PausedScript
# Converted from MonoGame PausedScene

extends Control

var is_paused := true

func _ready():
    # Setup paused UI
    pass

func _process(delta):
    if is_paused:
        # Process paused game state
        pass

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_ESCAPE):
            is_paused = false
            get_tree().change_scene_to_packed("res://Scenes/MainMenu.tscn")
        InputEventKey(event.pressed, KEY_P):
            is_paused = false