using Cysharp.Text;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Brainrot/House Config")]
public class HouseConfigSO : ScriptableObject
{
    public string houseId;
    public List<HouseSlotConfig> slots = new();
    public int slotCount = 1;

    [Button("Create Slots")]
    private void CreateSlots()
    {
        slots.Clear();

        for (int i = 0; i < slotCount; i++)
        {
            slots.Add(new HouseSlotConfig($"Slot{i+1}_{houseId}", HouseSlotState.Empty));
        }
    }
}
