using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Managers;

namespace BulletHellGame.Presentation.Scenes
{
    public class WinScene : IScene
    {
        private Texture2D whitePixel;
        private int selectedIndex;
        private string[] menuOptions = { "Play Again", "Settings", "Exit to Main Menu" };
        private Rect2I _menuLocation;
        private CharacterData _characterData;

        public bool IsOverlay => true;
        public bool IsMenu => true;

        public WinScene(Rect2I menuLocation, CharacterData characterData)
        {
            _menuLocation = menuLocation;
            _characterData = characterData;
        }

        public void Load()
        {
            BGMManager.Instance.PlayBGM("CheerfulHeart_Victory");

            // Create a 1x1 white pixel texture for the _stageBackground
            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);
        }

        public void Update(double delta)
        {
            // Navigation
            if (InputManager.Instance.ActionPressed(GameAction.MenuUp))
            {
                selectedIndex--;
                if (selectedIndex < 0)
                    selectedIndex = menuOptions.Length - 1; // Wrap to last option
            }
            if (InputManager.Instance.ActionPressed(GameAction.MenuDown))
            {
                selectedIndex++;
                if (selectedIndex >= menuOptions.Length)
                    selectedIndex = 0; // Wrap to first option
            }

            if (InputManager.Instance.ActionPressed(GameAction.Select))
            {
                switch (selectedIndex)
                {
                    case 0:
                        // Resume Game
                        SceneManager.Instance.RemoveScene();
                        SceneManager.Instance.RemoveScene();
                        SceneManager.Instance.AddScene(new TestLMScene(_characterData));

                        break;
                    case 1:
                        // Go to settings
                        SceneManager.Instance.AddScene(new SettingsScene());
                        break;
                    case 2:
                        // Exit to Main Menu
                        SceneManager.Instance.ClearScenes();
                        SceneManager.Instance.AddScene(new MainMenuScene());
                        break;
                }
            }
        }

        public void Draw(Canvas canvas)
        {
            // Get window size
            int screenWidth = Main.ScreenWidth;
            int screenHeight = Main.ScreenHeight;

            // Semi-transparent overlay
            canvas.Draw(whitePixel, new Rect2I(0, 0, screenWidth, screenHeight), Colors.Black * 0.5f);

            // Draw _menuLocation box
            canvas.Draw(whitePixel, _menuLocation, Colors.Black * 0.9f);

            // Calculate the center of the menu location
            Vector2 menuCenter = new Vector2(_menuLocation.X + _menuLocation.Width / 2, _menuLocation.Y + _menuLocation.Height / 2);

            // Draw "Level Complete!" text at the top of the menu
            string levelCompleteText = "Level Complete!";
            Vector2 levelCompleteSize = FontManager.Instance.GetFont("DFPPOPCorn-W12").MeasureString(levelCompleteText);
            Vector2 levelCompletePosition = new Vector2(menuCenter.X - levelCompleteSize.X / 2, _menuLocation.Y + 20);
            DrawOutlinedText(canvas, levelCompleteText, levelCompletePosition, Colors.Black, 2);
            canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), levelCompleteText, levelCompletePosition, Colors.Yellow);

            // Draw menu options centered within _menuLocation
            float optionSpacing = 50f;
            float startY = levelCompletePosition.Y + levelCompleteSize.Y + 40;

            for (int i = 0; i < menuOptions.Length; i++)
            {
                Vector2 textSize = FontManager.Instance.GetFont("DFPPOPCorn-W12").MeasureString(menuOptions[i]);
                Vector2 position = new Vector2(menuCenter.X - textSize.X / 2, startY + i * optionSpacing);

                if (i == selectedIndex)
                {
                    // Highlight box
                    canvas.Draw(whitePixel, new Rect2I((int)position.X - 10, (int)position.Y - 5, (int)textSize.X + 20, (int)textSize.Y + 10), Colors.White);

                    // Draw outline effect
                    DrawOutlinedText(canvas, menuOptions[i], position, Colors.Black, 2);
                }

                // Draw the text
                Color textColor = i == selectedIndex ? Colors.Red : Colors.White;
                canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), menuOptions[i], position, textColor);
            }
        }



        private void DrawOutlinedText(Canvas canvas, string text, Vector2 position, Color outlineColor, int outlineWidth)
        {
            for (int x = -outlineWidth; x <= outlineWidth; x++)
            {
                for (int y = -outlineWidth; y <= outlineWidth; y++)
                {
                    if (x == 0 && y == 0) continue;

                    canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), text, position + new Vector2(x, y), outlineColor);
                }
            }
        }
    }
}
