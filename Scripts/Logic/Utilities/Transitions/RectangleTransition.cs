public class RectangleTransition() : Transition()
{
    public override void Draw(Canvas canvas)
    {
        Rect2I newR = new(newScene.Width / 2, newScene.Height / 2, 2, 2);
        int dx = (int)(newScene.Width * (1 - percentage) / 2), dy = (int)(newScene.Height * (1 - percentage) / 2);
        newR = newR.GrowIndividual(dx, dy, dx, dy);

        canvas.Draw(oldScene, Vector2.Zero, Colors.White);
        canvas.Draw(newScene, newR, newR, Colors.White);
    }
}
