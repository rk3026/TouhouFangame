# Settings.gd - Godot SettingsScript
# Converted from MonoGame SettingsScene

extends Control

# Settings state
var selected_setting := 0
var settings_options := ["Volume", "Key Binding", "Display", "Back"]

func _ready():
    # Setup settings UI
    update_selection()

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_UP):
            selected_setting = (selected_setting - 1) % settings_options.size()
            update_selection()
        InputEventKey(event.pressed, KEY_DOWN):
            selected_setting = (selected_setting + 1) % settings_options.size()
            update_selection()
        InputEventKey(event.pressed, KEY_ENTER):
            match selected_setting:
                0: # Volume
                    get_tree().change_scene_to_packed("res://Scenes/VolumeSettings.tscn")
                1: # Key Binding
                    get_tree().change_scene_to_packed("res://Scenes/KeyBinding.tscn")
                2: # Display
                    get_tree().change_scene_to_packed("res://Scenes/DisplaySettings.tscn")
                3: # Back
                    get_tree().change_scene_to_packed("res://Scenes/MainMenu.tscn")

func update_selection():
    for i in range(settings_options.size()):
        var label = get_node("/Menu/Setting" + itos(i))
        if i == selected_setting:
            label.add_theme_color_override("font_color", Color.YELLOW)
        else:
            label.remove_theme_color_override("font_color")