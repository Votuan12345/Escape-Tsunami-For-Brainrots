using Game.Player;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HouseSlotManager : MonoBehaviour
{
    [SerializeField] private List<HouseSlot> slots = new();
    [SerializeField] private List<GameObject> floors = new();
    [SerializeField] private UnlockAdsTrigger unlockAdsTrigger;
    
    public HouseController House { get; private set; }

    private readonly Queue<BrainrotController> pendingBrainrots = new();
    private readonly HashSet<BrainrotController> pendingLookup = new();
    private IHouseOwnerActor pendingActor = null;
    
    private int indexFloorLock = 0;
    
    public void Init(HouseController house, Dictionary<string, BrainrotSlotData> slotDatas,
        IReadOnlyList<HouseSlotConfig> slotConfigs)
    {
        this.House = house;
        var list = House.HouseData;
        
        for (var i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            if (slot == null) continue;

            var id = slotConfigs[i].slotId;

            slot.Init(i, this.House, slotDatas[id]);
            //slot.OnUnlocked += HandleSlotAvailable;
            slot.OnBrainrotRemoved += HandleSlotAvailable;

            var state = slotDatas[id].State;
            EnableFloors(i, state, ref indexFloorLock);
        }

        if (unlockAdsTrigger != null)
        {
            unlockAdsTrigger.Init(this, indexFloorLock > 0);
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
        if (slot is null)
            return;

        var brainrot = pendingBrainrots.Dequeue();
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

    public void UnlockSlots()
    {
        if(unlockAdsTrigger == null) return;
        if (indexFloorLock is 0 or > 3)
        {
            unlockAdsTrigger.gameObject.SetActive(false);
            return;
        }
        
        // floor: 10 slots
        switch (indexFloorLock)
        {
            case 1:
                floors[0].SetActive(true);
                indexFloorLock++;
                for(int i = 0; i < 10; i++)
                {
                    if(i >= slots.Count) break;
                    slots[i].Unlock();
                }
                break;
            case 2:
                floors[1].SetActive(true);
                indexFloorLock++;
                for(int i = 10; i < 20; i++)
                {
                    if(i >= slots.Count) break;
                    slots[i].Unlock();
                }
                break;
            case 3:
                floors[2].SetActive(true);
                indexFloorLock++;
                for(int i = 20; i < 30; i++)
                {
                    if(i >= slots.Count) break;
                    slots[i].Unlock();
                }
                break;
        }
        
        if(indexFloorLock > 3) unlockAdsTrigger.gameObject.SetActive(false);
    }
    
    private void EnableFloors(int i, HouseSlotState state, ref int indexLock)
    {
        if (state != HouseSlotState.Locked)
        {
            switch (i)
            {
                case 0:
                    floors[0].SetActive(true);
                    break;
                case 10:
                    floors[1].SetActive(true);
                    break;
                case 20:
                    floors[2].SetActive(true);
                    break;
            }
        }
        else
        {
            switch (i)
            {
                case 0:
                    floors[0].SetActive(false);
                    if(indexLock == 0) indexLock = 1;
                    break;
                case 10:
                    floors[1].SetActive(false);
                    if(indexLock == 0) indexLock = 2;
                    break;
                case 20:
                    floors[2].SetActive(false);
                    if(indexLock == 0) indexLock = 3;
                    break;
            }
        }
    }
}