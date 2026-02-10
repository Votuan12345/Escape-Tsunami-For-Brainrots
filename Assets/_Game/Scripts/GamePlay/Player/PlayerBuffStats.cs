using UnityEngine;

public class PlayerBuffStats
{
    public float MoveSpeedMultiplier { get; private set; }
    public float MoneyMultiplier { get; private set; }

    public PlayerBuffStats()
    {
        MoveSpeedMultiplier = 0f;
        MoneyMultiplier = 0f;
    }
    
    public void AddMoveSpeed(float value)
    {
        MoveSpeedMultiplier += (float)value / 100f;
    }

    public void RemoveMoveSpeed(float value)
    {
        MoveSpeedMultiplier = Mathf.Max(0f, MoveSpeedMultiplier - (float)value / 100f);
    }

    public void AddMoney(float value)
    {
        MoneyMultiplier += (float)value / 100f;
    }

    public void RemoveMoney(float value)
    {
        MoneyMultiplier = Mathf.Max(0f, MoneyMultiplier - (float)value / 100f);
    }
}
