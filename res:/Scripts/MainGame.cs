# Godot C# Script template for Godot 4.x - MainGame
// Original MonoGame: Game1.cs
// Managers: InputManager, TextureManager, BGMManager, SFXManager, ShaderManager
// Systems: PoolManager, WaveManager, ParticleEffectManager, MovementPatternManager, CollisionStrategyManager, SceneManager, TimerManager

using Godot;

#endregion

/// <summary>
/// Main game script - converted from MonoGame Game1 class
</summary>
public partial class MainGame : Node
{
    // Graphics
    private Sprite2D _whitePixel;
    private Viewport _renderTarget;
    private float _scaleX = 1.0f;
    private float _scaleY = 1.0f;
    private Matrix3 _scaleMatrix = Matrix3.Identity;

    // Managers (Autoload)
    private readonly InputManager _inputManager = (InputManager)GetNode("/root/InputManager");
    private readonly TextureManager _textureManager = (TextureManager)GetNode("/root/TextureManager");
    private readonly BGMManager _bgmManager = (BGMManager)GetNode("/root/BGMManager");
    private readonly SFXManager _sfxManager = (SFXManager)GetNode("/root/SFXManager");
    private readonly ShaderManager _shaderManager = (ShaderManager)GetNode("/root/ShaderManager");
    private readonly PoolManager _poolManager = (PoolManager)GetNode("/root/PoolManager");
    private readonly WaveManager _waveManager = (WaveManager)GetNode("/root/WaveManager");
    private readonly ParticleEffectManager _particleManager = (ParticleEffectManager)GetNode("/root/ParticleEffectManager");
    private readonly MovementPatternManager _movementManager = (MovementPatternManager)GetNode("/root/MovementPatternManager");
    private readonly SceneManager _sceneManager = (SceneManager)GetNode("/root/SceneManager");
    private readonly TimerManager _timerManager = (TimerManager)GetNode("/root/TimerManager");

    // Game state
    private float _gameTime;
    private bool _isRunning = true;

    // UI
    private Label _scoreLabel;
    private Label _waveLabel;

    public override void _Ready()
    {
        // Initialize scaling factors
        _scaleX = 640.0f / 640.0f;
        _scaleY = 480.0f / 480.0f;
        _scaleMatrix = Matrix3.Scale(_scaleX, _scaleY, 1.0f);

        // Create render target (viewport for fixed-size rendering)
        _renderTarget = new Viewport { Size = new Vector2I(640, 480) };

        // Load content
        _LoadContent();

        // Add main menu scene
        _sceneManager.ChangeToScene("MainMenu");

        // Play BGM
        _bgmManager.Play("01. Ghostly Dream ~ Snow or Cherry Petal", true);

        // Subscribe to wave events
        _waveManager.WaveSpawned += OnWaveSpawned;
    }

    public override void _Process(float delta)
    {
        _gameTime = delta;

        // Update managers
        _shaderManager.Update(_gameTime);
        _sceneManager.Update(_gameTime);
        _inputManager.Update();

        // Check for quit
        if (Input.IsActionPressed("ui_quit"))
        {
            GetTree().Quit();
        }
    }

    private void _LoadContent()
    {
        // Load fonts
        var fontsDir = "res://Fonts";
        if (System.IO.Directory.Exists(fontsDir.Plusfont()))
        {
            var fontFiles = System.IO.Directory.GetFiles(fontsDir);
            foreach (var fontFile in fontFiles)
            {
                if (fontFile.EndsWith(".font"))
                {
                    // Godot handles font loading automatically
                }
            }
        }

        // Load textures (sprite sheets)
        var spriteSheetsDir = "res://Data/SpriteSheets";
        if (System.IO.Directory.Exists(spriteSheetsDir))
        {
            var sheetFiles = System.IO.Directory.GetFiles(spriteSheetsDir, "*.json");
            foreach (var sheetFile in sheetFiles)
            {
                var sheetName = System.IO.Path.GetFileNameWithoutExtension(sheetFile);
                _textureManager.LoadSpriteSheet(sheetName, sheetFile);
            }
        }

        // Load shaders
        var shadersDir = "res://Shaders";
        if (System.IO.Directory.Exists(shadersDir))
        {
            var shaderFiles = System.IO.Directory.GetFiles(shadersDir, "*.glsl");
            foreach (var shaderFile in shaderFiles)
            {
                var shaderName = System.IO.Path.GetFileNameWithoutExtension(shaderFile);
                var shader = new Shader();
                shader.ParseFile(shaderFile);
                _shaderManager.StoreShader(shaderName, shader);
            }
        }

        // Load SFX
        var soundsDir = "res://Content/Sounds";
        if (System.IO.Directory.Exists(soundsDir))
        {
            var soundFiles = System.IO.Directory.GetFiles(soundsDir, "*.ogg");
            foreach (var soundFile in soundFiles)
            {
                var soundName = System.IO.Path.GetFileNameWithoutExtension(soundFile);
                _sfxManager.LoadSound(soundName, soundFile);
            }
        }
    }

    private void OnWaveSpawned(int waveNumber)
    {
        GD.Print($"Wave {waveNumber} spawned!");
        _waveLabel.Text = $"Wave: {waveNumber}";
    }
}