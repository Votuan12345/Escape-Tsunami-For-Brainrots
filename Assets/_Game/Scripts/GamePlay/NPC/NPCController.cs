using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using System;
using TMPro;
using UnityEngine;

public class NpcController : MonoBehaviour, ICharacterActor, IHouseOwnerActor, IBrainrotSeller, ICharacterId, INameAssignable
{
    #region ref
    [ShowInInspector, ReadOnly] private string id;

    [Header("References")]
    [SerializeField] private TextMeshPro nameTxt;
    [SerializeField] private NpcCarryController carryController;
    [SerializeField] private Animator animator;
    [SerializeField] public HouseController House;
    [SerializeField] private NpcMovementController movement;
    [SerializeField] private HouseRegistry houseRegistry;
    [SerializeField] private BrainrotSpawnManager spawnManager;
    [SerializeField] private CharacterInteractDetector interactDetector;
    [SerializeField] private CharacterEvents events;
    [SerializeField] private NpcHitReaction hitReaction;
    [SerializeField] private NpcWeaponManager npcWeaponManager;
    [SerializeField] private CharacterAttackController attackController;
    [SerializeField] private WanderPointManager wanderPointManager;
    [SerializeField] private NpcFitoutManager fitoutManager;
    [SerializeField] private Transform deadPoint;

    [Header("Move")] 
    [SerializeField, Range(5f, 10f)] private float minBaseSpeed = 5.5f;
    [SerializeField, Range(6f, 15f)] private  float maxBaseSpeed = 8f;
    [ShowInInspector, ReadOnly] private float baseSpeed = 6f;
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private float reachDistance = 0.5f;

    [Header("Strength")]
    [SerializeField] private float baseStrength = 45f;
    [SerializeField] private float logFactor = 25f;
    [SerializeField] private float linearFactor = 4.5f;
    [SerializeField] private float minMultiplier = 0.3f;

    [Header("Attack")]
    public float AttackDelay = 0.3f;

    [Header("Combat Scanner")]
    [SerializeField] private float scanRadius = 5f;
    [SerializeField] private float scanInterval = 0.2f;
    [SerializeField] private LayerMask targetLayer;
    
    [Header("Delay StartGame")]
    [SerializeField] private float delayStartGame = 1f;
    
    [Header("Check Ground")]
    [SerializeField] private Transform checkGround;
    public float GroundedRadius = 0.28f;
    public LayerMask GroundLayers;
    public float castDistance = 0.15f;
    
    #endregion

    #region private, Ref Public
    private CharacterCarryStrength carryStrength;
    private SpeedLevelSystem speedLevelSystem;
    private float delayTimer = 0f;
    private bool isInit = false;
    public float CarryMultiplier { get; private set; } = 1f;

    public WanderPointManager WanderPointManager => wanderPointManager;

    public NpcStateMachine FSM { get; private set; }
    public NpcActionController ActionController { get; private set; }
    public NpcBrain Brain { get; private set; }
    public NpcBlackboard Blackboard { get; private set; }

    public NpcCarryController CarryController => carryController;
    public BrainrotController CurrentBrainrot => carryController.CurrentBrainrot;
    public Vector3? MoveTarget { get; private set; }
    public bool CanAttack { get; set; } = true;
    public CharacterInteractDetector InteractDetector => interactDetector;
    public CharacterEvents Events => events;
    StateMachine ICharacterActor.Fsm => FSM;
    public NpcMovementController Movement => movement;
    public string OwnerId => id;
    CharacterActionController ICharacterActor.ActionController => ActionController;
    public AttackTrigger AttackTrigger { get; set; }
    public HouseSlot CurrentSellSlot => currentSellSlot;
    public NpcHitReaction HitReaction => hitReaction;
    public CharacterAttackController AttackController => attackController;
    public bool IsPlayer { get; set; }
    CharacterCarryController ICharacterActor.CarryController => CarryController;
    public ActorZone CurrentActorZone { get ; set; }
    public NpcCombatScanner CombatScanner { get; private set; }
    public bool IsPlayerHome => false;
    public Transform Transform => transform;
    
