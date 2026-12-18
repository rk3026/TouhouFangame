using BulletHellGame.Logic.Components;
using BulletHellGame.Logic.Entities;
using BulletHellGame.Logic.Managers;

namespace BulletHellGame.Presentation.UI
{
    public class GameUI
    {
        private GameFont _font;
        private Rect2I _uiArea;
        private EntityManager _entityManager;
        private float _elapsedTime;

        public GameUI(GameFont font, Rect2I uiArea, EntityManager entityManager)
        {
            _font = font;
            _uiArea = uiArea;
            _entityManager = entityManager;
            _elapsedTime = 0f;
        }

        public void Update(double delta)
        {
            _elapsedTime += (float)delta;
        }

        public void Draw(Canvas canvas)
        {
            Vector2 position = new Vector2(_uiArea.Left + 10, _uiArea.Top + 10);

            canvas.DrawString(_font, $"Bullets: {_entityManager.GetEntityCount(EntityType.Bullet)}", position, Colors.White);
            position.Y += 20;
            canvas.DrawString(_font, $"Enemies: {_entityManager.GetEntityCount(EntityType.Enemy)}", position, Colors.White);
            position.Y += 20;
            canvas.DrawString(_font, $"Collectibles: {_entityManager.GetEntityCount(EntityType.Collectible)}", position, Colors.White);
            position.Y += 20;
            canvas.DrawString(_font, $"Players: {_entityManager.GetEntityCount(EntityType.Player)}", position, Colors.White);
            position.Y += 20;

            // Draw elapsed stage time (formatted as MM:SS)
            TimeSpan timeSpan = TimeSpan.FromSeconds(_elapsedTime);
            string timeString = $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
            canvas.DrawString(_font, $"Time: {timeString}", position, Colors.White);
            position.Y += 20;

            // Display Player Stats
            foreach (Entity player in _entityManager.GetEntitiesWithComponents(typeof(PlayerStatsComponent), typeof(BombingComponent)))
            {
                var stats = player.GetComponent<PlayerStatsComponent>();
                var bomb = player.GetComponent<BombingComponent>();
                if (stats != null)
                {
                    canvas.DrawString(_font, $"Score: {stats.Score}", position, Colors.White);
                    position.Y += 20;
                    canvas.DrawString(_font, $"Lives: {stats.Lives}", position, Colors.White);
                    position.Y += 20;
                    canvas.DrawString(_font, $"Bombs: {bomb.BombCount}", position, Colors.White);
                    position.Y += 20;
                    canvas.DrawString(_font, $"Power: {stats.Power}", position, Colors.White);
                    position.Y += 20;
                    canvas.DrawString(_font, $"Power Level: {stats.CurrentPowerLevel}", position, Colors.White);
                    position.Y += 20;
                    canvas.DrawString(_font, $"Cherry Points: {stats.CherryPoints}", position, Colors.White);
                }
            }
        }
    }
}
