using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Linq;

[Serializable]
public class HouseFloorData
{
    public HouseFloor floor;
    public GameObject floorRoot;
    [ReadOnly] public List<HouseSlot> slots = new();

    public bool IsUnlocked =>
        slots.All(s => s.State != HouseSlotState.Locked);

    public void RefreshActive()
    {
        floorRoot.SetActive(IsUnlocked);
    }

    public void UnlockAllSlots()
    {
        foreach (var slot in slots)
        {
            slot.Unlock();
        }

        RefreshActive();
    }
}
