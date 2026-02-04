using Sirenix.OdinInspector;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HouseController : MonoBehaviour, INameAssignable, ICharacterId
{
    [ShowInInspector, ReadOnly] private string ownerId;
    [SerializeField] private TextMeshPro nameTxt;
    [SerializeField] private HouseSlotManager slotManager;
    [SerializeField] private HouseConfigSO configSO;

    public string HouseId => configSO.houseId;
    public string OwnerId => ownerId;
    public bool IsPlayerHome { get; set; }
    public HouseRegistry HouseRegistry { get; private set; }
    public HouseSlotManager SlotManager => slotManager;
    public HouseData HouseData {  get; private set; }

    public void Init(HouseData houseData, HouseRegistry houseRegistry)
    {
        HouseData = houseData;
        this.HouseRegistry = houseRegistry;

        Dictionary<string, BrainrotSlotData> slots = new();

        foreach(var slot in houseData.Slots)
        {
            if (slots.ContainsKey(slot.SlotId)) continue;

            slots[slot.SlotId] = slot;
        }
        
        slotManager.Init(this, slots, configSO.slots);
    }

    public bool IsOwner(IHouseOwner actor)
    {
        if (actor == null) return false;
        return actor.OwnerId == ownerId;
    }

    public void SetName(string name)
    {
        if (nameTxt == null) return;
        nameTxt.SetText(name);
    }

    public void SetId(string id)
    {
        this.ownerId = id;
    }
}
