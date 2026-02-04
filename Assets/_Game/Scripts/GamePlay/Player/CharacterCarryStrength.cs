using UnityEngine;

public class CharacterCarryStrength
{
    public int Level;

    public float BaseStrength;
    public float LogFactor;
    public float LinearFactor;
    public float MinMultiplier;

    public CharacterCarryStrength(int level, float baseStrength, float logFactor, float linearFactor, float minMultiplier)
    {
        Level = level;
        BaseStrength = baseStrength;
        LogFactor = logFactor;
        LinearFactor = linearFactor;
        MinMultiplier = minMultiplier;
    }

    public float CalculateMultiplier(float weight)
    {
        float effective =
            BaseStrength +
            Mathf.Log(Level + 1) * LogFactor +
            Level * LinearFactor;

        float m = 1f - (weight / effective);
        return Mathf.Clamp(m, MinMultiplier, 1f);
    }

    public void UpdateLevel(int level)
    {
        Level = level;
    }
}
