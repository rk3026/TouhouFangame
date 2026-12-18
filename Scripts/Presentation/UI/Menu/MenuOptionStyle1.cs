using BulletHellGame.Logic.Managers;

namespace BulletHellGame.Presentation.UI.Menu
{
    public class MenuOptionStyle1 : IMenuOptionStyle
    {
        private Texture2D whitePixel;

        public MenuOptionStyle1()
        {

            // Create a 1x1 white pixel texture for the box
            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);
        }

        public void Draw(Canvas canvas, string text, int index, Vector2 position, int selectedIndex)
        {
            if (index == selectedIndex)
            {
                // Animate the box
                float time = (float)(Time.GetTicksMsec() / 1000.0);
                float offsetX = (float)Math.Sin(time * 5) * 3; // Oscillation effect
                float offsetY = (float)Math.Cos(time * 5) * 3; // Oscillation effect

                // Draw a box around the selected option with the animation
                var textSize = FontManager.Instance.GetFont("DFPPOPCorn-W12").MeasureString(text);
                var boxPosition = position - new Vector2(5, 5) + new Vector2(offsetX, offsetY);
                var boxSize = new Vector2(textSize.X + 10, textSize.Y + 10);

                // Draw the box with rotation
                canvas.Draw(whitePixel, new Rect2I((int)boxPosition.X, (int)boxPosition.Y, (int)boxSize.X, (int)boxSize.Y), Colors.White);

                // Outline effect for selected option
                DrawOutlinedText(canvas, text, position + new Vector2(offsetX, offsetY), Colors.Black, 2);
            }

            // Draw the actual menu option text
            Color textColor = (index == selectedIndex) ? Colors.Red : Colors.White;
            canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), text, position, textColor);
        }

        // Helper function to draw outlined text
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
