namespace BulletHellGame.Presentation.UI.Menu
{
    public interface IMenuOptionStyle
    {
        void Draw(Canvas canvas, string text, int index, Vector2 position, int selectedIndex);
    }

}
