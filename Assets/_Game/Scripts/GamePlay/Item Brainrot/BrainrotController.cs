using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using UnityEngine;

public class BrainrotController : MonoBehaviour
{
    [Header("Refs")] public BrainrotDataSO BrainrotDataSO;

    [Header("Components")] public BrainrotView View;
    public BrainrotPickup Pickup;
    public BrainrotMapDetector MapDetector;
    public Animator Animator;
    public SkinnedMeshRenderer skinnedMesh;
    public GameObject EffectOb;

    #region Getter, Setter

    public string Id => BrainrotDataSO.Id;
    public int Cup => BrainrotDataSO.Cup;
    public BrainrotMoneyAccumulator Money { get; private set; }
    public BrainrotOwnership Ownership { get; private set; }
    public BrainrotEvents Events { get; private set; }
    public BrainrotStateMachine FSM { get; private set; }
    public BrainrotLifetime Lifetime { get; private set; }
    public BrainrotSlotBinder SlotBinder { get; private set; }
    public BrainrotCarryable Carryable { get; private set; }
    public HouseController OriginHouse { get; private set; }
    public HouseSlot LastSlot { get; private set; }
    public Collider Collider => _collider;
    public float Weight { get; private set; }
    public float Price { get; private set; }
    public bool IsSecured { get; set; } = false;
    public bool IsManagedBySpawner { get; private set; }
    public bool IsAdsFake { get; private set; }
    public bool IsBrainrotAds { get; private set; }

    #endregion

    private Action<BrainrotController> returnToPool;
    private Tween despawnTween;
    private bool isDespawning;
    private Collider _collider;
    private bool isRegistered;
    private Vector3 originalScale;

    private void Awake()
    {
        _collider = GetComponent<Collider>();

        FSM = new BrainrotStateMachine(this, Animator);
        SlotBinder = new BrainrotSlotBinder(this);
        Lifetime = new BrainrotLifetime(BrainrotDataSO.LifeTimeSeconds);
        Money = new BrainrotMoneyAccumulator(0);
        Carryable = new BrainrotCarryable(BrainrotRarity.Common);
        Ownership = new BrainrotOwnership();
        Events = new BrainrotEvents();

        View.Init(this, BrainrotDataSO.DisplayName, BrainrotDataSO.Rarity,
            BrainrotDataSO.Variant, BrainrotDataSO.Weight, BrainrotDataSO.MoneyPerSecond);
        Pickup.Init(this);
        MapDetector.Init(this);

        Weight = BrainrotDataSO.Weight;
        Price = BrainrotDataSO.BasePrice;

        if (skinnedMesh != null)
        {
            skinnedMesh.updateWhenOffscreen = false;
        }

        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        var optimizer = BrainrotRuntimeOptimizer.Instance;
        if (optimizer != null && !isRegistered)
        {
            optimizer.Register(this);
            isRegistered = true;
        }
    }

    void OnDisable()
    {
        var optimizer = BrainrotRuntimeOptimizer.Instance;
        if (optimizer != null && isRegistered)
        {
            optimizer.Unregister(this);
            isRegistered = false;
        }

        despawnTween?.Kill();
        despawnTween = null;
    }

    #region Init

    public void Init(Action<BrainrotController> onReturn)
    {
        isDespawning = false;
        returnToPool = onReturn;

        // reset
        ResetBrainrot();
        SlotBinder.Reset();
        Lifetime.Reset(BrainrotDataSO.LifeTimeSeconds);
        Money.Reset(BrainrotDataSO.MoneyPerSecond);
        Carryable.Reset(BrainrotDataSO.Rarity);
        Ownership.Reset();
        Events.Reset();

        View.ResetView();
        Pickup.ResetPickup(true);
        MapDetector.ResetMapDetector(0);

        FSM.ChangeState(FSM.WorldIdleState, true);
    }

