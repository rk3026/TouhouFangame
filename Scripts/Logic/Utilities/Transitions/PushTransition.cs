public class PushTransition() : Transition()
{
    public override void Draw(Canvas canvas)
    {
        int mid = (int)(oldScene.Width * percentage);
        Vector2 oldPos = new(mid - oldScene.Width, 0);
        Vector2 newPos = new(mid, 0);

        canvas.Draw(oldScene, oldPos, Colors.White);
        canvas.Draw(newScene, newPos, Colors.White);
    }
}
