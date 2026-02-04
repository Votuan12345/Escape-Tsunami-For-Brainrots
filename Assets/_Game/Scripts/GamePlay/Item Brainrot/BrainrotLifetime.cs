public class BrainrotLifetime
{
    public float RemainingTime { get; private set; }
    private bool paused;

    public bool IsExpired => RemainingTime <= 0f;

    public BrainrotLifetime(float startTime)
    {
        RemainingTime = startTime;
        paused = false;
    }

    public void Reset(float startTime)
    {
        RemainingTime = startTime;
        paused = false;
    }

    public void Pause() => paused = true;
    public void Resume() => paused = false;
    
    public void Tick(float deltaTime)
    {
        if (paused || RemainingTime <= 0f) return;
        RemainingTime -= deltaTime;
    }
}
