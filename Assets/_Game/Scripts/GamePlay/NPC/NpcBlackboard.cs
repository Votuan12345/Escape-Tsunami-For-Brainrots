using UnityEngine;

public class NpcBlackboard
{
    private readonly NpcController npc;
    private readonly HouseRegistry houseRegistry;
    private readonly BrainrotSpawnManager spawnManager;
    public NpcBlackboard(NpcController npc, HouseRegistry houseRegistry, BrainrotSpawnManager spawnManager)
    {
        this.npc = npc;
        this.houseRegistry = houseRegistry;
        this.spawnManager = spawnManager;
    }

    // === Targets ===
    public BrainrotController TargetOutsideBrainrot { get; private set; }
    public Vector3? TargetDropOutsidePoint { get; private set; }
    public BrainrotDumpPoint TargetDumpPoint { get; set; }
    public HouseSlot TargetSellSlot {  get; private set; }

    // === Flags ===
    public bool HasBrainrotOutside {  get; private set; }
    public bool HasStealableHouse { get; private set; }
    public bool HasAvailableSlot {  get; private set; }
    public bool ShouldBringHome { get; private set; }
    public bool IsUnderThreat { get; private set; }
    public bool CanSell { get; private set; }

    // === Threat / Chase ===
    public ICharacterActor Thief { get; private set; }
    public bool HasThief => Thief != null;
    public float ChaseTimer { get; private set; }
    public float MaxChaseTime = 8f;
    public Vector3 ChaseOrigin;

    // === Combat / Chase ===
    public ICharacterActor CombatTarget { get; private set; }
    public float CombatTimer { get; private set; }
    public float MaxCombatTime = 10f;

    // Flags Set Target
    public bool HasSetOutsideTarget { get; set; }
    public bool HasSetHomeTarget { get; set; }
    public bool HasSetMapTarget { get; set; }
    public bool HasSetLookTriggerTarget { get; set; }
    public bool HasSetSlotSellTarget {  get; set; }
    public bool HasSetWanderTarget {  get; set; }

    public void Tick()
    {
        ResetMoveFlags();
        ClearTargets();
        ScanWorld();
    }

    private void ScanWorld()
    {
        HasAvailableSlot = npc.House.SlotManager.HasAvailableSlot();

        ScanBrainrotOutside();
        DecideBringHome();
        ScanSellSlot();
    }

    public void ClearTargets()
    {
        TargetOutsideBrainrot = null;
        TargetDropOutsidePoint = null;
        TargetDumpPoint = null;
        TargetSellSlot = null;
    }

    public void ResetMoveFlags()
    {
        HasAvailableSlot = false;
        HasSetOutsideTarget = false;
        HasSetHomeTarget = false;
        HasSetLookTriggerTarget = false;
        HasSetMapTarget = false;
        HasSetSlotSellTarget = false;
        HasSetWanderTarget = false;
    }

    private void ScanBrainrotOutside()
    {
        if (!HasAvailableSlot)
        {
            TargetOutsideBrainrot = null;
            return;
        }

        TargetOutsideBrainrot = spawnManager.GetRandomActive();

        CanOutsideBrainrot();
    }

    private void DecideBringHome()
    {
        ShouldBringHome = true;
    }
    

    private void CanOutsideBrainrot()
    {
        if (TargetOutsideBrainrot != null)
        {
            float rate = UnityEngine.Random.Range(0f, 1f);
            HasBrainrotOutside = rate >= 0.35f ? true : false;
        }

        else HasBrainrotOutside = false;
    }

    private void ScanSellSlot()
    {
        CanSell = false;

        TargetSellSlot = npc.House.SlotManager.GetSlotSell();

        if(TargetSellSlot == null)
        {
            return;
        }

        if (!HasAvailableSlot )
        {
            CanSell = true;
            return;
        }

        float ran = UnityEngine.Random.Range(0f, 1f);

        if(ran >= 0.85f)
        {
            CanSell = true;
        }
    }
    
    #region Combat / chase
    public void TickCombat()
    {
        if (CombatTarget == null)
            return;

        CombatTimer += Time.deltaTime;
    }

    bool IsCombatTargetValid()
    {
        if (CombatTarget == null)
            return false;

        if (CombatTimer > MaxCombatTime)
            return false;

        if (CombatTarget.CurrentActorZone == ActorZone.HouseInterior)
        {
            return false;
        }

        return true;
    }

    public void SetCombatTarget(ICharacterActor target)
    {
        if(target == null) return;

        if (CombatTarget != null) return;

        CombatTarget = target;
        CombatTimer = 0f;
    }

    public void ClearCombatTarget()
    {
        CombatTarget = null;
        CombatTimer = 0f;
    }

    public bool HasValidCombatTarget()
    {
        return CombatTarget != null && IsCombatTargetValid();
    }

    #endregion
}
