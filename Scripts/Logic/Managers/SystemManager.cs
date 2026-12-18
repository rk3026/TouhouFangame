using BulletHellGame.Logic.Systems;
using BulletHellGame.Logic.Systems.RenderingSystems;
using System.Linq;
using System.Reflection;

namespace BulletHellGame.Logic.Managers
{
    public class SystemManager
    {
        private List<ILogicSystem> _logicSystems;
        private List<IRenderingSystem> _renderingSystems;

        public SystemManager()
        {
            _logicSystems = new List<ILogicSystem>();
            _renderingSystems = new List<IRenderingSystem>();

            // Dynamically load logic systems
            LoadSystems<ILogicSystem>("BulletHellGame.Logic.Systems.LogicSystems");

            // Dynamically load rendering systems
            LoadSystems<IRenderingSystem>("BulletHellGame.Logic.Systems.RenderingSystems");
        }

        private void LoadSystems<T>(string namespaceName)
        {
            // Use reflection to load the systems
            var systemTypes = Assembly.GetExecutingAssembly()
                                      .GetTypes()
                                      .Where(t => t.IsClass && !t.IsAbstract && typeof(T).IsAssignableFrom(t))
                                      .Where(t => t.Namespace == namespaceName)
                                      .ToList();

            List<T> tempList = new List<T>();

            foreach (var type in systemTypes)
            {
                if (typeof(T) == typeof(IRenderingSystem))
                {
                    var system = Activator.CreateInstance(type) as IRenderingSystem;
                    if (system != null)
                    {
                        tempList.Add((T)system);
                    }
                }
                else if (typeof(T) == typeof(ILogicSystem))
                {
                    var system = Activator.CreateInstance(type) as ILogicSystem;
                    if (system != null)
                    {
                        tempList.Add((T)system);
                    }
                }
            }

            // Sort rendering systems by drawing priority (lower = draw first)
            if (typeof(T) == typeof(IRenderingSystem))
            {
                _renderingSystems = tempList.Cast<IRenderingSystem>()
                                            .OrderBy(s => s.DrawPriority)
                                            .ToList();
            }
            else
            {
                _logicSystems = tempList.Cast<ILogicSystem>().ToList();
            }
        }


        public void Update(EntityManager entityManager, double delta)
        {
            foreach (var system in _logicSystems)
            {
                system.Update(entityManager, delta);
            }
        }

        public void Draw(EntityManager entityManager, Canvas canvas)
            {
                foreach (var system in _renderingSystems.OrderBy(system => system.DrawPriority))
                {
                    if (system is DebugRenderingSystem && !SettingsManager.Instance.Debugging)
                    {
                        continue;
                    }

                    system.Draw(entityManager, canvas);
                }
            }

        }
}
