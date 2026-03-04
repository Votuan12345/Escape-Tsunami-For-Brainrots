using UnityEngine;
using System;

public class BrainrotMoneyAccumulator
{
    private float moneyPerSecond;
    private float currentMoney;

    public event Action OnMoneyChanged;
    public float CurrentMoney => currentMoney;

    public BrainrotMoneyAccumulator(float moneyPerSecond)
    {
        Reset(moneyPerSecond);
    }

    public void Reset(float moneyPerSecond)
    {
        this.moneyPerSecond = moneyPerSecond;
        currentMoney = 0f;
    }

    public void SetCurrentMoney(float money)
    {
        currentMoney = money;
    }

    public void Reset()
    {
        currentMoney = 0f;
    }

    public void Tick(float deltaTime)
    {
        currentMoney += moneyPerSecond * deltaTime;

        OnMoneyChanged?.Invoke();
    }

    public int Claim()
    {
        int amount = Mathf.FloorToInt(currentMoney);
        currentMoney = 0f;
        return amount;
    }
}
