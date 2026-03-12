using Cysharp.Threading.Tasks;
using Game.Camera;
using Game.Input;
using Sirenix.OdinInspector;
using System;
using System.Threading;
using UnityEngine;
using Cysharp.Text;
using UnityEngine.Serialization;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, IHouseOwnerActor, IBrainrotSeller, ICharacterActor, ICharacterId
    {
        #region Field
        [ShowInInspector, ReadOnly] private string _id;

        [Header("References")]
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform checkGround;
        [SerializeField] private Transform checkAutoJump;
        [SerializeField] private CharacterCarryController carryController;
        [SerializeField] private CharacterInteractDetector interactDetector;
        [SerializeField] private CharacterEvents events;
        [SerializeField] private PlayerHitReaction hitReaction;
        [SerializeField] private PlayerAttackController attackController;
        [SerializeField] private PlayerWeaponManager weaponManager;
        [SerializeField] private PetManager petManager;
        [SerializeField] private PlayerFitoutManager fitoutManager;
        [SerializeField] private HouseController myHouse;
        [SerializeField] private GameObject smokeEffect;
        [SerializeField] private GameObject resurrectionEffect;
        
        //[FormerlySerializedAs("_climbDetector")] [SerializeField] private CharacterClimbDetector climbDetector;
        [SerializeField] private Transform deadPoint;
        
        [Header("Movement")]
        public float baseSpeed = 6f;
        public float sprintSpeed = 20f;
        public float rotationSmoothTime = 0.12f;
        public float speedChangeRate = 10f;

        [Header("Jump & Gravity")]
        public float JumpHeight = 2.5f;
        public float Gravity = -13f;
        public float JumpTimeout = 0.1f;
        public float FallTimeout = 0.15f;
        public LayerMask AutoJumpLayers;
        
        [Header("Grounded")]
        public bool Grounded;
        public float GroundedRadius = 0.28f;
        public LayerMask GroundLayers;
        public float castDistance = 0.15f;
        
        [Header("Attack")]
        public float AttackDelay = 0.3f;
        public Transform OriginAttack;

        [Header(("Climb"))] public float ClimbSpeed = 4f;
            
        [Header("Carry Strength")]
        [SerializeField] private float baseStrength = 45f;
        [SerializeField] private float logFactor = 25f;
        [SerializeField] private float linearFactor = 4.5f;
        [SerializeField] private float minMultiplier = 0.3f;
        #endregion

        #region private + public ref
        private CharacterCarryStrength _carryStrength;
        private CharacterController _controller;
        private SpeedLevelSystem _speedLevelSystem;
        
        [ShowInInspector, ReadOnly]
        private float _speed;
        private float _rotationVelocity;

        [ShowInInspector, ReadOnly]
        private float _verticalVelocity;

        private const float TerminalVelocity = -53f;

        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        private float _carryMultiplier = 1f;

        private PlayerIntentResolver _intentResolver;
        private HouseSlot _currentStealSlot;
        private HouseSlot _currentSellSlot;
        private InGameUI _inGameUI;
        private TutorialManager _tutorialManager;

        //public CharacterClimbDetector ClimbDetector => climbDetector;
        public PlayerBuffStats BuffStats { get; private set; }
        public PlayerStateMachine PlayerFsm { get; private set; }
        public PlayerActionController ActionController { get; private set; }
        public PlayerInputHandler Input => input;
        public float VerticalVelocity => _verticalVelocity;
        public CharacterCarryController CarryController => carryController;
        StateMachine ICharacterActor.Fsm => PlayerFsm;
        public CharacterEvents Events => events;
        public CharacterInteractDetector InteractDetector => interactDetector;
        public PlayerHitReaction HitReaction => hitReaction;
        public PlayerWeaponManager WeaponManager => weaponManager;
        public Transform Transform => transform;
        public bool CanAttack { get; set; } = true;
        public string OwnerId => _id;
        public BrainrotController CurrentBrainrot => carryController.CurrentBrainrot;
        CharacterActionController ICharacterActor.ActionController => ActionController;
        public PlayerAttackController AttackController => attackController;
        public PlayerData PlayerData { get; protected set; }
        public int Money { get; protected set; }
        public bool IsSell { get; protected set; } = false;
        public bool IsPlayer { get; set; }
        public ActorZone CurrentActorZone { get; set; }
        public CharacterController CharacterController => _controller;
        public Transform MyHouse => myHouse.transform;
        public GameObject SmokeEffect => smokeEffect;
        public bool IsPlayerHome => true;
        
        #endregion
        
        #region Init
        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            IsPlayer = true;
        }

        private void OnEnable()
        {
            carryController.OnPicked += HandleCarryPicked;
            carryController.OnDropped += HandleCarryDropped;
            carryController.OnPicked += _ => RefreshActionUI(); 
            carryController.OnDropped += _ => RefreshActionUI(); 
        }

        private void OnDisable()
        {
            carryController.OnPicked -= HandleCarryPicked;
            carryController.OnDropped -= HandleCarryDropped;
            carryController.OnPicked -= _ => RefreshActionUI(); 
            carryController.OnDropped -= _ => RefreshActionUI(); 
        }
        
        
        private void Start()
        {
            PlayerData = DataManager.Instance.PlayerData;
            _inGameUI = UIManager.Instance.InGameUI;
            _tutorialManager = GameManager.Instance.TutorialManager;

            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
            Money = PlayerData.Money;

            PlayerFsm = new PlayerStateMachine(this, animator);
            ActionController = new PlayerActionController(this, animator);
            _intentResolver = new PlayerIntentResolver(this, input);
            _carryStrength = new CharacterCarryStrength(PlayerData.StrengthLevel, baseStrength, logFactor, linearFactor, minMultiplier);
            _speedLevelSystem = new SpeedLevelSystem(PlayerData.SpeedLevel, baseSpeed);
            BuffStats = new PlayerBuffStats();

            GameManager.Instance.OnChangeStrengthLevel += ChangeStrengthLevel;
            GameManager.Instance.OnChangeSpeedLevel += ChangeSpeedLevel;
            GameManager.Instance.OnEquipInventory += UpdateEquipInventory;
            GameManager.Instance.OnEquipOutfit += UpdateEquipFitout;
            GameManager.Instance.OnBuffCoin += HandleBuffCoin;

            interactDetector.Init(this);
            events.Init(this);
            carryController.Init(this);
            hitReaction.Init(this);
            attackController.Init(this, OriginAttack);

            weaponManager.Init(this, PlayerData);
            petManager.Init(this, PlayerData);
            fitoutManager.Init(PlayerData);

            PlayerFsm.OnStateChanged += RefreshActionUI;
            interactDetector.OnTargetChanged += RefreshActionUI;

            events.OnHitTaken += HitTaken;
            PlayerFsm.ChangeState(PlayerFsm.IdleState);
            resurrectionEffect.SetActive(false);
        }

        public void SetId(string id)
        {
            this._id = id;
        }

        #endregion
        private void Update()
        {
            //int priceBrainrot = 0;
            //if (_currentSellSlot)
            //{
            //    if (_currentSellSlot.CurrentBrainrot)
            //        priceBrainrot = Mathf.FloorToInt(_currentSellSlot.CurrentBrainrot.Price);
            //}

            //_inGameUI.UpdateUI(CanHold(), CanDrop(), CanSell(), priceBrainrot);

            var intent = _intentResolver.Resolve();
            ActionController.HandleIntent(intent);

            PlayerFsm.OnUpdate();
            ActionController.Tick();

            UpdateGrounded();
        }

        #region ===== PUBLIC API (State sẽ gọi) =====

        public void TickMove(Vector2 moveInput, bool sprint, bool analogMovement)
        {
            MoveInternal(moveInput, sprint, analogMovement);
        }

        public void TickJump(bool jumpPressed)
        {
            HandleJump(jumpPressed);
        }

        public void TickGravity()
        {
            ApplyGravity();
        }
        
        public void TickClimb(Vector3 ladderUp, float inputY)
        {
            var climbMove = ladderUp * (inputY * ClimbSpeed * Time.deltaTime);

            _controller.Move(climbMove);
        }
        
        #endregion

        #region ===== INTERNAL LOGIC =====

        private void UpdateGrounded()
        {
            Grounded = Physics.SphereCast(
                checkGround.position,
                GroundedRadius,
                Vector3.down,
                out var hit,
                castDistance,
                GroundLayers,
                QueryTriggerInteraction.Ignore
            );
        }
        
        public bool CheckAutoJump(out RaycastHit hit)
        {
            return Physics.SphereCast(
                checkAutoJump.position,
                GroundedRadius,
                transform.forward,
                out hit,
                castDistance,
                AutoJumpLayers,
                QueryTriggerInteraction.Ignore);
        }
        
