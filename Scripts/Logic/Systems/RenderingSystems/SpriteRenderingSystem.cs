using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Components;
using BulletHellGame.Logic.Entities;
using BulletHellGame.Logic.Managers;

namespace BulletHellGame.Logic.Systems.RenderingSystems
{
    public class SpriteRenderingSystem : IRenderingSystem
    {
        public int DrawPriority => 1;

        private readonly Texture2D whitePixel;
        public SpriteRenderingSystem() {
            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);
        }
        public void Draw(EntityManager entityManager, Canvas canvas)
        {
            foreach (Entity entity in entityManager.GetEntitiesWithComponents(typeof(SpriteComponent)))
            {
                if (entity.TryGetComponent<SpriteComponent>(out var sc) &&
                    entity.TryGetComponent<PositionComponent>(out var pc) &&
                    entity.TryGetComponent<VelocityComponent>(out var vc))
                {
                    SpriteData spriteData = sc.SpriteData;

                    // Switch animations based on movement
                    if (Math.Abs(vc.Velocity.X) > 1f)
                    {
                        sc.SwitchAnimation("MoveLeft", false);

                        if (vc.Velocity.X > 0)
                            sc.SpriteEffect = SpriteFlip.FlipHorizontally;
                        else if (vc.Velocity.X < 0)
                            sc.SpriteEffect = SpriteFlip.None;
                    }
                    else
                    {
                        sc.SwitchAnimation("Idle");
                    }


                    Vector2 spritePosition = new Vector2(pc.Position.X, pc.Position.Y);

                    canvas.Draw(
                        spriteData.Texture,
                        spritePosition,
                        sc.CurrentFrame,
                        sc.Color,
                        sc.CurrentRotation,
                        spriteData.Origin,
                        sc.Scale,
                        sc.SpriteEffect,
                        0f
                    );
                }
            }
        }
    }
}
