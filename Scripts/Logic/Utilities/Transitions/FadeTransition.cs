public class FadeTransition() : Transition()
{
    public override void Draw(Canvas canvas)
    {
        canvas.Draw(oldScene, Vector2.Zero, Colors.White * percentage);
        canvas.Draw(newScene, Vector2.Zero, Colors.White * (1 - percentage));
    }
}
