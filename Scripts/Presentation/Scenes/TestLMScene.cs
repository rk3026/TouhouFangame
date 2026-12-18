using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Entities;
using BulletHellGame.Logic.Managers;
using BulletHellGame.Presentation.UI;
using ParallaxBackground = BulletHellGame.Presentation.UI.ParallaxBackground;
using System.Linq;

namespace BulletHellGame.Presentation.Scenes
{
    public class TestLMScene : IScene
    {
        private EntityManager _entityManager;
        private LevelManager _levelManager;
        private SystemManager _systemManager;
        private ScreenFlipManager _screenFlipManager;

        // Assets & UI
        private SpriteData _sidebarBackground, _stageBackground, _bush1Sprite, _bush2Sprite;
        private Texture2D whitePixel;
        private GameFont _font;
        private ParallaxBackground _parallaxBackground;
        private GameUI _gameUI;
        private EnemyIndicatorRenderer _enemyIndicatorRenderer;
        private CharacterData _characterData;
        private Dictionary<string, string> phaseSongs;

        // Scene layout
        private Rect2I _playableArea;
        private Rect2I _uiArea;
        private const int _playableAreaOffset = 15;

        // Transition
        private enum TransitionState { None, WaveComplete, BossWave, LevelComplete }
        private TransitionState _transitionState = TransitionState.None;
        private float _transitionTimer = 0f;
        private const float TransitionDuration = 2f;
        private string _transitionMessage = "";

        public bool IsOverlay => false;
        public bool IsMenu => false;

        public TestLMScene(CharacterData characterData)
        {
            Rect2I sceneArea = new Rect2I(0, 0, 640, 480);
            int playableWidth = sceneArea.Width * 2 / 3;

            _playableArea = new Rect2I(_playableAreaOffset, _playableAreaOffset,
                playableWidth - 2 * _playableAreaOffset, sceneArea.Height - 2 * _playableAreaOffset);
            _uiArea = new Rect2I(playableWidth, 0, sceneArea.Width - playableWidth, sceneArea.Height);

            _entityManager = new EntityManager(_playableArea);
            _systemManager = new SystemManager();
            _screenFlipManager = new ScreenFlipManager(_playableArea);
            _enemyIndicatorRenderer = new EnemyIndicatorRenderer();
            _levelManager = new LevelManager(_entityManager, _playableArea);

            _characterData = characterData;
            _entityManager.SpawnPlayer(characterData);

            // Define phase songs
            phaseSongs = new Dictionary<string, string>
            {
                { "SubBoss", "激戦アレンジ 有頂天変  wonderful heaven 東方緋想天" },
                { "Boss", "激戦アレンジ U.N.オーエンは彼女なのか -11th- 東方紅魔郷" },
                { "Normal", "紅魔激走劇  Everlasting..."}
            };

            _levelManager.OnBossSpawned += () =>
            {
                // Determine the current phase and play the corresponding song
                if (_levelManager.GetCurrentWaveType() == WaveType.SubBoss)
                {
                    BGMManager.Instance.PlayBGM(phaseSongs["SubBoss"]);
                }
                else if (_levelManager.GetCurrentWaveType() == WaveType.Boss)
                {
                    BGMManager.Instance.PlayBGM(phaseSongs["Boss"]);
                }

                _transitionState = TransitionState.BossWave;
                _transitionMessage = "Boss Incoming!";
                _transitionTimer = TransitionDuration;
            };

            _levelManager.OnBossDefeated += () =>
            {
                BGMManager.Instance.PlayBGM(phaseSongs["Normal"]);
            };
        }

        public void Load()
        {
            _font = FontManager.Instance.GetFont("DFPPOPCorn-W12");

            _sidebarBackground = TextureManager.Instance.GetSpriteData("SidebarBackground");
            _stageBackground = TextureManager.Instance.GetSpriteData("Level1.Background");
            _bush1Sprite = TextureManager.Instance.GetSpriteData("Level1.Bush1");
            _bush2Sprite = TextureManager.Instance.GetSpriteData("Level1.Bush2");

            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);

