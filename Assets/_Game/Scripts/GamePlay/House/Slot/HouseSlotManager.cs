using Game.Player;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HouseSlotManager : MonoBehaviour
{
    [SerializeField] private List<HouseSlot> slots = new();
    [SerializeField] private List<HouseFloorData> floors = new();
    [SerializeField] private UnlockAdsTrigger unlockAdsTrigger;

    public HouseController House { get; private set; }

    private readonly List<BrainrotController> pendingBrainrots = new();
    private readonly HashSet<BrainrotController> pendingLookup = new();
    private Dictionary<HouseFloor, HouseFloorData> floorMap;
    private IHouseOwnerActor pendingActor = null;

    private int indexFloorLock = 0;
    
    public void Init(HouseController house, Dictionary<string, BrainrotSlotData> slotDatas,
        IReadOnlyList<HouseSlotConfig> slotConfigs)
    {
        this.House = house;
        floorMap = floors.ToDictionary(f => f.floor);
        unlockAdsTrigger?.Init(this);

        foreach (var floor in floors)
            floor.slots.Clear();

        for (int i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            var id = slotConfigs[i].slotId;

            slot.Init(i, House, slotDatas[id]);
            slot.OnBrainrotRemoved += HandleSlotAvailable;

            floorMap[slot.Floor].slots.Add(slot);
        }

        RefreshFloors();
        UpdateAdsTrigger();
    }

    [Button("Find House Slots")]
    public void FindHouseSlot()
    {
        slots.Clear();

        slots.AddRange(GetComponentsInChildren<HouseSlot>(true));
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
            if (!actor.IsPlayerHome) return;

            pendingBrainrots.Add(brainrot);
            pendingLookup.Add(brainrot);
            pendingActor = actor;
            return;
        }

        actor.OnBrainrotPlacedInHouse();
        slot.PlaceBrainrot(brainrot);
    }

    public void CancelPending(BrainrotController brainrot)
    {
        if (!pendingLookup.Contains(brainrot)) return;

        pendingBrainrots.Remove(brainrot);
        pendingLookup.Remove(brainrot);

        if (pendingBrainrots.Count == 0)
            pendingActor = null;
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
        if (slot is null)
            return;

        var brainrot = pendingBrainrots[0];
        pendingBrainrots.RemoveAt(0);
        pendingLookup.Remove(brainrot);

        if (pendingActor != null)
        {
            pendingActor.OnBrainrotPlacedInHouse();
            pendingActor = null;
        }

        slot.PlaceBrainrot(brainrot);
    }

    private HouseSlot FindReturnSlot(BrainrotController brainrot)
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
        return slots.Any(s => s is not null && s.CanPlaceBrainrot());
    }

    public HouseSlot GetSlotSell()
    {
        return slots.Find(s => s && s.CurrentBrainrot && s.IsOccupied);
    }

    #endregion


    private void RefreshFloors()
    {
        foreach (var floor in floors)
        {
            floor.RefreshActive();
        }
    }

    public void UnlockNextFloor()
    {
        var lockedFloor = floors
            .OrderBy(f => f.floor)
            .FirstOrDefault(f => !f.IsUnlocked);

        if (lockedFloor == null)
        {
            unlockAdsTrigger?.gameObject.SetActive(false);
            return;
        }

        lockedFloor.UnlockAllSlots();
        UpdateAdsTrigger();
    }

    private void UpdateAdsTrigger()
    {
        if(unlockAdsTrigger == null) return;

        unlockAdsTrigger.gameObject.SetActive(
            floors.Any(f => !f.IsUnlocked)
        );
    }

}