using Game.Player;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HouseSlotManager : MonoBehaviour
{
    [SerializeField] private List<HouseSlot> slots = new();

    public HouseController House { get; private set; }

    private readonly Queue<BrainrotController> pendingBrainrots = new();
    private readonly HashSet<BrainrotController> pendingLookup = new();
    private IHouseOwnerActor pendingActor = null;

    public void Init(HouseController house, Dictionary<string, BrainrotSlotData> slotDatas, IReadOnlyList<HouseSlotConfig> slotConfigs)
    {
        this.House = house;
        var list = House.HouseData;

        for (int i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            if (slot == null) continue;

            string id = slotConfigs[i].slotId;
            slot.Init(i, this.House, slotDatas[id]);
            slot.OnUnlocked += HandleSlotAvailable;
            slot.OnBrainrotRemoved += HandleSlotAvailable;
        }
    }

    [Button("Find House Slots")]
    public void FindHouseSlot()
    {
        slots.Clear();

        slots.AddRange(GetComponentsInChildren<HouseSlot>());
    }

    #region Auto Place

    /// <summary>
    /// Call when Brainrot is brought inside the house.
    /// </summary>
    public void OnBrainrotEnteredHouse(IHouseOwnerActor actor, BrainrotController brainrot)
    {
        if (brainrot == null || actor == null)
            return;

        if (pendingLookup.Contains(brainrot))
            return;

        var slot = GetNextAvailableSlot();
        if (slot == null)
        {
            pendingBrainrots.Enqueue(brainrot);
            pendingLookup.Add(brainrot);
            pendingActor = actor;
            return;
        }

        actor.OnBrainrotPlacedInHouse();
        slot.PlaceBrainrot(brainrot);
    }

    private void HandleSlotAvailable(HouseSlot slot)
    {
        TryAutoPlacePending();
    }

    private void TryAutoPlacePending()
    {
        if (pendingBrainrots.Count == 0)
            return;

        var slot = GetNextAvailableSlot();
        if (slot == null)
            return;

        var brainrot = pendingBrainrots.Dequeue();
        pendingLookup.Remove(brainrot);

        if(pendingActor != null)
        {
            pendingActor.OnBrainrotPlacedInHouse();
            pendingActor = null;
        }

        slot.PlaceBrainrot(brainrot);
    }

    public HouseSlot FindReturnSlot(BrainrotController brainrot)
    {
        if (brainrot == null)
            return null;

        var lastSlot = brainrot.LastSlot;
        if (lastSlot != null &&
            lastSlot.House == House &&
            lastSlot.CanPlaceBrainrot())
        {
            return lastSlot;
        }

        return slots.FirstOrDefault(s => s.CanPlaceBrainrot());
    }

    public bool TryReturnBrainrot(BrainrotController brainrot)
    {
        var slot = FindReturnSlot(brainrot);
        if (slot == null)
            return false;

        slot.PlaceBrainrot(brainrot);
        brainrot.ReturnToHouse(House);

        return true;
    }

    #endregion

    #region Slot Query

    private HouseSlot GetNextAvailableSlot()
    {
        return slots.FirstOrDefault(s => s.CanPlaceBrainrot());
    }

    public bool HasAvailableSlot()
    {
        return slots.Any(s => s != null && s.CanPlaceBrainrot());
    }

    public HouseSlot GetSlotSell()
    {
        return slots.Find(s => s != null && s.CurrentBrainrot != null && s.IsOccupied);
    }
    #endregion
}
