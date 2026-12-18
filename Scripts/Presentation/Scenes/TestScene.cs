using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Entities;
using BulletHellGame.Logic.Managers;
using BulletHellGame.Logic.Utilities.EntityDataGenerator;
using BulletHellGame.Presentation.UI;
using ParallaxBackground = BulletHellGame.Presentation.UI.ParallaxBackground;
using System.Linq;

namespace BulletHellGame.Presentation.Scenes
{
    public class TestScene : IScene
    {
        // Managers and Graphics:
        private EntityManager _entityManager;
        private WaveManager _waveManager;
        private SystemManager _systemManager;

        // SpriteName/Texture Assets:
        private SpriteData _sidebarBackground;
        private SpriteData _stageBackground;
        private SpriteData _bush1Sprite;
        private SpriteData _bush2Sprite;
        private Texture2D whitePixel;
        private GameFont _font;

        // UI Elements:
        private ParallaxBackground _parallaxBackground;
        private GameUI _gameUI;
        private EnemyIndicatorRenderer _enemyIndicatorRenderer;

        // Scene Data:
        private Rect2I _playableArea;
        private Rect2I _uiArea;
        private const int _playableAreaOffset = 15; // Offset for the playable area on all sides
        private CharacterData _characterData;

        public bool IsOverlay => false;
        public bool IsMenu => false;

        public TestScene(CharacterData characterData)
        {
            Rect2I sceneArea = new Rect2I(0, 0, 640, 480); // Bad, move this out, get the dimensions from the game1's dimensions.
            int playableWidth = sceneArea.Width * 5 / 7;
            int playableHeight = sceneArea.Height;

            _playableArea = new Rect2I(
                _playableAreaOffset,  // Offset from the left edge
                _playableAreaOffset,  // Offset from the top edge
                playableWidth - 2 * _playableAreaOffset,  // Width with offsets applied
                playableHeight - 2 * _playableAreaOffset // Height with offsets applied
            );

            _uiArea = new Rect2I(
                playableWidth,  // Starts right after the playable area
                0,
                sceneArea.Width - playableWidth,
                sceneArea.Height
            );

            _enemyIndicatorRenderer = new EnemyIndicatorRenderer();
            _entityManager = new EntityManager(_playableArea);
            // _waveManager = new WaveManager(_entityManager);
            _systemManager = new SystemManager();

            // Load the player entity into the scene
            _characterData = characterData;
            _entityManager.SpawnPlayer(_characterData);
        }

        public void Load()
        {
            // Load font and textures
            _font = FontManager.Instance.GetFont("DFPPOPCorn-W12");
            _sidebarBackground = TextureManager.Instance.GetSpriteData("SidebarBackground");
            _stageBackground = TextureManager.Instance.GetSpriteData("Level1.Background");
            _bush1Sprite = TextureManager.Instance.GetSpriteData("Level1.Bush1");
            _bush2Sprite = TextureManager.Instance.GetSpriteData("Level1.Bush2");

            // Create a 1x1 white pixel texture
            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);

            _parallaxBackground = new ParallaxBackground();

            // Add background layer (stretched to fill the playable area)
            _parallaxBackground.AddLayer(
                _stageBackground.Texture,
                _stageBackground.Animations.First().Value.First(),
                _playableArea,
                speed: -100f
            );

            // Determine bush width from sprite data
            int bushWidth = _bush1Sprite.Animations.First().Value.First().Width;

            // Define bush areas on the left and right sides
            Rect2I leftBushArea = new Rect2I(_playableArea.Left, _playableArea.Top, bushWidth, _playableArea.Height);
            Rect2I rightBushArea = new Rect2I(_playableArea.Right - bushWidth, _playableArea.Top, bushWidth, _playableArea.Height);

            // Add left and right bushes as parallax layers
            _parallaxBackground.AddLayer(_bush1Sprite.Texture, _bush1Sprite.Animations.First().Value.First(), leftBushArea, -100f);
            _parallaxBackground.AddLayer(_bush2Sprite.Texture, _bush2Sprite.Animations.First().Value.First(), rightBushArea, -100f);

            BGMManager.Instance.PlayBGM("紅魔激走劇  Everlasting...");
            _gameUI = new GameUI(_font, _uiArea, _entityManager);
        }