            _parallaxBackground = new ParallaxBackground();
            _parallaxBackground.AddLayer(_stageBackground.Texture, _stageBackground.Animations.First().Value.First(), _playableArea, -100f);

            int bushWidth = _bush1Sprite.Animations.First().Value.First().Width;
            Rect2I leftBushArea = new Rect2I(_playableArea.Left, _playableArea.Top, bushWidth, _playableArea.Height);
            Rect2I rightBushArea = new Rect2I(_playableArea.Right - bushWidth, _playableArea.Top, bushWidth, _playableArea.Height);
            _parallaxBackground.AddLayer(_bush1Sprite.Texture, _bush1Sprite.Animations.First().Value.First(), leftBushArea, -100f);
            _parallaxBackground.AddLayer(_bush2Sprite.Texture, _bush2Sprite.Animations.First().Value.First(), rightBushArea, -100f);

            _gameUI = new GameUI(_font, _uiArea, _entityManager);

            List<string> bgms = new()
            {
                "紅魔激走劇  Everlasting...",
                //"激戦アレンジ U.N.オーエンは彼女なのか -11th- 東方紅魔郷",
                //"広有射怪鳥事Till When原曲広有射怪鳥事Till When"
            };
            string bgm = bgms[new Random().Next(bgms.Count)];

            BGMManager.Instance.PlayBGM(bgm);
            _levelManager.StartLevel(1);
        }


        public void Update(double delta)
        {
            float deltaTime = (float)delta;

            HandleTransitionStates(delta);

            // Screen Flip stuff:
            if (InputManager.Instance.ActionPressed(GameAction.MenuUp)) _screenFlipManager.FlipAcrossHorizontal();
            if (InputManager.Instance.ActionPressed(GameAction.MenuLeft)) _screenFlipManager.FlipAcrossVertical();
            if (InputManager.Instance.ActionPressed(GameAction.MenuRight)) _screenFlipManager.Rotate180();
            _screenFlipManager.Update(_entityManager, delta);

            _systemManager.Update(_entityManager, delta);
            ParticleEffectManager.Instance.Update(delta);
            _levelManager.Update(delta);
            _parallaxBackground.Update(delta);
            _gameUI.Update(delta);

            if (InputManager.Instance.ActionPressed(GameAction.Pause))
                SceneManager.Instance.AddScene(new PausedScene());

            if (_entityManager.GetEntityCount(EntityType.Player) == 0)
            {
                int menuPadding = 40;
                Rect2I menuLocation = new Rect2I(
                    _playableArea.X + menuPadding,
                    _playableArea.Y + menuPadding,
                    _playableArea.Width - menuPadding * 2,
                    _playableArea.Height - menuPadding * 2
                );

                SceneManager.Instance.AddScene(new RetryMenuScene(menuLocation, whitePixel, _characterData));
            }

            if (_levelManager.LevelComplete() && !_levelManager.StartNextLevel())
            {
                Rect2I menuLocation = new Rect2I(
                    _playableArea.X + 40,
                    _playableArea.Y + 40,
                    _playableArea.Width - 80,
                    _playableArea.Height - 80
                );
                SceneManager.Instance.AddScene(new WinScene(menuLocation, _characterData));
            }
        }

        private void HandleTransitionStates(double delta)
        {
            // Check for wave transitions (e.g., new wave, wave complete, boss incoming)
            if (_levelManager.WaveJustCompleted)
            {
                _transitionState = TransitionState.WaveComplete;
                _transitionMessage = "Wave Complete!";
                _transitionTimer = TransitionDuration;
            }

            // Countdown for transition display
            if (_transitionTimer > 0)
            {
                _transitionTimer -= (float)delta;
            }
            else
            {
                _transitionState = TransitionState.None;
            }
        }

