namespace BulletHellGame.Presentation.UI
{
    public class ParallaxBackground
    {
        private List<ParallaxLayer> _layers = new List<ParallaxLayer>();

        public void AddLayer(Texture2D texture, Rect2I sourceRect, Rect2I parallaxArea, float speed)
        {
            _layers.Add(new ParallaxLayer(texture, sourceRect, parallaxArea, speed));
        }

        public void RemoveLayer(int layer)
        {
            _layers.RemoveAt(layer);
        }

        public void ClearLayers()
        {
            _layers.Clear();
        }

        public void Update(double delta, SpriteFlip se = SpriteFlip.None)
        {
            foreach (var layer in _layers)
                layer.Update(delta, se);
        }

        public void Draw(Canvas canvas, SpriteFlip se = SpriteFlip.None)
        {
            foreach (var layer in _layers)
                layer.Draw(canvas, se);
        }
    }
}