        public void Update(double delta)
        {
            // Update all entities
            _systemManager.Update(_entityManager, delta);
            //_waveManager.Update(delta);

            if (InputManager.Instance.ActionPressed(GameAction.Pause))
            {
                SceneManager.Instance.AddScene(new PausedScene());
                return;
            }

            if (_entityManager.GetEntityCount(EntityType.Player) == 0)
            {
                // Shrink the menu size slightly compared to the playable area
                int menuPadding = 40;
                Rect2I menuLocation = new Rect2I(
                    _playableArea.X + menuPadding,
                    _playableArea.Y + menuPadding,
                    _playableArea.Width - menuPadding * 2,
                    _playableArea.Height - menuPadding * 2
                );

                // Add the RetryMenuScene with the smaller menu location
                SceneManager.Instance.AddScene(new RetryMenuScene(menuLocation, whitePixel, _characterData));
            }

            _parallaxBackground.Update(delta);
            _gameUI.Update(delta);

            if (InputManager.Instance.KeyPressed(Key.F))
                SpawnEnemyGrid(5, 50);

            if (InputManager.Instance.KeyPressed(Key.G))
                SpawnBoss();
        }

        public void Draw(Canvas canvas)
        {
            //if (_waveManager.IsWaveComplete())
            //{
            //    Draw a "Wave Complete" message
            //}

            _parallaxBackground.Draw(canvas);

            // Draw all entities within the playable area
            _systemManager.Draw(_entityManager, canvas);

            // Drawing the sidebar UI background
            Rect2I sourceRect = _sidebarBackground.Animations.First().Value.First();
            int tileWidth = sourceRect.Width;
            int tileHeight = sourceRect.Height;
            for (int y = 0; y < Main.ScreenHeight; y += tileHeight)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(0, y, _playableArea.Left, Math.Min(tileHeight, Main.ScreenHeight - y)), sourceRect, Colors.White, 0f, Vector2.Zero, SpriteFlip.None, 0f);
            for (int y = 0; y < Main.ScreenHeight; y += tileHeight)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(_playableArea.Right, y, Main.ScreenWidth - _playableArea.Right, Math.Min(tileHeight, Main.ScreenHeight - y)), sourceRect, Colors.White, 0f, Vector2.Zero, SpriteFlip.None, 0f);
            for (int x = _playableArea.Left; x < _playableArea.Right; x += tileWidth)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(x, 0, Math.Min(tileWidth, _playableArea.Right - x), _playableArea.Top), sourceRect, Colors.White, 0f, Vector2.Zero, SpriteFlip.None, 0f);
            for (int x = _playableArea.Left; x < _playableArea.Right; x += tileWidth)
                canvas.Draw(_sidebarBackground.Texture, new Rect2I(x, _playableArea.Bottom, Math.Min(tileWidth, _playableArea.Right - x), Main.ScreenHeight - _playableArea.Bottom), sourceRect, Colors.White, 0f, Vector2.Zero, SpriteFlip.None, 0f);
            
            _enemyIndicatorRenderer.Draw(_entityManager, canvas);
            _gameUI.Draw(canvas);
        }

        private void SpawnEnemyGrid(int gridSize, float offset)
        {
            float baseSpawnX = _playableArea.Center.X;
            float baseSpawnY = _playableArea.Top + offset;

            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    float spawnX = baseSpawnX + (col - gridSize / 2) * offset;
                    float spawnY = baseSpawnY + row * offset;

                    spawnX = Mathf.Clamp(spawnX, _playableArea.Left, _playableArea.Right);
                    spawnY = Mathf.Clamp(spawnY, _playableArea.Top, _playableArea.Bottom);

                    _entityManager.SpawnEnemy(EntityDataGenerator.CreateEnemyData(), new Vector2(spawnX, spawnY));
                }
            }
        }

        private void SpawnBoss()
        {
            BossData bossData = EntityDataGenerator.CreateBossData();
            Vector2 spawnPos = new Vector2(_entityManager.Bounds.Width / 2, _entityManager.Bounds.Height / 10);
            _entityManager.SpawnBoss(bossData, spawnPos);
        }
    }
}
