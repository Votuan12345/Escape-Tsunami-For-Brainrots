using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HouseData
{
    [SerializeField, ReadOnly] private string houseId;
    [SerializeField] private List<BrainrotSlotData> slots = new();

    public string HouseId { get => houseId; set => houseId = value; }
    public List<BrainrotSlotData> Slots { get => slots; set => slots = value; }

    public HouseData(string houseId)
    {
        this.houseId = houseId;
    }

    public BrainrotSlotData GetSlot(string slotId)
    {
        return slots.Find(s => s.SlotId == slotId);
    }
}
