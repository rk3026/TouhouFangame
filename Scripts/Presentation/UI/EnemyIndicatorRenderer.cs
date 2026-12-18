using System.Linq;
using BulletHellGame.Logic.Components;
using BulletHellGame.Logic.Managers;
using BulletHellGame.Logic.Entities;
using BulletHellGame.DataAccess.DataTransferObjects;

namespace BulletHellGame.Presentation.UI
{
    public class EnemyIndicatorRenderer
    {
        private readonly SpriteData _indicatorSprite;
        private readonly Rect2I _indicatorFrame;
        private int _frameCounter;
        private const int FlashInterval = 10; // Adjust for faster/slower flashing
        private const float MinOpacity = 0.5f; // Minimum opacity during flash

        public EnemyIndicatorRenderer()
        {
            _indicatorSprite = TextureManager.Instance.GetSpriteData("EnemyIndicator");
            _indicatorFrame = _indicatorSprite.Animations.First().Value.First();
        }

        public void Draw(EntityManager entityManager, Canvas canvas)
        {
            int screenHeight = Main.ScreenHeight;
            Texture2D texture = _indicatorSprite.Texture;
            Vector2 origin = new Vector2(_indicatorFrame.Width / 2f, _indicatorFrame.Height / 2f);

            _frameCounter = (_frameCounter + 1) % (FlashInterval * 2);
            float opacity = Mathf.Lerp(MinOpacity, 1f, (float)Math.Sin(_frameCounter * Math.PI / FlashInterval) * 0.5f + 0.5f);

            foreach (Entity entity in entityManager.GetEntitiesWithComponents(typeof(IndicatorComponent)))
            {
                if (entity.TryGetComponent<IndicatorComponent>(out var ic) &&
                    entity.TryGetComponent<PositionComponent>(out var pc))
                {
                    // Calculate the indicator's position, centered on X and at the bottom of the screen
                    Vector2 indicatorPosition = new Vector2(pc.Position.X, entityManager.Bounds.Y+entityManager.Bounds.Height + _indicatorFrame.Height / 2f);

                    canvas.Draw(texture, indicatorPosition, _indicatorFrame, Colors.White * opacity, 0f, origin, 1f, SpriteFlip.None, 0f);
                }
            }
        }
    }
}