    public void InitForSlot(
        HouseSlot slot,
        BrainrotSlotData slotData,
        Action<BrainrotController> onReturn
    )
    {
        isDespawning = false;
        returnToPool = onReturn;
        IsManagedBySpawner = false;

        IsSecured = true;
        IsAdsFake = false;
        IsBrainrotAds = false;
        
        OriginHouse = slot.House;
        LastSlot = slot;

        Money.Reset(BrainrotDataSO.MoneyPerSecond);
        Money.SetCurrentMoney(slotData.GeneratedMoney);

        Lifetime.Reset(slotData.LifeTime);

        Carryable.Reset(BrainrotDataSO.Rarity);
        Ownership.Reset();
        Events.Reset();

        View.ResetView();
        Pickup.ResetPickup(false);
        MapDetector.ResetMapDetector(1);

        SlotBinder.Attach(
            slot.BrainrotPoint,
            slot.IsReverse,
            slot.House.IsPlayerHome
        );

        FSM.ChangeState(FSM.InHomeState, true);
    }

    public void InitAsAdsFake(Action<BrainrotController> onReturn)
    {
        isDespawning = false;
        returnToPool = onReturn;

        // ===== FLAGS =====
        IsManagedBySpawner = false;
        IsSecured = false;
        IsAdsFake = true;
        IsBrainrotAds = true;
        
        // ===== RESET CORE =====
        despawnTween?.Kill();
        transform.localScale = originalScale != Vector3.zero ? originalScale : Vector3.one;

        OriginHouse = null;
        LastSlot = null;

        // ===== DISABLE SYSTEMS =====
        Lifetime.Reset(BrainrotDataSO.LifeTimeSeconds);
        Money.Reset(BrainrotDataSO.MoneyPerSecond);

        Carryable.Reset(BrainrotDataSO.Rarity);
        Ownership.Reset();
        Pickup.ResetPickup(false);
        MapDetector.ResetMapDetector(1);

        Events.Reset();

        View.ResetView();
        SlotBinder.Reset();

        // ===== FSM =====
        FSM.ChangeState(FSM.AdsFakeState, true);
    }

    #endregion

    //private void Update()
    //{
    //    FSM.OnUpdate();
    //}

    public void ManualUpdate()
    {
        FSM.OnUpdate();
    }

    #region Pick/Drop

