public class SpeedLevelSystem
{
    private readonly float baseSpeed;
    private readonly float factor;

    public int Level { get; private set; }

    public SpeedLevelSystem(int level, float baseSpeed, float factor = 0.15f)
    {
        this.Level = level;
        this.baseSpeed = baseSpeed;
        this.factor = factor;
    }

    public void LevelUp(int level = 1)
    {
        Level += level;
    }

    public float GetSpeed()
    {
        return baseSpeed * (1f + UnityEngine.Mathf.Log(Level + 1) * factor);
    }
}