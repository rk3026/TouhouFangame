# TouhouFangameGodot - Core GDScript Conversion
# Starting with: MainGame scene (was MonoGame Game1.cs)

# Export constants from original MonoGame
export (int) := 640 - DefaultWindowSize.X
export (int) := 480 - DefaultWindowSize.Y

# Original MonoGame structures converted to Godot:
# - GraphicsDevice → VisualServer / CanvasItem
# - SpriteBatch → CanvasItem.batch_draw() or Sprite2D nodes
# - GameTime → _process(delta) parameter
# - ContentManager → preload() / ResourceLoader.load()
# - IScene interface → extends Control with _ready/_process/_unhandled_input

# Game state variables (from MonoGame Game1.cs)
var _scaleX := 1.0
var _scaleY := 1.0
var _scaleMatrix := Matrix3.IDENTITY

# Scene management (replaces SceneManager)
var current_scene := null

# Input (replaces InputManager)
var action_select_pressed := false

func _init():
    # Initialize systems like MonoGame's constructor
    # TextureManager.Instance.Initialize equivalent
    # BGMManager.Instance.PlayBGM equivalent
    pass

func _ready():
    # LoadContent equivalent
    # Font loading
    # Texture loading
    # Shader loading
    # Create initial scene
    current_scene = preload("res://Scenes/MainMenu.tscn").instance()
    add_child(current_scene)
    # Set as current scene

func _process(delta):
    # Update equivalent
    # ShaderManager.Instance.Update(delta)
    # SceneManager.Instance.Update(delta)
    # InputManager.Instance.Update()

    # Scene switching handled via signals or change_scene_to_packed

    # Quit equivalent to Environment.Exit(0)
    if Input.is_action_pressed("ui_quit"):
        get_tree().quit()

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_ESCAPE):
            get_tree().quit()
        InputEventKey(event.pressed, KEY_ENTER):
            # Scene selection handled in scenes
            pass

# Scene changing equivalent to MonoGame's SceneManager.AddScene()
func change_scene(new_scene_path: String):
    get_tree().change_scene_to_packed(new_scene_path)