    private HouseSlot currentStealSlot;
    private HouseSlot currentSellSlot;
    private NpcIntentResolver intentResolver;
    private Rigidbody rb;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        IsPlayer = false;
        Blackboard = new NpcBlackboard(this, houseRegistry, spawnManager);
        FSM = new NpcStateMachine(this, animator);
        ActionController = new NpcActionController(this, animator);
        Brain = new NpcBrain(this);
        intentResolver = new NpcIntentResolver(this);
        CombatScanner = new NpcCombatScanner(this, Blackboard, scanRadius, scanInterval, targetLayer);
        attackController.Init(this, transform);
    }

    private void OnEnable()
    {
        carryController.OnPicked += HandleCarryPicked;
        carryController.OnDropped += HandleCarryDropped;
    }

    private void OnDisable()
    {
        carryController.OnPicked -= HandleCarryPicked;
        carryController.OnDropped -= HandleCarryDropped;
    }

    private void Start()
    {
        var playerData = DataManager.Instance.PlayerData;
        
        baseSpeed = UnityEngine.Random.Range(minBaseSpeed, maxBaseSpeed);
        
        interactDetector.Init(this);
        carryController.Init(this);
        hitReaction.Init(this, rb);

        carryStrength = new CharacterCarryStrength(playerData.StrengthLevel, baseStrength, logFactor, linearFactor, minMultiplier);
        speedLevelSystem = new SpeedLevelSystem(1, baseSpeed);
        
        GameManager.Instance.OnChangeStrengthLevel += ChangeStrengthLevel;

        movement.Init(speedLevelSystem.GetSpeed(), reachDistance, rotateSpeed);
        events.Init(this);

        npcWeaponManager.Init(this);
        fitoutManager.Init();

        events.OnHitTaken += HitTaken;

        FSM.ChangeState(FSM.IdleState);
    }

    public void SetId(string id)
    {
        this.id = id;
    }

    public void SetName(string name)
    {
        this.nameTxt.SetText(name);
    }

    #region Listener Action
    public void HandleCarryPicked(BrainrotController brainrot)
    {
        SetCarryMultiplier(brainrot.Weight);

        if (!carryController.HasBrainrot) return;
        brainrot.Events.OnSecured += HandleBrainrotSecured;
        brainrot.Events.OnInvalidated += HandleBrainrotInvalidated;

        GameManager.Instance.TutorialManager.CheckBrainrotNpcPick(brainrot);
    }

    public void HandleCarryDropped(BrainrotController brainrot)
    {
        ClearCarryMultiplier();

        brainrot.Events.OnSecured -= HandleBrainrotSecured;
        brainrot.Events.OnInvalidated -= HandleBrainrotInvalidated;
    }
    
    #endregion

    private void Update()
    {
        if (!isInit)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer >= delayStartGame)
            {
                isInit = true;
            }

            return;
        }

        // Chase
        Blackboard.TickCombat();

        // AI Brain: What do you want to do?
        Brain.Tick();

        // What action does this frame perform?
        var intent = intentResolver.Resolve();
        ActionController.HandleIntent(intent);

        FSM.OnUpdate();
        ActionController.Tick();
    }

    #region Carry Multiplier
    public void SetCarryMultiplier(float weight)
    {
        CarryMultiplier = carryStrength.CalculateMultiplier(weight);
        movement.SetMoveSpeed(speedLevelSystem.GetSpeed() * CarryMultiplier);
    }

    public void ClearCarryMultiplier()
    {
        CarryMultiplier = 1f;
        movement.SetMoveSpeed(speedLevelSystem.GetSpeed());
    }
    #endregion

    public void SetMoveTarget(Vector3 target) => MoveTarget = target;
    public void ClearMoveTarget() => MoveTarget = null;

    public void OnBrainrotPlacedInHouse()
    {
        ActionController.EndCurrent();
        carryController.CarryInHouse();
        interactDetector.ClearCurrentTarget();

        Brain.CompleteGoal();
    }

    public void AbortCurrentGoal()
    {
        ClearMoveTarget();
        Movement.Stop();
        Brain.CompleteGoal();
    }

    public void CollectMoney(float amount)
    {

    }
    

    public void MoveTo(Vector3 target)
    {
        movement.MoveTo(target);
    }

    public void StopMove()
    {
        movement.Stop();
    }

    public bool HasReachedTarget()
    {
        return movement.HasReached();
    }

    #region Attack & Hit
    private void HitTaken(HitInfo hit)
    {
        CanAttack = true;

        FSM.ChangeState(FSM.HitState);
        SetDropActionWhenHitState();
    }

    public void TakeDamage()
    {
        attackController.Anim_OnAttack();
    }

    public void EndHit()
    {
        hitReaction.EndHit();
        DelayEndHit().Forget();
    }

    public async UniTask DelayEndHit()
    {
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: token);

            if (hitReaction.IsTsunamiHit || transform.position.y < 0f)
            {
                transform.position = deadPoint.position;
                hitReaction.IsTsunamiHit = false;
            }
            FSM.ChangeState(FSM.IdleState);
        }
        catch (OperationCanceledException) { }
    }

    public void ResetAttack()
    {
        if (MoveTarget.HasValue)
        {
            FSM.ChangeState(FSM.MoveState);
        }
        else
        {
            FSM.ChangeState(FSM.IdleState);
        }

        ResetAttackAsync().Forget();
    }

    private async UniTask ResetAttackAsync()
    {
        var token = this.GetCancellationTokenOnDestroy();

        if (CanAttack) return;

        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(AttackDelay), cancellationToken: token);
            CanAttack = true;
        }
        catch (OperationCanceledException) { }
    }

    private void SetDropActionWhenHitState()
    {
        if (!carryController.HasBrainrot) return;

        if (!carryController.CurrentBrainrot.IsSecured)
        {
            ActionController.EndCurrent();
            ActionController.TryStart(ActionController.dropBrainrotAction);
        }
        else if(hitReaction.IsTsunamiHit)
            carryController.CurrentBrainrot.Invalidate(BrainrotInvalidateReason.RemovedByGameRule, false);
    }
    #endregion

    private void HandleBrainrotSecured()
    {
        // Self-destructing security event: OnSecured = null;
        ClearCarryMultiplier();
    }

    #region Listening Action
    public void HandleBrainrotInvalidated(BrainrotController brainrot)
    {
        bool isTargetOutside = Blackboard.TargetOutsideBrainrot == brainrot;
        bool isCarried = carryController.HasBrainrot &&
                         carryController.CurrentBrainrot == brainrot;

        if (!isTargetOutside && !isCarried)
            return;

        brainrot.Events.OnInvalidated -= HandleBrainrotInvalidated;
        brainrot.Events.OnSecured -= HandleBrainrotSecured;

        ActionController.EndCurrent();
        interactDetector.ClearCurrentTarget();

        if (carryController.HasBrainrot)
            carryController.Drop();

        if (isTargetOutside)
            AbortCurrentGoal();
    }

    private void ChangeStrengthLevel(int strength)
    {
        carryStrength.UpdateLevel(strength);
    }

    #endregion

    #region Sell
    public void SetSellSlot(HouseSlot slot)
    {
        currentSellSlot = slot;
    }

    public void ClearSellSlot(HouseSlot slot)
    {
        if (currentSellSlot == slot)
            currentSellSlot = null;
    }

    public void TrySell()
    {
        if (currentSellSlot == null)
            return;

        var brainrot = currentSellSlot.CurrentBrainrot;

        BrainrotSellResolver.TrySell(this, currentSellSlot);
    }

    public void TrySellOnTheFloor(HouseSlot slot)
    {
        if(slot == null) return;
        
        BrainrotSellResolver.TrySell(this, slot);
    }
    #endregion

    #region  Ground Check
    public bool CheckGround(out RaycastHit hit)
    {
        return Physics.SphereCast(
            checkGround.position,
            GroundedRadius,
            Vector3.down, out hit,
            castDistance,
            GroundLayers,
            QueryTriggerInteraction.Ignore
        );
    }
    

    #endregion

#if UNITY_EDITOR
    [Button("Action")]
    private void CheckAction()
    {
        GameLogger.Log(ActionController.CurrentAction);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, scanRadius);
        
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(checkGround.position, GroundedRadius);
    }

#endif
}
