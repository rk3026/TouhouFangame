namespace BulletHellGame
{
    [Flags]
    public enum SpriteFlip
    {
        None = 0,
        FlipHorizontally = 1,
        FlipVertically = 2,
    }

    /// <summary>
    /// Immediate-mode sprite and text drawing on a Godot <see cref="CanvasItem"/>, used from its <c>_Draw</c>.
    /// Tints follow the game's premultiplied-alpha convention (<c>Colors.White * 0.5f</c> is half-transparent white)
    /// and are converted to Godot's straight alpha here.
    /// </summary>
    public class Canvas
    {
        private readonly CanvasItem _item;
        private Transform2D _base = Transform2D.Identity;

        public Canvas(CanvasItem item) => _item = item;

        /// <summary>Applies a transform to everything drawn until <see cref="End"/>.</summary>
        public void Begin(Transform2D? transform = null)
        {
            _base = transform ?? Transform2D.Identity;
            _item.DrawSetTransformMatrix(_base);
        }

        public void End() => Begin();

        public void Clear(Color color)
        {
            _item.DrawSetTransformMatrix(Transform2D.Identity);
            _item.DrawRect(new Rect2(0, 0, Main.ScreenWidth, Main.ScreenHeight), Straight(color));
            _item.DrawSetTransformMatrix(_base);
        }

        public void Draw(Texture2D texture, Vector2 position, Color color) =>
            Draw(texture, position, null, color, 0f, Vector2.Zero, Vector2.One, SpriteFlip.None, 0f);

        public void Draw(Texture2D texture, Vector2 position, Rect2I? source, Color color) =>
            Draw(texture, position, source, color, 0f, Vector2.Zero, Vector2.One, SpriteFlip.None, 0f);

        public void Draw(Texture2D texture, Vector2 position, Rect2I? source, Color color, float rotation, Vector2 origin, float scale, SpriteFlip flip, float layerDepth) =>
            Draw(texture, position, source, color, rotation, origin, new Vector2(scale, scale), flip, layerDepth);

        public void Draw(Texture2D texture, Vector2 position, Rect2I? source, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteFlip flip, float layerDepth)
        {
            Rect2 src = Source(texture, source);
            DrawQuad(texture, new Transform2D(rotation, scale, 0f, position), new Rect2(-origin, src.Size), src, color, flip);
        }

        public void Draw(Texture2D texture, Rect2I destination, Color color) =>
            Draw(texture, destination, null, color, 0f, Vector2.Zero, SpriteFlip.None, 0f);

        public void Draw(Texture2D texture, Rect2I destination, Rect2I? source, Color color) =>
            Draw(texture, destination, source, color, 0f, Vector2.Zero, SpriteFlip.None, 0f);

        public void Draw(Texture2D texture, Rect2I destination, Rect2I? source, Color color, float rotation, Vector2 origin, SpriteFlip flip, float layerDepth)
        {
            Rect2 src = Source(texture, source);
            if (src.Size.X == 0 || src.Size.Y == 0) return;
            var scale = new Vector2(destination.Size.X / src.Size.X, destination.Size.Y / src.Size.Y);
            DrawQuad(texture, new Transform2D(rotation, scale, 0f, destination.Position), new Rect2(-origin, src.Size), src, color, flip);
        }

        public void DrawString(GameFont font, string text, Vector2 position, Color color) =>
            DrawString(font, text, position, color, 0f, Vector2.Zero, 1f, SpriteFlip.None, 0f);

        public void DrawString(GameFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, float scale, SpriteFlip flip, float layerDepth)
        {
            // Godot draws text from the baseline; the game positions text by its top-left corner.
            _item.DrawSetTransformMatrix(_base * new Transform2D(rotation, new Vector2(scale, scale), 0f, position));
            _item.DrawMultilineString(font.Font, new Vector2(-origin.X, font.Ascent - origin.Y), text, HorizontalAlignment.Left, -1, font.Size, -1, Straight(color));
            _item.DrawSetTransformMatrix(_base);
        }

        private static Rect2 Source(Texture2D texture, Rect2I? source) =>
            source is Rect2I s ? new Rect2(s.Position, s.Size) : new Rect2(Vector2.Zero, texture.GetSize());

        private void DrawQuad(Texture2D texture, Transform2D local, Rect2 rect, Rect2 src, Color color, SpriteFlip flip)
        {
            if (flip != SpriteFlip.None)
            {
                // Mirror the texture inside its own quad, like a UV flip.
                float fx = (flip & SpriteFlip.FlipHorizontally) != 0 ? -1f : 1f;
                float fy = (flip & SpriteFlip.FlipVertically) != 0 ? -1f : 1f;
                Vector2 c = rect.GetCenter();
                local *= new Transform2D(new Vector2(fx, 0), new Vector2(0, fy), new Vector2(c.X - fx * c.X, c.Y - fy * c.Y));
            }

            _item.DrawSetTransformMatrix(_base * local);
            _item.DrawTextureRectRegion(texture, rect, src, Straight(color));
            _item.DrawSetTransformMatrix(_base);
        }

        /// <summary>Premultiplied tint (game convention) to straight alpha (Godot).</summary>
        public static Color Straight(Color c) =>
            c.A <= 0f ? new Color(0, 0, 0, 0) : new Color(Mathf.Min(c.R / c.A, 1f), Mathf.Min(c.G / c.A, 1f), Mathf.Min(c.B / c.A, 1f), c.A);
    }

    /// <summary>A font at a fixed pixel size, measured the way the game lays out text.</summary>
    public sealed class GameFont
    {
        public Font Font { get; }
        public int Size { get; }

        public GameFont(Font font, int size)
        {
            Font = font;
            Size = size;
        }

        public float Ascent => Font.GetAscent(Size);
        public float LineSpacing => Font.GetHeight(Size);
        public Vector2 MeasureString(string text) => Font.GetMultilineStringSize(text, HorizontalAlignment.Left, -1, Size);
    }

    /// <summary>Read-only rectangle/texture accessors the game logic is written against.</summary>
    public static class GodotTypeExtensions
    {
        extension(Rect2I r)
        {
            public int X => r.Position.X;
            public int Y => r.Position.Y;
            public int Width => r.Size.X;
            public int Height => r.Size.Y;
            public int Left => r.Position.X;
            public int Top => r.Position.Y;
            public int Right => r.End.X;
            public int Bottom => r.End.Y;
            public Vector2I Center => r.GetCenter();
        }

        extension(Texture2D t)
        {
            public int Width => t.GetWidth();
            public int Height => t.GetHeight();
            public Rect2I Bounds => new Rect2I(0, 0, t.GetWidth(), t.GetHeight());
        }
    }
}
