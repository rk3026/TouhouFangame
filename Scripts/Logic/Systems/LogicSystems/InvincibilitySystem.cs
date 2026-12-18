using BulletHellGame.Logic.Components;
using BulletHellGame.Logic.Managers;
using BulletHellGame.Logic.Systems;

namespace BulletHellGame.Logic.Systems.LogicSystems
{
    public class InvincibilitySystem : ILogicSystem
    {
        private const float FlickerInterval = 0.1f;  // Controls flicker GAME_SPEED (in seconds)

        public void Update(EntityManager entityManager, double delta)
        {
            foreach (var entity in entityManager.GetEntitiesWithComponents(typeof(InvincibilityComponent)))
            {
                var invincibility = entity.GetComponent<InvincibilityComponent>();
                invincibility.RemainingTime -= (float)delta;
                invincibility.RemainingTime = Math.Max(0f, invincibility.RemainingTime);

                if (entity.TryGetComponent<SpriteComponent>(out var sprite))
                {
                    if (invincibility.RemainingTime > 0)
                    {
                        // Flicker logic: toggle sprite color based on time
                        float flickerTime = (float)(invincibility.RemainingTime % (2 * FlickerInterval));
                        sprite.Color = flickerTime < FlickerInterval ? Colors.Transparent : Colors.White;
                    }
                    else
                    {
                        // Reset sprite color and remove invincibility
                        sprite.Color = Colors.White;
                    }
                }
            }
        }
    }
}
