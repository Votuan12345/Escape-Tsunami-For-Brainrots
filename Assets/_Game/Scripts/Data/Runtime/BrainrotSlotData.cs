using Sirenix.OdinInspector;
using System;
using UnityEngine;

[Serializable]
public class BrainrotSlotData
{
    [SerializeField, ReadOnly] private string slotId;
    [SerializeField] private HouseSlotState state;
    [SerializeField] private string brainrotId;          
    [SerializeField] private int generatedMoney;
    [SerializeField] private float lifeTime;

    public string SlotId { get => slotId; set => slotId = value; }
    public HouseSlotState State { get => state; set => state = value; }
    public string BrainrotId { get => brainrotId; set => brainrotId = value; }
    public int GeneratedMoney { get => generatedMoney; set => generatedMoney = value; }
    public float LifeTime { get => lifeTime; set => lifeTime = value; }

    public BrainrotSlotData()
    {
        generatedMoney = 0;
    }

    public BrainrotSlotData(string slotId, HouseSlotState defaultState)
    {
        this.slotId = slotId;
        this.state = defaultState;
        this.generatedMoney = 0;
        this.lifeTime = 0;  
    }

    public BrainrotSlotData(string slotId, HouseSlotState defaultState, int generatedMoney, float lifeTime)
    {
        this.slotId = slotId;
        this.state = defaultState;
        this.generatedMoney = generatedMoney;
        this.lifeTime = lifeTime;
    }

    public void Validate()
    {
        if (state != HouseSlotState.Occupied)
        {
            brainrotId = null;
        }
    }

    public void Clear()
    {
        state = HouseSlotState.Empty;
        brainrotId = null;
        generatedMoney = 0;
        lifeTime = 0;
    }
}
