namespace BulletHellGame.Logic.Components
{
    public class DespawnComponent : IComponent
    {
        public bool DespawnWhenOffScreen { get; set; } = true;
        public Rect2I? CustomBoundary { get; set; } = null;

        public DespawnComponent(bool despawnWhenOffScreen = true, Rect2I? customBoundary = null)
        {
            DespawnWhenOffScreen = despawnWhenOffScreen;
            CustomBoundary = customBoundary;
        }
    }
}
