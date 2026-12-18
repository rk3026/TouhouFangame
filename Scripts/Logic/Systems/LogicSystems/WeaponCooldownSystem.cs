//using BulletHellGame.Components;
//using BulletHellGame.Managers;
//using BulletHellGame.Systems;

//public class WeaponCooldownSystem : ILogicSystem
//{
//    public void Update(EntityManager entityManager, double delta)
//    {
//        float deltaTime = (float)delta;

//        foreach (var entity in entityManager.GetEntitiesWithComponents(typeof(ShootingComponent)))
//        {
//            var shooting = entity.GetComponent<ShootingComponent>();

//            // Update cooldowns for each weapon
//            foreach (var weapon in shooting.Weapons)
//            {
//                if (shooting.WeaponCooldowns.ContainsKey(weapon))
//                {
//                    shooting.WeaponCooldowns[weapon] += deltaTime;  // Update cooldown
//                }
//            }
//        }
//    }
//}
