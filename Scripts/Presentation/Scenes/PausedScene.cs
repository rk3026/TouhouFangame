using BulletHellGame.Logic.Managers;
using BulletHellGame.Presentation.UI.Menu;

namespace BulletHellGame.Presentation.Scenes
{
    public class PausedScene : IScene
    {
        private Texture2D whitePixel;
        private MenuNavigator menuNavigator;
        private List<MenuOption> menuOptions;

        public bool IsOverlay => true;
        public bool IsMenu => true;

        public PausedScene()
        {

            var style = new MenuOptionStyle1();
            menuOptions = new List<MenuOption>
            {
                new MenuOption("Resume", () => SceneManager.Instance.RemoveScene(), style),
                new MenuOption("Settings", () => SceneManager.Instance.AddScene(new SettingsScene()), style),
                new MenuOption("Exit to Main Menu", () =>
                {
                    SceneManager.Instance.ClearScenes();
                    SceneManager.Instance.AddScene(new MainMenuScene());
                }, style)
            };

            menuNavigator = new MenuNavigator(menuOptions.Count);
        }

        public void Load()
        {

            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);

            BGMManager.Instance.PauseBGM();
        }

        public void Unload()
        {
            BGMManager.Instance.ResumeBGM();
        }

        public void Update(double delta)
        {

            menuNavigator.Update(delta);

            if (InputManager.Instance.ActionPressed(GameAction.Select))
            {
                menuOptions[menuNavigator.SelectedIndex].ExecuteAction();
            }

            if (InputManager.Instance.ActionPressed(GameAction.Pause))
            {
                SceneManager.Instance.RemoveScene();
            }
        }

        public void Draw(Canvas canvas)
        {
            int screenWidth = Main.ScreenWidth;
            int screenHeight = Main.ScreenHeight;

            // Dim the background
            canvas.Draw(whitePixel, new Rect2I(0, 0, screenWidth, screenHeight), Colors.Black * 0.5f);

            // Semi-transparent box in the center
            int boxWidth = screenWidth / 2;
            int boxHeight = screenHeight / 2;
            int boxX = (screenWidth - boxWidth) / 2;
            int boxY = (screenHeight - boxHeight) / 2;

            canvas.Draw(whitePixel, new Rect2I(boxX, boxY, boxWidth, boxHeight), Colors.Black * 0.9f);

            // Draw each menu option
            for (int i = 0; i < menuOptions.Count; i++)
            {
                // Center the text inside the box
                Vector2 textSize = FontManager.Instance.GetFont("DFPPOPCorn-W12").MeasureString(menuOptions[i].Text);
                Vector2 position = new Vector2(
                    boxX + (boxWidth - textSize.X) / 2,
                    boxY + 50 + i * 50
                );

                menuOptions[i].Draw(canvas, i, position, menuNavigator.SelectedIndex);
            }
        }
    }
}
