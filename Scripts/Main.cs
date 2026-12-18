using BulletHellGame.Logic.Managers;

namespace BulletHellGame
{
    /// <summary>
    /// Godot entry node (formerly MonoGame's Game1): loads content, then updates and draws the scene stack every frame.
    /// </summary>
    public partial class Main : Node2D
    {
        // 640 x 480 is Retro/Arcade dimensions (like for Touhou 07 - Perfect Cherry Blossom)
        public const int ScreenWidth = 640;
        public const int ScreenHeight = 480;

        private Canvas _canvas;
        private ColorRect _postProcess;

        public override void _Ready()
        {
            _canvas = new Canvas(this);
            BGMManager.Instance.Initialize(this);
            SFXManager.Instance.Initialize(this);

            LoadFonts();
            LoadTextures();
            LoadShaders();
            LoadSFX();

            // Full-screen shader pass over everything drawn by the scenes
            var layer = new CanvasLayer();
            _postProcess = new ColorRect { Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore };
            _postProcess.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            layer.AddChild(_postProcess);
            AddChild(layer);

            // Adding the mainmenu scene to begin the game
            SceneManager.Instance.AddScene(new MainMenuScene());
        }

        public override void _Process(double delta)
        {
            SceneManager.Instance.Update(delta);
            InputManager.Instance.Update();

            _postProcess.Material = ShaderManager.Instance.ActiveShader;
            _postProcess.Visible = ShaderManager.Instance.ShaderEnabled && ShaderManager.Instance.ActiveShader != null;
            QueueRedraw();
        }

        public override void _Draw()
        {
            _canvas.Clear(Colors.Black);
            SceneManager.Instance.Draw(_canvas);
        }

        private static void LoadFonts()
        {
            FontManager.Instance.LoadFont("DFPPOPCorn-W12", GD.Load<Font>("res://Content/Fonts/DFPPOPCorn-W12.ttf"));
            FontManager.Instance.LoadFont("Arial", new SystemFont { FontNames = new[] { "Arial", "Liberation Sans", "sans-serif" } });
        }

        private static void LoadTextures()
        {
            foreach (string file in ResourceFiles("res://Data/SpriteSheets", ".json"))
            {
                TextureManager.Instance.LoadSpriteSheetData($"res://Data/SpriteSheets/{file}");
            }
        }

        private static void LoadShaders()
        {
            var crt = LoadShader("CRT");
            crt.SetShaderParameter("hardScan", -4.0f);    // Increase = sharper scanlines, more defined. Decrease = softer scanlines, blurrier.
            crt.SetShaderParameter("hardPix", -1.0f);     // Increase = sharper pixels, more crisp. Decrease = softer pixels, more blur.
            crt.SetShaderParameter("warpX", 0.002f);      // Increase = more horizontal screen warping (curvature). Decrease = flatter screen.
            crt.SetShaderParameter("warpY", 0.0025f);     // Increase = more vertical screen warping (curvature). Decrease = flatter screen.
            crt.SetShaderParameter("maskDark", 0.6f);     // Increase = darker shadow mask, more contrast. Decrease = lighter shadow mask, less contrast.
            crt.SetShaderParameter("maskLight", 1.4f);    // Increase = brighter highlights. Decrease = dimmer highlights.
            crt.SetShaderParameter("brightboost", 0.8f);  // Increase = boosts overall brightness. Decrease = darkens the screen.
            crt.SetShaderParameter("shadowMask", 1.0f);   // Increase = more visible shadow mask pattern. Decrease = less visible pattern.
            crt.SetShaderParameter("bloomAmount", 0.1f);  // Increase = more glow/bloom effect, softer visuals. Decrease = less glow, sharper visuals.
            crt.SetShaderParameter("shape", 0.9f);        // Increase = more screen curvature. Decrease = flatter screen.
            ShaderManager.Instance.StoreShader("CRT", crt);
            ShaderManager.Instance.StoreShader("Glitch", LoadShader("Glitch"));
            ShaderManager.Instance.StoreShader("MagicAura", LoadShader("MagicAura"));
        }

        private static ShaderMaterial LoadShader(string name) =>
            new ShaderMaterial { Shader = GD.Load<Shader>($"res://Content/Shaders/{name}.gdshader") };

        private static void LoadSFX()
        {
            foreach (string file in ResourceFiles("res://Content/Sounds", ".wav"))
            {
                SFXManager.Instance.LoadSound(file.GetBaseName(), $"res://Content/Sounds/{file}");
            }
        }

        /// <summary>Files in a res:// folder, also in exported builds where imported files are listed as *.import / *.remap.</summary>
        public static IEnumerable<string> ResourceFiles(string folder, string extension)
        {
            var seen = new HashSet<string>();
            foreach (string listed in DirAccess.GetFilesAt(folder))
            {
                string file = listed.TrimSuffix(".import").TrimSuffix(".remap");
                if (file.EndsWith(extension, StringComparison.OrdinalIgnoreCase) && seen.Add(file))
                    yield return file;
            }
        }
    }
}
