namespace BulletHellGame.Presentation.UI.Menu
{
    public abstract class UIElement
    {
        public Vector2 Position { get; set; }
        public bool IsVisible { get; set; } = true;

        protected Texture2D _whitePixel;
        protected GameFont _font;

        public UIElement(Vector2 position, Texture2D whitePixel, GameFont font)
        {
            Position = position;
            _whitePixel = whitePixel;
            _font = font;
        }

        // Abstract methods for updating and drawing UI elements
        public abstract void Update(double delta);
        public abstract void Draw(Canvas canvas);

        // Optionally, you can add helper functions here for common behaviors
        protected void DrawOutlinedText(Canvas canvas, string text, Vector2 position, Color outlineColor, int outlineWidth)
        {
            for (int x = -outlineWidth; x <= outlineWidth; x++)
            {
                for (int y = -outlineWidth; y <= outlineWidth; y++)
                {
                    if (x == 0 && y == 0) continue;

                    canvas.DrawString(_font, text, position + new Vector2(x, y), outlineColor);
                }
            }
        }
    }

}
