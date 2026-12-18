# CharacterSelect.gd - Godot CharacterSelectScript
# Converted from MonoGame CharacterSelectScene

extends Control

# Character options
var character_options := [
    {"name": "Reimu", "shot_type": "ReimuA", "icon": "res://Graphics/Characters/ReimuIcon.png"},
    {"name": "Marisa", "shot_type": "MarisaA", "icon": "res://Graphics/Characters/MarisaIcon.png"},
    {"name": "Sakuya", "shot_type": "SakuyaA", "icon": "res://Graphics/Characters/SakuyaIcon.png"}
]

var selected_character := 0
var selected_shot := 0

func _ready():
    # Setup character options UI
    update_character_selection()
    update_shot_selection()

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_UP):
            selected_character = (selected_character - 1) % character_options.size()
            update_character_selection()
        InputEventKey(event.pressed, KEY_DOWN):
            selected_character = (selected_character + 1) % character_options.size()
            update_character_selection()
        InputEventKey(event.pressed, KEY_LEFT):
            selected_shot = (selected_shot - 1) % 3
            update_shot_selection()
        InputEventKey(event.pressed, KEY_RIGHT):
            selected_shot = (selected_shot + 1) % 3
            update_shot_selection()
        InputEventKey(event.pressed, KEY_ENTER):
            # Start game with selected character and shot type
            start_game_with_character(selected_character, selected_shot)

func update_character_selection():
    for i in range(character_options.size()):
        var button = get_node("/Menu/CharacterButton" + itos(i))
        if i == selected_character:
            button.add_theme_color_override("font_color", Color.YELLOW)
        else:
            button.remove_theme_color_override("font_color")

func update_shot_selection():
    for i in range(3):
        var button = get_node("/Menu/ShotButton" + itos(i))
        if i == selected_shot:
            button.add_theme_color_override("font_color", Color.YELLOW)
        else:
            button.remove_theme_color_override("font_color")

func start_game_with_character(char_idx: int, shot_idx: int):
    # Store selection in TimerManager or global state
    # Then transition to gameplay
    get_tree().change_scene_to_packed("res://Scenes/MainGame.tscn")