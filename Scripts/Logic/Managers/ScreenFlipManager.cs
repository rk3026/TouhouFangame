namespace BulletHellGame.Logic.Managers
{
    public class ScreenFlipManager
    {
        private SpriteFlip _currentFlip = SpriteFlip.None;
        private SpriteFlip _targetFlip = SpriteFlip.None;

        private Rect2I _playableArea;

        private Vector2 _currentScale = Vector2.One; // Default scale is normal (1, 1)
        private Vector2 _targetScale = Vector2.One;  // Target scale for flipping
        private float _scaleSpeed = 5f; // Speed at which to scale (adjust as needed)

        private float _currentRotation = 0f; // Current rotation in radians (0 or PI)
        private float _targetRotation = 0f; // Target rotation (0 or PI)
        private float _rotationSpeed = Mathf.Pi / 0.5f; // Speed for rotation (rotate 180 degrees in 0.5s)

        private bool _isFlipping = false;

        public ScreenFlipManager(Rect2I playableArea)
        {
            _playableArea = playableArea;
        }

        public SpriteFlip CurrentFlip => _currentFlip;

        public bool IsFlipping => _isFlipping; // If you ever want to know

        public void FlipAcrossHorizontal()
        {
            _targetFlip ^= SpriteFlip.FlipVertically;
            _targetScale.Y = -_targetScale.Y;
            _isFlipping = true;
        }

        public void FlipAcrossVertical()
        {
            _targetFlip ^= SpriteFlip.FlipHorizontally;
            _targetScale.X = -_targetScale.X;
            _isFlipping = true;
        }

        public void Rotate180()
        {
            // Toggle rotation flip (180 degrees)
            _targetRotation += Mathf.Pi; // Add 180 degrees (PI radians)
            _isFlipping = true;
        }

        public void Update(EntityManager entityManager, double elapsed)
        {
            if (_isFlipping)
            {
                // Animate scale
                float delta = (float)elapsed;
                Vector2 scaleStep = new Vector2(
                    Math.Sign(_targetScale.X - _currentScale.X) * _scaleSpeed * delta,
                    Math.Sign(_targetScale.Y - _currentScale.Y) * _scaleSpeed * delta
                );

                // Incrementally adjust the scale
                if (_currentScale.X != _targetScale.X)
                {
                    _currentScale.X = Mathf.Clamp(_currentScale.X + scaleStep.X, -1f, 1f);
                }

                if (_currentScale.Y != _targetScale.Y)
                {
                    _currentScale.Y = Mathf.Clamp(_currentScale.Y + scaleStep.Y, -1f, 1f);
                }

                // Animate rotation
                float rotationStep = _rotationSpeed * delta;
                if (_currentRotation < _targetRotation)
                {
                    _currentRotation = Math.Min(_currentRotation + rotationStep, _targetRotation);
                }
                else
                {
                    _currentRotation = Math.Max(_currentRotation - rotationStep, _targetRotation);
                }

                // If the scale and rotation have reached their targets, stop flipping
                if (Math.Abs(_currentScale.X - _targetScale.X) < 0.01f &&
                    Math.Abs(_currentScale.Y - _targetScale.Y) < 0.01f &&
                    Math.Abs(_currentRotation - _targetRotation) < 0.01f)
                {
                    _currentScale = _targetScale;
                    _currentRotation = _targetRotation;
                    _isFlipping = false;
                    _currentFlip = _targetFlip;
                }
            }
        }

        public void Draw(Canvas canvas, Action drawSystems, Action<Canvas> drawBackground)
        {
            Vector2 center = new Vector2(_playableArea.X + _playableArea.Width / 2f, _playableArea.Y + _playableArea.Height / 2f);

            canvas.End(); // Ensure you're not drawing anything yet

            // Apply scaling and rotation for screen flip, around the playable area's center
            canvas.Begin(
                new Transform2D(0f, center) *
                Transform2D.Identity.Scaled(_currentScale) *  // Apply scaling for flip
                new Transform2D(_currentRotation, Vector2.Zero) *  // Apply rotation
                new Transform2D(0f, -center)
            );

            // Draw the background with the same transformation
            drawBackground(canvas);

            // Now draw all systems with the flipped sprite batch context
            drawSystems();

            canvas.End(); // End after custom drawing

            // Start drawing normally for the next pass
            canvas.Begin();
        }
    }
}
