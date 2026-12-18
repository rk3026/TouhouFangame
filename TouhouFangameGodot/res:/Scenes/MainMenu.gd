# MainMenu.gd - Godot MenuScript
# Converted from MonoGame MainMenuScene

extends Control

# Menu state
var selected_index := 0
var menu_options := ["Start Game", "Settings", "Exit"]

# References
@onready var font := $Label/font
@onready var title := $TitleLabel

func _ready():
    # Setup font
    if font:
        font.custom_fonts = [load("res://Fonts/DFPPOPCorn-W12.font")]

    # Update selection
    update_selection()

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_UP):
            selected_index = (selected_index - 1) % menu_options.size()
            update_selection()
        InputEventKey(event.pressed, KEY_DOWN):
            selected_index = (selected_index + 1) % menu_options.size()
            update_selection()
        InputEventKey(event.pressed, KEY_ENTER):
            match selected_index:
                0: get_tree().change_scene_to_packed("res://Scenes/CharacterSelect.tscn")
                1: get_tree().change_scene_to_packed("res://Scenes/Settings.tscn")
                2: get_tree().quit()

func update_selection():
    # Highlight selected option
    for i in range(menu_options.size()):
        var label = get_node("/Menu/Option" + itos(i))
        if i == selected_index:
            label.add_theme_color_override("font_color", Color.YELLOW)
        else:
            label.remove_theme_color_override("font_color")