        public void Draw(Canvas canvas)
        {
            _screenFlipManager.Draw(canvas, () =>
            {
                _systemManager.Draw(_entityManager, canvas);
            }, (bgCanvas) =>
            {
                _parallaxBackground.Draw(bgCanvas, _screenFlipManager.CurrentFlip);
            });
            //_systemManager.Draw(_entityManager, canvas);
            ParticleEffectManager.Instance.Draw(canvas);

            DrawSidebar(canvas);
            _enemyIndicatorRenderer.Draw(_entityManager, canvas);
            _gameUI.Draw(canvas);
            DrawTransitionMessage(canvas);

            DrawWaveTimeLeft(canvas);
        }


        private void DrawWaveTimeLeft(Canvas canvas)
        {
            // Get the current wave time left from the LevelManager
            float waveTimeLeft = _levelManager.GetCurrentWaveTimeLeft();

            string timeText = waveTimeLeft > 0
                ? $"{(int)(waveTimeLeft / 60)}:{waveTimeLeft % 60:00}"
                : "00:00";

            Vector2 position = new Vector2(_playableArea.Right - 55 , _playableArea.Top + 5);
            canvas.DrawString(_font, timeText, position, Colors.White);
        }

        private void DrawTransitionMessage(Canvas canvas)
        {
            if (_transitionState == TransitionState.None) return;

            Vector2 messagePosition = new Vector2(_playableArea.X + 100, _playableArea.Y + 50);

            // Calculate the alpha for the fade effect based on the transition timer
            // We want it to fade in and out once, so we just want a smooth 0 -> 1 -> 0 transition.
            float alpha = 1f - Math.Abs(2f * (_transitionTimer / TransitionDuration) - 1f);

            Color messageColor = Colors.White * alpha;
            Color outlineColor = Colors.Black * alpha;

            // Offset for the outline (you can adjust the offsets for thicker or thinner outline)
            float outlineOffset = 2f;

            // Draw the outline by rendering the text in different directions
            canvas.DrawString(_font, _transitionMessage, messagePosition + new Vector2(-outlineOffset, -outlineOffset), outlineColor); // Top-Left
            canvas.DrawString(_font, _transitionMessage, messagePosition + new Vector2(outlineOffset, -outlineOffset), outlineColor);  // Top-Right
            canvas.DrawString(_font, _transitionMessage, messagePosition + new Vector2(-outlineOffset, outlineOffset), outlineColor); // Bottom-Left
            canvas.DrawString(_font, _transitionMessage, messagePosition + new Vector2(outlineOffset, outlineOffset), outlineColor);  // Bottom-Right

            // Finally, draw the main message on top of the outline
            canvas.DrawString(_font, _transitionMessage, messagePosition, messageColor);
        }

        private void DrawSidebar(Canvas canvas)
        {
            Rect2I sourceRect = _sidebarBackground.Animations.First().Value.First();
            int tileWidth = sourceRect.Width;
            int tileHeight = sourceRect.Height;

            for (int y = 0; y < Main.ScreenHeight; y += tileHeight)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(0, y, _playableArea.Left, Math.Min(tileHeight, Main.ScreenHeight - y)), sourceRect, Colors.White);

            for (int y = 0; y < Main.ScreenHeight; y += tileHeight)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(_playableArea.Right, y, Main.ScreenWidth - _playableArea.Right, Math.Min(tileHeight, Main.ScreenHeight - y)), sourceRect, Colors.White);

            for (int x = _playableArea.Left; x < _playableArea.Right; x += tileWidth)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(x, 0, Math.Min(tileWidth, _playableArea.Right - x), _playableArea.Top), sourceRect, Colors.White);

            for (int x = _playableArea.Left; x < _playableArea.Right; x += tileWidth)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(x, _playableArea.Bottom, Math.Min(tileWidth, _playableArea.Right - x), Main.ScreenHeight - _playableArea.Bottom), sourceRect, Colors.White);
        }
    }
}
