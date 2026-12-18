public abstract class Transition()
{
    protected Texture2D oldScene;
    protected Texture2D newScene;
    protected float duration;
    protected float durationLeft;
    protected float percentage;
    public void Start(Texture2D oldS, Texture2D newS, float length)
    {
        oldScene = oldS;
        newScene = newS;
        duration = length;
        durationLeft = duration;
    }

    public virtual bool Update(double delta)
    {
        // Reduce the remaining duration by the elapsed time
        durationLeft -= (float)delta;

        // Calculate the percentage of completion, clamped between 0 and 1
        percentage = Mathf.Clamp(1 - (durationLeft / duration), 0, 1);

        // Return true when the transition is complete
        return durationLeft <= 0f;
    }

    public abstract void Draw(Canvas canvas);
}
