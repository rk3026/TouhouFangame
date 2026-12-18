using BulletHellGame.Logic.Components;
using BulletHellGame.Logic.Managers;

namespace BulletHellGame.Logic.Systems.LogicSystems
{
    public class BounceSystem : ILogicSystem
    {
        public void Update(EntityManager entityManager, double delta)
        {
            foreach (var entity in entityManager.GetEntitiesWithComponents(typeof(BounceComponent)))
            {
                if (entity.TryGetComponent<BounceComponent>(out var bc) &&
                    entity.TryGetComponent<PositionComponent>(out var pc) &&
                    entity.TryGetComponent<VelocityComponent>(out var vc))
                {

                    if (!bc.CanBounce) continue;
                    if (!new Rect2(entityManager.Bounds.Position, entityManager.Bounds.Size).HasPoint(pc.Position))
                    {
                        if (pc.Position.Y < entityManager.Bounds.Top || pc.Position.Y > entityManager.Bounds.Bottom)
                        {
                            vc.Velocity = new Vector2(vc.Velocity.X, -vc.Velocity.Y);
                        }
                        if (pc.Position.X < entityManager.Bounds.Left || pc.Position.X > entityManager.Bounds.Right)
                        {
                            vc.Velocity = new Vector2(-vc.Velocity.X, vc.Velocity.Y);
                        }
                        // Decrease the bounce count:
                        bc.BounceCount--;
                        if (bc.BounceCount <= 0)
                        {
                            entityManager.QueueEntityForRemoval(entity);
                        }
                    }
                }
            }
        }
    }
}