using UnityEngine;

public class PlayerBuffStats
{
    public float MoveSpeedMultiplier { get; private set; } = 1f;
    public float MoneyMultiplier { get; private set; } = 1f;

    public void AddMoveSpeed(float value)
    {
        MoveSpeedMultiplier += value;
    }

    public void RemoveMoveSpeed(float value)
    {
        MoveSpeedMultiplier = Mathf.Max(1f, MoveSpeedMultiplier - value);
    }

    public void AddMoney(float value)
    {
        MoneyMultiplier += (float)value / 100f;
    }

    public void RemoveMoney(float value)
    {
        MoneyMultiplier = Mathf.Max(1f, MoneyMultiplier - (float)value / 100f);
    }
}
