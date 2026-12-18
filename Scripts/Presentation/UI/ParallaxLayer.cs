
namespace BulletHellGame.Presentation.UI
{
    public class ParallaxLayer
    {
        private Texture2D _texture;
        private Rect2I _sourceRect;
        private Rect2I _parallaxArea;
        private float _speed;
        private float _scrollOffset;

        public ParallaxLayer(Texture2D texture, Rect2I sourceRect, Rect2I parallaxArea, float speed)
        {
            _texture = texture;
            _sourceRect = sourceRect;
            _parallaxArea = parallaxArea;
            _speed = speed;
            _scrollOffset = 0f;
        }

        public void Update(double delta, SpriteFlip se = SpriteFlip.None)
        {
            float direction = 1f;
            if ((se & SpriteFlip.FlipVertically) != 0)
                direction = -1f;

            _scrollOffset += direction * _speed * (float)delta;

            // Wrap the scroll offset for both directions
            if (_scrollOffset >= _sourceRect.Height)
                _scrollOffset -= _sourceRect.Height;
            else if (_scrollOffset <= -_sourceRect.Height)
                _scrollOffset += _sourceRect.Height;
        }

        public void Draw(Canvas canvas, SpriteFlip screenFlip = SpriteFlip.None)
        {
            // Handle negative offset correctly
            int topClippedAmount = (int)(_scrollOffset % _sourceRect.Height);
            if (topClippedAmount < 0)
                topClippedAmount += _sourceRect.Height;

            float startY = _parallaxArea.Top - topClippedAmount;
            bool flipVertically = (screenFlip & SpriteFlip.FlipVertically) != 0;

            for (int i = 0; i <= _parallaxArea.Height / _sourceRect.Height + 1; i++)
            {
                float tileY = startY + i * _sourceRect.Height;

                // Calculate the visible part of the tile that fits inside the parallax area
                int visibleTop = (int)Math.Max(_parallaxArea.Top, tileY);
                int visibleBottom = (int)Math.Min(_parallaxArea.Bottom, tileY + _sourceRect.Height);
                int visibleHeight = visibleBottom - visibleTop;

                if (visibleHeight > 0)
                {
                    int sourceY = _sourceRect.Y + (visibleTop - (int)tileY);
                    Rect2I clippedSourceRect = new Rect2I(_sourceRect.X, sourceY, _sourceRect.Width, visibleHeight);

                    Rect2I destinationRect;

                    if (flipVertically)
                    {
                        // Flip vertically: draw from the bottom up
                        int flippedY = _parallaxArea.Bottom - (visibleTop - _parallaxArea.Top) - visibleHeight;
                        destinationRect = new Rect2I(_parallaxArea.Left, flippedY, _parallaxArea.Width, visibleHeight);
                    }
                    else
                    {
                        destinationRect = new Rect2I(_parallaxArea.Left, visibleTop, _parallaxArea.Width, visibleHeight);
                    }

                    canvas.Draw(_texture, destinationRect, clippedSourceRect, Colors.White, 0f, Vector2.Zero, screenFlip, 0f);
                }
            }
        }

    }
}