    public bool CanPick()
    {
        if (!gameObject.activeSelf) return false;
        if (FSM.CurrentState == FSM.WorldIdleState && !IsSecured) return true;
        if (FSM.CurrentState == FSM.InHomeState) return true;

        return false;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Pick(Transform carrier, Transform attachPoint, bool isPlayer)
    {
        Carryable.Pick(carrier);
        Pickup.AttachTo(attachPoint);
        
        // if (!isPlayer)
        // {
        //     Pickup.ShowEffect(false);
        // }
        
        Pickup.ShowEffect(false);
        
        if (!IsBrainrotAds)
        {
            FSM.ChangeState(FSM.CarriedState);            
        }
        else
        {
            FSM.ChangeState(FSM.AdsCarriedState);     
        }
        
        Events.OnPick?.Invoke(this);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Drop(ICharacterActor actor)
    {
        if (actor == null) return;

        Carryable.Drop();
        Pickup.Detach(actor);

        if (actor.IsPlayer)
        {
            Pickup.ShowEffect(true);
        }
        
        FSM.ChangeState(FSM.DroppedState);
    }

    #endregion

    public void OnEnterMap()
    {
    }

    public void OnExitMap()
    {
        if (FSM.CurrentState is BrainrotCarriedState)
        {
            FSM.ChangeState(FSM.SecuredState);
        }

        Pickup.ShowEffect(false);

        if (!IsManagedBySpawner)
            return;

        IsManagedBySpawner = false;
        Events.OnRemovedFromSpawn?.Invoke(this);
    }

    public void PlaceBrainrotToHouse(HouseSlot slot, Transform brainrotPoint, bool isReverse, bool isPlayerHome)
    {
        IsSecured = true;
        OriginHouse = slot.House;
        LastSlot = slot;
        SlotBinder.Attach(brainrotPoint, isReverse, isPlayerHome);
    }

    public void ReturnToHouse(HouseController house)
    {
        OriginHouse = house;

        Events.OnReturnToHouse?.Invoke(house);
    }

    #region Despawn

    private void ReturnToPool()
    {
        despawnTween = null;
        returnToPool?.Invoke(this);
    }

    public void HandleLifeTimeExpired()
    {
        Invalidate(BrainrotInvalidateReason.LifetimeExpired);
    }

    public void Invalidate(BrainrotInvalidateReason reason, bool isAnimation = true)
    {
        if (isDespawning)
            return;

        isDespawning = true;

        if (IsManagedBySpawner)
        {
            IsManagedBySpawner = false;
            Events.OnRemovedFromSpawn?.Invoke(this);
        }

        Events.OnInvalidated?.Invoke(this);

        // disable effect
        Pickup.ShowEffect(false);

        despawnTween?.Kill();

        if (isAnimation)
        {
            despawnTween = transform
                .DOScale(0.01f, 0.25f)
                .SetEase(Ease.InBack)
                .OnComplete(ReturnToPool);
        }
        else ReturnToPool();
    }

    #endregion

    private void ResetBrainrot()
    {
        IsManagedBySpawner = true;
        IsSecured = false;
        IsAdsFake = false;
        IsBrainrotAds = false;
        
        despawnTween?.Kill();
        transform.localScale = originalScale;

        OriginHouse = null;
        LastSlot = null;
    }

    #region Optimizer

    public void ApplyAnimOptimizeSqr(
        float distSqr,
        float fullDistSqr,
        float partialDistSqr,
        float disableDistSqr)
    {
        if (Animator == null) return;

        // ===== DISABLE =====
        if (distSqr > disableDistSqr)
        {
            if (Animator.cullingMode != AnimatorCullingMode.CullCompletely)
                Animator.cullingMode = AnimatorCullingMode.CullCompletely;

            View.OptimizeView(true);
            OptimizeEffect(true);
            return;
        }

        // ===== PARTIAL / FULL =====
        if (distSqr > partialDistSqr)
        {
            if (Animator.cullingMode != AnimatorCullingMode.CullCompletely)
                Animator.cullingMode = AnimatorCullingMode.CullCompletely;

            View.OptimizeView(true);
            OptimizeEffect(false);
        }
        else if (distSqr > fullDistSqr)
        {
            if (Animator.cullingMode != AnimatorCullingMode.CullUpdateTransforms)
                Animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            View.OptimizeView(true);
            OptimizeEffect(false);

        }
        else
        {
            if (Animator.cullingMode != AnimatorCullingMode.AlwaysAnimate)
                Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            View.OptimizeView(false);
            OptimizeEffect(false);
        }
    }

    private void OptimizeEffect(bool optimize)
    {
        if (EffectOb == null) return;

        if (EffectOb.activeSelf != !optimize)
        {
            EffectOb.SetActive(!optimize);
        }
    }

    public void ForceDisable()
    {
        if (Animator == null) return;

        if (Animator.cullingMode != AnimatorCullingMode.CullCompletely)
            Animator.cullingMode = AnimatorCullingMode.CullCompletely;
    }

    #endregion

    public void Unlock()
    {
        if (!IsAdsFake)
            return;

        IsAdsFake = false;

        if (_collider != null)
        {
            _collider.enabled = true;
        }

        FSM.ChangeState(FSM.WorldIdleState, true);
    }

    [Button("Get state")]
    public void GetState()
    {
        GameLogger.Log(FSM.CurrentState);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    [Button("Find Ref")]
    public void FindRef()
    {
        View = GetComponentInChildren<BrainrotView>();
        Pickup = GetComponentInChildren<BrainrotPickup>();
        Animator = GetComponentInChildren<Animator>();
        MapDetector = GetComponentInChildren<BrainrotMapDetector>();
        skinnedMesh = GetComponentInChildren<SkinnedMeshRenderer>();

        Transform child = transform.Find("vfx_golden");
        if (child != null) EffectOb = child.gameObject;
    }
}

public enum BrainrotInvalidateReason
{
    LifetimeExpired,
    ForcedBySpawner,
    RemovedByGameRule,
    Sold
}