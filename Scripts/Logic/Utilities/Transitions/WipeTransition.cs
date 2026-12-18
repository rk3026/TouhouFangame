public class WipeTransition() : Transition()
{
    public override void Draw(Canvas canvas)
    {
        int mid = (int)(oldScene.Width * percentage);
        Rect2I newR = new(mid, 0, newScene.Width, newScene.Height);

        canvas.Draw(oldScene, Vector2.Zero, Colors.White);
        canvas.Draw(newScene, newR, newR, Colors.White);
    }
}
