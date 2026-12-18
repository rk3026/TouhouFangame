namespace BulletHellGame.Logic.Utilities.ParticleEffects
{
    public class ParticleEffect
    {
        public Vector2 Position { get; set; }
        public float LifeTime { get; set; }
        public bool IsComplete => LifeTime <= 0f;
        private List<Texture2D> _frames;
        private int _currentFrameIndex;
        private float _frameDuration;
        private float _frameTimer;

        public ParticleEffect(Vector2 position, List<Texture2D> frames, float lifeTime, float frameDuration)
        {
            Position = position;
            _frames = frames;
            LifeTime = lifeTime;
            _frameDuration = frameDuration;
            _frameTimer = 0f;
            _currentFrameIndex = 0;
        }

        public virtual void Update(double delta)
        {
            if (IsComplete)
                return;

            LifeTime -= (float)delta;

            if (LifeTime <= 0f)
            {
                LifeTime = 0f;
            }

            // Handle frame update
            _frameTimer += (float)delta;
            if (_frameTimer >= _frameDuration && _currentFrameIndex < _frames.Count - 1)
            {
                _frameTimer = 0f;
                _currentFrameIndex++;
            }
        }

        public virtual void Draw(Canvas canvas)
        {
            if (IsComplete)
                return; // Don't draw if the effect is complete

            canvas.Draw(_frames[_currentFrameIndex], Position, Colors.White);
        }
    }
}
