using UnityEngine;
using System;
using Sirenix.OdinInspector;

public class HouseSlot : MonoBehaviour
{
    [Header("Config")]
    [SerializeField, ReadOnly] private int index;
    [SerializeField] private bool isAdsSlot;
    [SerializeField] private Transform brainrotPoint;
    [SerializeField] private bool isReverse;
    [SerializeField] private HouseSlotMoneyView moneyView;
    [SerializeField] private Transform sellPos;

    [Header("Runtime")]
    [SerializeField, ReadOnly] private HouseSlotState state = HouseSlotState.Locked;
    [SerializeField, ReadOnly] private string slotId;

    [Header("Floor")]
    [SerializeField] private HouseFloor floor;

    private float commitTimer;
    private float lastCommittedMoney;
    public HouseController House { get; private set; }
    public int Index => index;
    public bool IsAdsSlot => isAdsSlot;
    public HouseSlotState State => state;
    public bool IsUnlocked => state != HouseSlotState.Locked;
    public bool IsEmpty => state == HouseSlotState.Empty;
    public bool IsOccupied => state == HouseSlotState.Occupied;
    public BrainrotSlotData SlotData { get; private set; }
    public float LastCommittedMoney => lastCommittedMoney;
    public bool IsReverse => isReverse;
    public Transform BrainrotPoint => brainrotPoint;
    public HouseFloor Floor => floor;
    public BrainrotController CurrentBrainrot { get; private set; }
    public Vector3 SellPos => sellPos.position;

    // ===== Events =====
    //public event Action<HouseSlot> OnUnlocked;
    public event Action<HouseSlot> OnBrainrotPlaced;
    public event Action<HouseSlot> OnBrainrotRemoved;

    public void Init(int index, HouseController house, BrainrotSlotData slotData)
    {
        this.index = index;
        this.House = house;
        this.SlotData = slotData;

        this.slotId = slotData.SlotId;
        this.state = slotData.State;

        if (!string.IsNullOrEmpty(slotData.BrainrotId))
        {
            CurrentBrainrot = House.HouseRegistry.
                BrainrotSpawnManager.SpawnForSlot(slotData.BrainrotId, this);
        }

        moneyView.Init(this, CurrentBrainrot);

        if (!House.IsPlayerHome || (CurrentBrainrot == null && state != HouseSlotState.Occupied)) this.enabled = false;
    }

    #region Unlock

    public void Unlock()
    {
        if (state != HouseSlotState.Locked)
            return;

        state = HouseSlotState.Empty;
        SlotData.State = state;
    }

    #endregion

    #region Brainrot

    public bool CanPlaceBrainrot()
    {
        return state == HouseSlotState.Empty;
    }

    public void PlaceBrainrot(BrainrotController brainrot)
    {
        if (!CanPlaceBrainrot())
            return;

        if (House.IsPlayerHome && this.enabled == false)
        {
            this.enabled = true;
        }

        CurrentBrainrot = brainrot;
        state = HouseSlotState.Occupied;

        // data
        SlotData.State = HouseSlotState.Occupied;
        SlotData.BrainrotId = CurrentBrainrot.Id;
        SlotData.GeneratedMoney = 0;
        SlotData.LifeTime = brainrot.Lifetime.RemainingTime;

        commitTimer = 0f;
        lastCommittedMoney = 0f;

        brainrot.PlaceBrainrotToHouse(this, brainrotPoint, isReverse, House.IsPlayerHome);

        OnBrainrotPlaced?.Invoke(this);
    }

    public void RemoveBrainrot(BrainrotController brainrot)
    {
        if (state != HouseSlotState.Occupied)
            return;

        CurrentBrainrot = null;
        state = HouseSlotState.Empty;

        // data
        SlotData.State = HouseSlotState.Empty;
        SlotData.BrainrotId = null;
        SlotData.GeneratedMoney = 0;
        SlotData.LifeTime = 0f;

        commitTimer = 0f;
        lastCommittedMoney = 0f;

        OnBrainrotRemoved?.Invoke(this);

        if (House.IsPlayerHome && this.enabled == true)
        {
            this.enabled = false;
        }
    }
    #endregion

    #region Data
    public void CommitMoney()
    {
        if (!IsOccupied || CurrentBrainrot == null || !House.IsPlayerHome)
            return;

        float current = CurrentBrainrot.Money.CurrentMoney;
        float delta = current - lastCommittedMoney;

        if (delta <= 0)
            return;

        int gained = Mathf.FloorToInt(delta);
        if (gained <= 0)
            return;

        SlotData.GeneratedMoney += gained;
        lastCommittedMoney += gained;
    }

    private void Update()
    {
        if (!IsOccupied) return;
        if (!House.IsPlayerHome) return;

        commitTimer += Time.deltaTime;
        if (commitTimer >= 1f)
        {
            CommitMoney();
            commitTimer = 0;
        }
    }

    public int CollectMoney()
    {
        if (!House.IsPlayerHome) return 0;

        CommitMoney();

        int amount = SlotData.GeneratedMoney;

        SlotData.GeneratedMoney = 0;
        lastCommittedMoney = 0;

        return amount;
    }

    #endregion
}