#if UNITY_EDITOR        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(checkGround.position, GroundedRadius);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(checkAutoJump.position, GroundedRadius);
        }
#endif

        private void MoveInternal(Vector2 moveInput, bool sprint, bool analogMovement)
        {
            if (PlayerFsm.CurrentState == PlayerFsm.HitState)
            {
                MoveHitOnly();
                return;
            }

            MoveNormal(moveInput, sprint, analogMovement);
        }

        private void MoveNormal(Vector2 moveInput, bool sprint, bool analogMovement)
        {
            var speed = sprint ? sprintSpeed : _speedLevelSystem.GetSpeed();
            var targetSpeed = (speed + BuffStats.MoveSpeedMultiplier * baseSpeed) * _carryMultiplier;
            
            if (moveInput == Vector2.zero)
                targetSpeed = 0f;

            var currentSpeed = new Vector3(
                _controller.velocity.x,
                0,
                _controller.velocity.z
            ).magnitude;

            var inputMagnitude = analogMovement ? moveInput.magnitude : 1f;
 
            _speed = Mathf.Lerp(
                currentSpeed,
                targetSpeed * inputMagnitude,
                Time.deltaTime * speedChangeRate
            );
            _speed = Mathf.Round(_speed * 1000f) / 1000f;

            var inputDir = new Vector3(moveInput.x, 0, moveInput.y).normalized;

            if (moveInput != Vector2.zero)
            {
                var targetRotation =
                    Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg +
                    cameraController.CurrentYaw;

                var rotation = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetRotation,
                    ref _rotationVelocity,
                    rotationSmoothTime
                );

                transform.rotation = Quaternion.Euler(0, rotation, 0);
            }

            var moveDir = transform.forward;

            _controller.Move(
                moveDir * (_speed * Time.deltaTime) +
                Vector3.up * (_verticalVelocity * Time.deltaTime)
            );
        }

        public void MoveHitOnly()
        {
            var hitMove = hitReaction.ConsumeDisplacement();

            _controller.Move(hitMove);
        }

        private void HandleJump(bool jumpPressed)
        {
            if (!Grounded)
            {
                return;
            }

            _fallTimeoutDelta = FallTimeout;

            if (_verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (jumpPressed && _jumpTimeoutDelta <= 0f)
            {
                _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                _jumpTimeoutDelta = JumpTimeout;
            }

            if (_jumpTimeoutDelta >= 0f)
                _jumpTimeoutDelta -= Time.deltaTime;
        }

        private void ApplyGravity()
        {
            if (!Grounded)
            {
                if (_fallTimeoutDelta >= 0f)
                    _fallTimeoutDelta -= Time.deltaTime;
            }

            if (_verticalVelocity > TerminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

        #endregion

        #region Carry Multiplier

        private void SetCarryMultiplier(float weight)
        {
            _carryMultiplier = _carryStrength.CalculateMultiplier(weight);
        }

        private void ClearCarryMultiplier()
        {
            _carryMultiplier = 1f;
        }
        #endregion

        #region Can Input
        public bool CanHold()
        {
            if (PlayerFsm.CurrentState == PlayerFsm.HitState || PlayerFsm.CurrentState == PlayerFsm.ClimbState)
                return false;
            
            var brainrot = interactDetector.CurrentTarget;
            if (brainrot is null)
                return false;

            if (!brainrot.CanPick())
                return false;

            return !carryController.HasBrainrot;
        }

        public bool CanDrop()
        {
            if (PlayerFsm.CurrentState == PlayerFsm.HitState || PlayerFsm.CurrentState == PlayerFsm.ClimbState)
                return false;

            if (!carryController.HasBrainrot)
                return false;

            var brainrot = carryController.CurrentBrainrot;
            return !brainrot.IsSecured;
        }

        public bool CanSell()
        {
            if (PlayerFsm.CurrentState == PlayerFsm.HitState || PlayerFsm.CurrentState == PlayerFsm.ClimbState)
                return false;

            if (_currentSellSlot is null || IsSell) return false;
            return _currentSellSlot.IsOccupied && _currentSellSlot.CurrentBrainrot is not null;
        }
        #endregion

        public void ResetVerticalVelocity()
        {
            _verticalVelocity = 0f;
        }

        #region Attack
        public void TakeDamage()
        {
            attackController.Anim_OnAttack();
        }

        public void ResetAttack()
        {
            ResetAttackAsync().Forget();
        }

        private async UniTask ResetAttackAsync()
        {
            var token = this.GetCancellationTokenOnDestroy();

            if (CanAttack) return;

            try
            {
                if (ActionController.CurrentAction is PlayerAttackAction attackAction)
                {
                    ActionController.EndCurrent();
                    await UniTask.Delay(TimeSpan.FromSeconds(AttackDelay), cancellationToken: token);

                    CanAttack = true;
                }
            }
            catch (OperationCanceledException) { }
        }
        #endregion

        #region Brainrot drop
        private void SetDropActionWhenHitState()
        {
            if (carryController.HasBrainrot)
            {
                if (!carryController.CurrentBrainrot.IsSecured)
                {
                    ActionController.EndCurrent();
                    ActionController.TryStart(ActionController.dropBrainrotAction);

                    _tutorialManager.OnDropBrainrot();
                }
                else if(hitReaction.IsTsunamiHit) 
                    carryController.CurrentBrainrot.Invalidate(BrainrotInvalidateReason.RemovedByGameRule, false);
            }
            else
            {
                if (ActionController.CurrentAction == ActionController.attackAction)
                {
                    ActionController.EndCurrent();
                }
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void OnBrainrotPlacedInHouse()
        {
            UpdateBrainrotCollected(carryController.CurrentBrainrot.Id);

            ActionController.EndCurrent();
            carryController.CarryInHouse();
            interactDetector.ClearCurrentTarget();

            _tutorialManager.OnBrainrotPlacedToHouse();
        }
        #endregion

        #region Collect
        // ReSharper disable Unity.PerformanceAnalysis
        public void CollectMoney(float amount)
        {
            var finalAmount = amount + amount * BuffStats.MoneyMultiplier;
            var money = Mathf.FloorToInt(finalAmount);

            Money += money;
            GameManager.Instance.UpdateMoney(money);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectMoney);
        }
        
        private static void UpdateBrainrotCollected(string idBrainrot)
        {
            GameManager.Instance.UpdateBrainrotCollected(idBrainrot);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBrainrotCollected);
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private static void UpdatePlayerCup(int amount)
        {
            GameManager.Instance.UpdateCup(amount);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectMoney);
        }

        #endregion

        #region Steal
        public void SetStealTarget(HouseSlot slot)
        {
            _currentStealSlot = slot;
        }

        public void ClearStealTarget()
        {
            _currentStealSlot = null;
        }

        public HouseSlot GetStealTarget()
        {
            return _currentStealSlot;
        }
        #endregion

        #region Hit
        private void HitTaken(HitInfo hit)
        {
            ResetVerticalVelocity();
            CanAttack = true;
            PlayerFsm.ChangeState(PlayerFsm.HitState);
            SetDropActionWhenHitState();
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void EndHit()
        {
            hitReaction.EndHit();
            
            DelayEndHit().Forget();
        }

        private async UniTask DelayEndHit()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));

            if (hitReaction.IsTsunamiHit)
            {
                _controller.enabled = false;
                GameManager.Instance.CameraSwitcher.SetDampingCameraFollow(Vector3.zero);
                transform.position = deadPoint.position;
    
                await UniTask.Yield();
                _controller.enabled = true;
                resurrectionEffect.SetActive(true);
                ResurrectionEffectOff().Forget();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxRebirth);
                
                await UniTask.Yield();
                GameManager.Instance.CameraSwitcher.ResetDampingCameraFollow();
                
                hitReaction.IsTsunamiHit = false;
            }
            
            if (Grounded)
                PlayerFsm.ChangeState(PlayerFsm.IdleState);
            else
                PlayerFsm.ChangeState(PlayerFsm.FallState);
        }
        
        private async UniTask ResurrectionEffectOff()
        {
            var token = this.GetCancellationTokenOnDestroy();

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(2f), cancellationToken: token);
                resurrectionEffect.SetActive(false);
            }
            catch (OperationCanceledException) { }
        }
        
        #endregion

        #region Sell
        public void SetSellSlot(HouseSlot slot)
        {
            _currentSellSlot = slot;
            RefreshActionUI();
        }

        public void ClearSellSlot(HouseSlot slot)
        {
            if (_currentSellSlot == slot)
            {
                _currentSellSlot = null;
                RefreshActionUI(); 
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void TrySell()
        {
            if (_currentSellSlot is null || IsSell)
                return;

            IsSell = true;

            var brainrot = _currentSellSlot.CurrentBrainrot;

            if (BrainrotSellResolver.TrySell(this, _currentSellSlot))
            {
                CollectMoney(brainrot.Price);

                RefreshActionUI();
            }

            ResetSellAsync().Forget();
        }

        private async UniTask ResetSellAsync()
        {
            var token = this.GetCancellationTokenOnDestroy();

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(0.2f), cancellationToken: token);

                IsSell = false;
            }
            catch (OperationCanceledException) { }
        }
        #endregion

        #region listener action
        public void HandleCarryPicked(BrainrotController brainrot)
        {
            SetCarryMultiplier(brainrot.IsBrainrotAds ? 0f : brainrot.Weight);

            if (!carryController.HasBrainrot) return;
            brainrot.Events.OnSecured += HandleBrainrotSecured;
            brainrot.Events.OnInvalidated += HandleBrainrotInvalidated;

            _tutorialManager.OnBrainrotPicked(brainrot);
        }

        public void HandleCarryDropped(BrainrotController brainrot)
        {
            ClearCarryMultiplier();

            brainrot.Events.OnSecured -= HandleBrainrotSecured;
            brainrot.Events.OnInvalidated -= HandleBrainrotInvalidated;

            _tutorialManager.OnDropBrainrot();
        }

        private void HandleBrainrotSecured()
        {
            if (carryController.HasBrainrot)
            {
                UpdatePlayerCup(carryController.CurrentBrainrot.Cup);

                carryController.CurrentBrainrot.Events.OnSecured -= HandleBrainrotSecured;
            }
            
            GameLogger.Log("Check cup collected after secured");
            ClearCarryMultiplier();

            RefreshActionUI();
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private void HandleBrainrotInvalidated(BrainrotController brainrot)
        {
            if (!carryController.HasBrainrot) return;
            if (carryController.CurrentBrainrot != brainrot) return;

            brainrot.Events.OnInvalidated -= HandleBrainrotInvalidated;
            brainrot.Events.OnSecured -= HandleBrainrotSecured;

            ActionController.EndCurrent();
            carryController.Drop();
            interactDetector.ClearCurrentTarget();

            RefreshActionUI();
        }

        private void ChangeStrengthLevel(int strength)
        {
            _carryStrength.UpdateLevel(strength);
        }
        
        private void ChangeSpeedLevel(int speedLevel)
        {
            _speedLevelSystem.UpdateLevel(speedLevel);
        }
        
        private void UpdateEquipInventory(InventoryDataSO dataSo, bool isRequipment)
        {
            switch (dataSo.Type)
            {
                case InventoryType.Weapon:
                    if (isRequipment)
                    {
                        weaponManager.EquipWeapon(dataSo.Id);
                        BuffStats.AddMoney(dataSo.Buff.coinPercent);
                        BuffStats.AddMoveSpeed(dataSo.Buff.speedPercent);
                    }
                    else
                    {
                        weaponManager.UnEquipWeapon(dataSo.Id);
                        BuffStats.RemoveMoney(dataSo.Buff.coinPercent);
                        BuffStats.RemoveMoveSpeed(dataSo.Buff.speedPercent);
                    }
                    break;
                case InventoryType.Pet:
                    if (isRequipment)
                    {
                        petManager.EquipPet(dataSo.Id);
                        BuffStats.AddMoney(dataSo.Buff.coinPercent);
                        BuffStats.AddMoveSpeed(dataSo.Buff.speedPercent);
                    }
                    else
                    {
                        petManager.DisableCurrentPet();
                        BuffStats.RemoveMoney(dataSo.Buff.coinPercent);
                        BuffStats.RemoveMoveSpeed(dataSo.Buff.speedPercent);
                    }
                    break;
                case InventoryType.Vehicle:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void UpdateEquipFitout(string fitoutId)
        {
            fitoutManager.Equip(fitoutId);
        }

        private void HandleBuffCoin(float coinPercent, bool isIncrease)
        {
            if (isIncrease) BuffStats.AddMoney(coinPercent);
            else BuffStats.RemoveMoney(coinPercent);
        }

        private void RefreshActionUI()
        {
            if (_inGameUI == null) return;

            int price = 0;
            if (_currentSellSlot != null && _currentSellSlot.CurrentBrainrot != null)
                price = Mathf.FloorToInt(_currentSellSlot.CurrentBrainrot.Price);

            _inGameUI.UpdateUI(CanHold(), CanDrop(), CanSell(), price);
        }
        #endregion

#if UNITY_EDITOR
        [Button("Check Buffs")]
        private void CheckBuff()
        {
            GameLogger.Log(ZString.Concat("Buff money: ", BuffStats.MoneyMultiplier, " ", "Buff speed: ", BuffStats.MoveSpeedMultiplier));
        }

        [Button("GetState")]
        private void GetState()
        {
            GameLogger.Log(PlayerFsm.CurrentState.ToString());
        }
#endif
    }
}
