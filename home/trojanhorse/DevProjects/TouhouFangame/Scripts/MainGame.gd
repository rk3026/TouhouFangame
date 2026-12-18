# TouhouFangameGodot - MainGame.gd
# Converted from MonoGame Game1.cs
# Core gameplay scene: replaces Game1 class

# Core game systems (autoload references - register in Project Settings → Autoload)
# /root/InputManager, /root/TextureManager, /root/BGMManager, /root/SFXManager, /root/ShaderManager

# Game state variables (from MonoGame Game1.cs)
var _game_time := null
var _is_running := true

# Graphics (MonoGame → Godot equivalents)
var _white_pixel : Texture2D = null
var _render_target : Viewport = null
var _scale_x : float = 1.0
var _scale_y : float = 1.0
var _scale_matrix : Matrix3 = Matrix3.IDENTITY

# Managers (autoload references)
var _texture_manager := null
var _bgm_manager := null
var _sfx_manager := null
var _shader_manager := null
var _scene_manager := null

# Scene management
var _current_scene := null

func _ready():
    # Initialize manager references (autoload)
    _texture_manager = get_node("/root/TextureManager")
    _bgm_manager = get_node("/root/BGMManager")
    _sfx_manager = get_node("/root/SFXManager")
    _shader_manager = get_node("/root/ShaderManager")
    _scene_manager = get_node("/root/SceneManager")

    # Initialize scaling factors
    _scale_x = 640.0 / 640.0  # DefaultWindowSize.X
    _scale_y = 480.0 / 480.0  # DefaultWindowSize.Y
    _scale_matrix = Matrix3.SCALE(_scale_x, _scale_y, 1.0)

    # Create render target (MonoGame render target equivalent)
    _render_target = Viewport()
    _render_target.size = Vector2(640, 480)

    # Load content
    _load_content()

    # Add main menu scene (equivalent to SceneManager.Instance.AddScene)
    _current_scene = preload("res://Scenes/MainMenu.tscn").instance()
    add_child(_current_scene)

    # Play BGM equivalent to MonoGame's BGMManager.Instance.PlayBGM
    _bgm_manager.play("01. Ghostly Dream ~ Snow or Cherry Petal")

func _process(delta: float):
    # Update from MonoGame Update(gameTime)
    _game_time = delta

    # ShaderManager.Instance.Update(delta)
    _shader_manager.update(_game_time)

    # SceneManager.Instance.Update(delta)
    _scene_manager.update(_game_time)

    # InputManager.Instance.Update()
    _input_manager_update()

    # base.Update(gameTime) equivalent check
    # Check for quit
    if Input.is_action_pressed("ui_quit"):
        get_tree().quit()

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_ESCAPE):
            get_tree().quit()

        InputEventKey(event.pressed, KEY_F4) with Input.get_command():
            # Alt+F4 or Cmd+Q equivalent
            get_tree().quit()

        # Scene selection handled in individual scenes
        # Input action checking
        InputEventAction():
            match Input.get_action_press_mask():
                # Will be handled in scene-specific input
                pass

func _load_content():
    # LoadFonts equivalent from MonoGame Game1.cs
    var fonts_dir := "res://Fonts"
    if Directory.exists(fonts_dir):
        var font_files := Directory.get_files(fonts_dir)
        for font_file in font_files:
            if font_file.endswith(".font"):  # Godot .font format
                var font_name := base.file_get_extension(font_file).remove_suffix(".font")
                _texture_manager.load_font(font_name, fonts_dir + "/" + font_file)

    # LoadTextures equivalent from MonoGame Game1.cs
    var sprite_sheets_dir := "res://Data/SpriteSheets"
    if Directory.exists(sprite_sheets_dir):
        var json_files := Directory.get_files(sprite_sheets_dir)
        for sheet_file in json_files:
            if sheet_file.endswith(".json"):
                var sheet_name := base.file_get_extension(sheet_file).remove_suffix(".json")
                # Load sprite sheet data (Godot equivalent of MonoGame's TextureManager.LoadSpriteSheetData)
                _texture_manager.load_sprite_sheet(sheet_name, sprite_sheets_dir + "/" + sheet_file)

    # LoadShaders equivalent from MonoGame Game1.cs
    var shaders_dir := "res://Shaders"
    if Directory.exists(shaders_dir):
        var shader_files := Directory.get_files(shaders_dir)
        for shader_file in shader_files:
            if shader_file.endswith(".glsl"):
                var shader_name := base.file_get_extension(shader_file).remove_suffix(".glsl")
                var shader_path := shaders_dir + "/" + shader_file
                var shader := Shader.new()
                shader.parse(shader_path)
                _shader_manager.store_shader(shader_name, shader)

    # LoadSFX equivalent from MonoGame Game1.cs
    var sounds_dir := "res://Content/Sounds"
    if Directory.exists(sounds_dir):
        var sound_files := Directory.get_recursive_files(sounds_dir, "*.ogg")
        for sound_file in sound_files:
            var sound_name := base.path_relative(sounds_dir, sound_file)
            _sfx_manager.load_sound(sound_name, sound_file)

func _input_manager_update():
    # InputManager.Instance.Update() equivalent
    # Process input states, just-pressed, etc.
    # This is called from _process() after scene update
    pass

func change_scene(new_scene_path: String):
    # Equivalent to SceneManager.Instance.AddScene()
    get_tree().change_scene_to_packed(new_scene_path)
