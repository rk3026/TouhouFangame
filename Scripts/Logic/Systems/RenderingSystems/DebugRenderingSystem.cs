using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Components;
using BulletHellGame.Logic.Entities;
using BulletHellGame.Logic.Managers;

namespace BulletHellGame.Logic.Systems.RenderingSystems
{
    public class DebugRenderingSystem : IRenderingSystem
    {
        public int DrawPriority => 2;

        private Texture2D _pixel;

        public DebugRenderingSystem()
        {

            // Create a 1x1 pixel texture for drawing outlines
            _pixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);
        }

        public void Draw(EntityManager entityManager, Canvas canvas)
        {
            foreach (Entity entity in entityManager.GetEntitiesWithComponents(typeof(SpriteComponent)))
            {
                if (entity.TryGetComponent<PositionComponent>(out var pc) &&
                    entity.TryGetComponent<HitboxComponent>(out var hbc))
                {
                    // Get the width and height of the hitbox
                    int width = (int)hbc.Hitbox.X;
                    int height = (int)hbc.Hitbox.Y;

                    // Calculate the position (centered on the entity's position)
                    Vector2 position = new Vector2(pc.Position.X - width / 2, pc.Position.Y - height / 2);

                    // Increase the thickness of the outline by changing the width and height of the lines
                    int outlineThickness = 2; // Set the thickness of the outline

                    // Draw the outline (four lines for the edges of the hitbox)
                    canvas.Draw(_pixel, new Rect2I((int)position.X, (int)position.Y, width, outlineThickness), Colors.Red); // Top
                    canvas.Draw(_pixel, new Rect2I((int)position.X, (int)position.Y + height - outlineThickness, width, outlineThickness), Colors.Red); // Bottom
                    canvas.Draw(_pixel, new Rect2I((int)position.X, (int)position.Y, outlineThickness, height), Colors.Red); // Left
                    canvas.Draw(_pixel, new Rect2I((int)position.X + width - outlineThickness, (int)position.Y, outlineThickness, height), Colors.Red); // Right
                }

                // Draw Health Bar
                if (entity.TryGetComponent<HealthComponent>(out var hc) &&
                    entity.TryGetComponent<SpriteComponent>(out var sc))
                {
                    // Health Bar Dimensions
                    int healthBarWidth = sc.CurrentFrame.Width; // Match hitbox width
                    int healthBarHeight = 7; // Fixed height for visibility

                    // Position the health bar just below the entity
                    Vector2 healthBarPosition = new Vector2(pc.Position.X - healthBarWidth / 2,
                                                            pc.Position.Y + sc.CurrentFrame.Height / 2 + 5);

                    // Calculate health percentage
                    float healthPercentage = (float)hc.CurrentHealth / hc.MaxHealth;
                    int filledWidth = (int)(healthBarWidth * healthPercentage);

                    // Background (Empty health bar)
                    canvas.Draw(_pixel, new Rect2I((int)healthBarPosition.X,
                                                           (int)healthBarPosition.Y,
                                                           healthBarWidth,
                                                           healthBarHeight), Colors.Red);

                    // Filled (Current health)
                    canvas.Draw(_pixel, new Rect2I((int)healthBarPosition.X,
                                                           (int)healthBarPosition.Y,
                                                           filledWidth,
                                                           healthBarHeight), Colors.Green);
                }

                // Draw spawners
                if (entity.TryGetComponent<PositionComponent>(out var psc) &&
                    entity.TryGetComponent<ShootingComponent>(out var shc))
                {
                    var spritePosition = pc.Position;
                    var texture = TextureManager.Instance.GetPixelTexture(Colors.LightGoldenrod, 10, 10);

                    Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f); // center of 10x10 = (5,5)

                    canvas.Draw(
                        texture,
                        spritePosition,
                        null, // full texture
                        Colors.White, // or sc.Color if you want custom color
                        0f,          // no rotation
                        origin,      // center it
                        1f,          // normal scale
                        SpriteFlip.None,
                        0f
                    );
                }

            }
        }
    }
}
