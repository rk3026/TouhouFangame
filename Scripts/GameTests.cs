using BulletHellGame.DataAccess.DataLoaders;
using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Managers;
using BulletHellGame.Presentation.Scenes;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BulletHellGame
{
    /// <summary>
    /// In-engine smoke tests: runs the real game (Main) and drives it with simulated key presses.
    /// Run: godot-mono --headless --path . --fixed-fps 60 res://Scenes/GameTests.tscn
    /// Add "-- --screenshots=DIR" (without --headless) to also save screenshots of each step.
    /// Exits with code 0 when every check passes, 1 otherwise.
    /// </summary>
    public partial class GameTests : Main
    {
        private readonly List<string> _failures = new();
        private int _checks;
        private string _screenshotDir;
        private ErrorCounter _errors;

        public override void _Ready()
        {
            _errors = new ErrorCounter();
            OS.AddLogger(_errors);
            Input.UseAccumulatedInput = false;
            _screenshotDir = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--screenshots="))?.Split('=', 2)[1];

            base._Ready();
            _ = RunAsync();
        }

        // Exceptions thrown by the game during a frame become test failures instead of log lines.
        public override void _Process(double delta) => Guard("update", () => base._Process(delta));
        public override void _Draw() => Guard("draw", base._Draw);

        private async Task RunAsync()
        {
            try
            {
                TestData();
                TestSprites();
                await TestPlayEachHeroine();
                await TestMenus();
                await TestEndScreens();
                await TestShaders();
            }
            catch (Exception e)
            {
                Fail($"test runner: {e}");
            }

            Check(_errors.Count == 0, $"engine reported {_errors.Count} error(s), first: {_errors.First}");
            GD.Print(_failures.Count == 0 ? $"ALL {_checks} CHECKS PASSED" : $"{_failures.Count} OF {_checks} CHECKS FAILED");
            GetTree().Quit(_failures.Count == 0 ? 0 : 1);
        }

        private void TestData()
        {
            var area = new Rect2I(15, 15, 397, 450);
            foreach (string name in Names("res://Data/Characters"))
                Check(CharacterDataLoader.LoadCharacterData(name) != null, $"character {name} loads");
            foreach (string name in Names("res://Data/ShotTypes"))
                Check(ShotTypeLoader.LoadShotTypes(name) != null, $"shot type {name} loads");
            // Only Reimu's shots are written so far; the other shot files hold just a description.
            foreach (string name in Names("res://Data/Shots").Where(n => Godot.FileAccess.GetFileAsString($"res://Data/Shots/{n}.json").Contains("\"PowerLevels\"")))
                Check(ShotDataLoader.LoadFromJson(name) != null, $"shot {name} loads");
            Check(CharacterDataLoader.LoadCharacterData("Reimu").ShotTypes.Count > 0, "Reimu has playable shot types");

            var levels = LevelDataLoader.LoadLevelData(area);
            Check(levels.Count > 0, "levels load");
            foreach (int id in LevelDataLoader.GetLevelIds())
                Check(LevelDataLoader.GetLevel(id.ToString(), area) != null, $"level {id} loads");
        }

        private void TestSprites()
        {
            var names = new HashSet<string> { "MainMenu", "CharacterSelectBackground", "ReimuSelect", "MarisaSelect", "SakuyaSelect", "SidebarBackground", "EnemyIndicator", "Level1.Background", "Level1.Bush1", "Level1.Bush2" };
            foreach (string folder in new[] { "Characters", "Shots", "ShotTypes", "Bombs", "Enemies", "Levels", "BulletPatterns" })
            {
                foreach (string file in DirAccess.GetFilesAt($"res://Data/{folder}"))
                {
                    string json = Godot.FileAccess.GetFileAsString($"res://Data/{folder}/{file}");
                    foreach (Match m in Regex.Matches(json, "\"SpriteName\"\\s*:\\s*\"([^\"]+)\""))
                        names.Add(m.Groups[1].Value);
                }
            }

            var fallback = TextureManager.Instance.GetDefaultSpriteData();
            foreach (string name in names)
            {
                var sprite = TextureManager.Instance.GetSpriteData(name);
                Check(sprite != fallback && sprite.Texture != null && sprite.Animations.Count > 0, $"sprite {name} resolves to a texture");
            }
        }

        private async Task TestPlayEachHeroine()
        {
            for (int heroine = 0; heroine < 3; heroine++)
            {
                await Frames(5);
                Check(Top is MainMenuScene, $"[{heroine}] main menu is shown");
                await Shot($"main_menu");

                await Tap(Key.Enter);
                Check(Top is CharacterSelectScene, $"[{heroine}] Start Game opens character select");
                await Tap(Key.Enter); // difficulty
                for (int i = 0; i < heroine; i++) await Tap(Key.Down);
                await Shot($"select_{heroine}");
                await Tap(Key.Enter); // heroine
                await Tap(Key.Enter); // weapon
                Check(Top is TestLMScene, $"[{heroine}] selecting a weapon starts the level");

                // Play: shoot, move, focus and bomb for a few seconds.
                Hold(Key.Space, Key.A, Key.Shift);
                await Frames(90);
                Release(Key.A, Key.Shift);
                Hold(Key.D, Key.W);
                await Frames(90);
                await Shot($"play_{heroine}");
                await Tap(Key.K);
                await Frames(60);
                await Shot($"bomb_{heroine}");
                Release(Key.Space, Key.D, Key.W);

                var level = SceneManager.Instance.SceneStack.OfType<TestLMScene>().FirstOrDefault();
                Check(level != null, $"[{heroine}] level still running after play");
                if (Top is TestLMScene)
                {
                    await Tap(Key.Escape);
                    Check(Top is PausedScene, $"[{heroine}] Escape pauses the level");
                    await Shot($"paused_{heroine}");
                }

                SceneManager.Instance.ClearScenes();
                SceneManager.Instance.AddScene(new MainMenuScene());
            }
        }

        private async Task TestMenus()
        {
            await Frames(5);
            await Tap(Key.Down);
            await Tap(Key.Enter);
            Check(Top is SettingsScene, "Settings opens from the main menu");
            await Tap(Key.Right); // master volume up
            await Shot("settings");

            foreach (var scene in new IScene[] { new KeyConfigScene(), new ShaderConfigScene() })
            {
                SceneManager.Instance.AddScene(scene);
                await Frames(10);
                Check(Top == scene, $"{scene.GetType().Name} runs");
                await Shot(scene.GetType().Name);
                SceneManager.Instance.RemoveScene();
            }

            await Tap(Key.Escape);
            await Frames(5);
            Check(Top is MainMenuScene, "Escape leaves Settings");
        }

        private async Task TestEndScreens()
        {
            var reimu = CharacterDataLoader.LoadCharacterData("Reimu");
            var menuArea = new Rect2I(15, 15, 397, 450);
            SceneManager.Instance.AddScene(new TestLMScene(reimu));
            foreach (var scene in new IScene[] { new RetryMenuScene(menuArea, TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1), reimu), new WinScene(menuArea, reimu), new TestScene(reimu) })
            {
                SceneManager.Instance.AddScene(scene);
                await Frames(20);
                Check(Top == scene, $"{scene.GetType().Name} runs");
                await Shot(scene.GetType().Name);
                SceneManager.Instance.RemoveScene();
            }
            SceneManager.Instance.ClearScenes();
            SceneManager.Instance.AddScene(new MainMenuScene());
        }

        private async Task TestShaders()
        {
            foreach (string name in ShaderManager.Instance.ShaderNames)
            {
                ShaderManager.Instance.SetActiveShader(name);
                ShaderManager.Instance.ShaderEnabled = true;
                await Frames(10);
                Check(ShaderManager.Instance.ActiveShader?.Shader != null, $"shader {name} loads");
                await Shot($"shader_{name}");
            }
            ShaderManager.Instance.ShaderEnabled = false;
        }

        private static IScene Top => SceneManager.Instance.GetCurrentScene();

        private static IEnumerable<string> Names(string folder) =>
            ResourceFiles(folder, ".json").Select(f => f.GetBaseName());

        private async Task Frames(int count)
        {
            for (int i = 0; i < count; i++)
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }

        private async Task Tap(Key key)
        {
            Hold(key);
            await Frames(3);
            Release(key);
            await Frames(3);
        }

        private static void Hold(params Key[] keys) => Send(true, keys);
        private static void Release(params Key[] keys) => Send(false, keys);

        private static void Send(bool pressed, Key[] keys)
        {
            foreach (Key key in keys)
                Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = pressed });
            Input.FlushBufferedEvents();
        }

        private async Task Shot(string name)
        {
            if (_screenshotDir == null) return;
            await Frames(2); // let the current state reach the screen
            DirAccess.MakeDirRecursiveAbsolute(_screenshotDir);
            GetViewport().GetTexture().GetImage().SavePng($"{_screenshotDir}/{name}.png");
        }

        private void Guard(string phase, Action action)
        {
            try { action(); }
            catch (Exception e) { Fail($"{phase} of {Top?.GetType().Name}: {e}"); }
        }

        private void Check(bool ok, string what)
        {
            _checks++;
            if (!ok) Fail(what);
        }

        private void Fail(string what)
        {
            if (_failures.Count < 50) GD.PrintErr($"FAIL: {what}");
            _failures.Add(what);
        }

        /// <summary>Counts engine errors (missing resources, shader compile errors, ...) during the run.</summary>
        private partial class ErrorCounter : Logger
        {
            private readonly object _lock = new();
            public int Count { get; private set; }
            public string First { get; private set; }

            public override void _LogError(string function, string file, int line, string code, string rationale, bool editorNotify, int errorType, Godot.Collections.Array<ScriptBacktrace> scriptBacktraces)
            {
                if (errorType == (int)ErrorType.Warning) return;
                lock (_lock)
                {
                    Count++;
                    First ??= $"{rationale} {code} ({file}:{line})";
                }
            }
        }
    }
}
