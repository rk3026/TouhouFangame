public class CurtainsTransition() : Transition()
{
    public override void Draw(Canvas canvas)
    {
        int amount = (int)(oldScene.Width * percentage / 2);
        Rect2I newR = new(amount, 0, oldScene.Width - 2 * amount, newScene.Height);

        canvas.Draw(oldScene, Vector2.Zero, Colors.White);
        canvas.Draw(newScene, newR, newR, Colors.White);
    }
}
