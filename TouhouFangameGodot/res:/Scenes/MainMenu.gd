class_name MainMenuScene
extends Control

# Main Menu Scene - Godot Conversion
# Original: MonoGame MainMenuScene
# Converts XNA GraphicsDevice, SpriteBatch, ContentManager to Godot CanvasItemServer, Control, Resources

# Scene constants
enum MenuOption { START_GAME, SETTINGS, EXIT }

# Node references
export var title_font: NodePath = "TitleLabel/font"
export var background_texture: NodePath = "Background/TextureRect/texture"
var menu_options: Array = []
var selected_index: int = 0

# Game systems (Godot equivalents)
var font_resource := null
var bgm_player := null

func _ready():
    # Initialize font
    font_resource = ResourceLoader.load("res://Fonts/DFPPOPCorn-W12.font")

    # Setup UI
    var title = $TitleLabel
    title.font = font_resource
    title.content = "Touhou Fangame"

    # Load background
    var bg = $Background/TextureRect
    bg.texture = ResourceLoader.load("res://Data/SpriteSheets/MenuAndOtherScreens.json")  # Would load actual texture

    # Setup menu options
    menu_options = [
        {"text": "Start Game", "scene": "res://Scenes/CharacterSelect.tscn"},
        {"text": "Settings", "scene": "res://Scenes/Settings.tscn"},
        {"text": "Exit", "action": "quit"}
    ]

    # Play BGM equivalent
    # bgm_player = AudioStreamPlayer2D("BackgroundMusic")
    # add_child(bgm_player)
    # bgm_player.stream = ResourceLoader.load("res://Content/Music/01. Ghostly Dream ~ Snow or Cherry Petal.ogg")
    # bgm_player.play()

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_UP):
            selected_index = (selected_index - 1) % menu_options.size()
            update_selection()
        InputEventKey(event.pressed, KEY_DOWN):
            selected_index = (selected_index + 1) % menu_options.size()
            update_selection()
        InputEventKey(event.pressed, KEY_ENTER):
            var option = menu_options[selected_index]
            match option:
                {"scene": var s}: get_tree().change_scene_to_packed(s)
                {"action": var a}: get_tree().a()
                null: pass

func update_selection():
    for i, opt in menu_options.indexed():
        var btn = get_node("/Menu/" + str(i))
        if i == selected_index:
            btn.add_theme_color_override("font_color", Color.YELLOW)
        else:
            btn.remove_theme_color_override("font_color")
