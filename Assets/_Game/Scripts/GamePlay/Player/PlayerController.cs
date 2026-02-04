using Cysharp.Threading.Tasks;
using Game.Camera;
using Game.Input;
using Sirenix.OdinInspector;
using System;
using UnityEngine;
using Cysharp.Text;
using UnityEngine.Serialization;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, IHouseOwnerActor, IBrainrotSeller, ICharacterActor, ICharacterId
    {
        #region Field
        [ShowInInspector, ReadOnly] private string id;

        [Header("References")]
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private Animator _animator;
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
        [SerializeField] private CharacterClimbDetector _climbDetector;
        
        [Header("Movement")]
        public float BaseSpeed = 6f;
        public float SprintSpeed = 20f;
        public float RotationSmoothTime = 0.12f;
        public float SpeedChangeRate = 10f;

        [Header("Jump & Gravity")]
        public float JumpHeight = 2.5f;
        public float Gravity = -13f;
        public float JumpTimeout = 0.1f;
        public float FallTimeout = 0.15f;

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
        [SerializeField] private float baseStrength = 40f;
        [SerializeField] private float logFactor = 25f;
        [SerializeField] private float linearFactor = 4.0f;
        [SerializeField] private float minMultiplier = 0.3f;
        #endregion

        #region private + public ref
        private CharacterCarryStrength carryStrength;
        private CharacterController _controller;
        private SpeedLevelSystem speedLevelSystem;
        
        [ShowInInspector, ReadOnly]
        private float _speed;
        private float _rotationVelocity;

        [ShowInInspector, ReadOnly]
        private float _verticalVelocity;
        private float _terminalVelocity = -53f;

        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        private float _carryMultiplier = 1f;

        private PlayerIntentResolver intentResolver;
        private HouseSlot currentStealSlot;
        private HouseSlot currentSellSlot;
        private InGameUI inGameUI;
        private TutorialManager tutorialManager;

        public CharacterClimbDetector ClimbDetector => _climbDetector;
        public PlayerBuffStats BuffStats { get; private set; }
        public PlayerStateMachine PlayerFSM { get; protected set; }
        public PlayerActionController ActionController { get; private set; }
        public PlayerInputHandler Input => input;
        public float VerticalVelocity => _verticalVelocity;
        public CharacterCarryController CarryController => carryController;
        StateMachine ICharacterActor.Fsm => PlayerFSM;
        public CharacterEvents Events => events;
        public CharacterInteractDetector InteractDetector => interactDetector;
        public PlayerHitReaction HitReaction => hitReaction;
        public PlayerWeaponManager WeaponManager => weaponManager;
        public Transform Transform => transform;
        public bool CanAttack { get; set; } = true;
        public string OwnerId => id;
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
        }

        private void OnDisable()
        {
            carryController.OnPicked -= HandleCarryPicked;
            carryController.OnDropped -= HandleCarryDropped;
        }

        private void Start()
        {
            PlayerData = DataManager.Instance.PlayerData;
            inGameUI = UIManager.Instance.InGameUI;
            tutorialManager = GameManager.Instance.TutorialManager;

            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
            Money = PlayerData.Money;

            PlayerFSM = new PlayerStateMachine(this, _animator);
            ActionController = new PlayerActionController(this, _animator);
            intentResolver = new PlayerIntentResolver(this, input);
            carryStrength = new CharacterCarryStrength(PlayerData.StrengthLevel, baseStrength, logFactor, linearFactor, minMultiplier);
            speedLevelSystem = new SpeedLevelSystem(PlayerData.SpeedLevel, BaseSpeed);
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

            events.OnHitTaken += HitTaken;
            PlayerFSM.ChangeState(PlayerFSM.IdleState);
        }

        public void SetId(string id)
        {
            this.id = id;
        }

        #endregion
        private void Update()
        {
            int priceBrainrot = 0;
            if (currentSellSlot != null)
            {
                if (currentSellSlot.CurrentBrainrot != null)
                    priceBrainrot = Mathf.FloorToInt(currentSellSlot.CurrentBrainrot.Price);
            }

            inGameUI.UpdateUI(CanHold(), CanDrop(), CanSell(), priceBrainrot);

            var intent = intentResolver.Resolve();
            ActionController.HandleIntent(intent);

            PlayerFSM.OnUpdate();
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
            Vector3 climbMove = inputY * ladderUp * ClimbSpeed * Time.deltaTime;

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
                out RaycastHit hit,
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
                GroundLayers,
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
            if (PlayerFSM.CurrentState == PlayerFSM.HitState)
            {
                MoveHitOnly();
                return;
            }

            MoveNormal(moveInput, sprint, analogMovement);
        }

        private void MoveNormal(Vector2 moveInput, bool sprint, bool analogMovement)
        {
            float speed = sprint ? SprintSpeed : speedLevelSystem.GetSpeed();
            float targetSpeed = speed * _carryMultiplier * BuffStats.MoveSpeedMultiplier;
            
            if (moveInput == Vector2.zero)
                targetSpeed = 0f;

            float currentSpeed = new Vector3(
                _controller.velocity.x,
                0,
                _controller.velocity.z
            ).magnitude;

            float inputMagnitude = analogMovement ? moveInput.magnitude : 1f;
 
            _speed = Mathf.Lerp(
                currentSpeed,
                targetSpeed * inputMagnitude,
                Time.deltaTime * SpeedChangeRate
            );
            _speed = Mathf.Round(_speed * 1000f) / 1000f;

            Vector3 inputDir = new Vector3(moveInput.x, 0, moveInput.y).normalized;

            if (moveInput != Vector2.zero)
            {
                float targetRotation =
                    Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg +
                    cameraController.CurrentYaw;

                float rotation = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetRotation,
                    ref _rotationVelocity,
                    RotationSmoothTime
                );

                transform.rotation = Quaternion.Euler(0, rotation, 0);
            }

            Vector3 moveDir = transform.forward;

            _controller.Move(
                moveDir * (_speed * Time.deltaTime) +
                Vector3.up * _verticalVelocity * Time.deltaTime
            );
        }

        public void MoveHitOnly()
        {
            Vector3 hitMove = hitReaction.ConsumeDisplacement();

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

            if (_verticalVelocity > _terminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

        #endregion

        #region Carry Multiplier
        public void SetCarryMultiplier(float weight)
        {
            _carryMultiplier = carryStrength.CalculateMultiplier(weight);
        }

        public void ClearCarryMultiplier()
        {
            _carryMultiplier = 1f;
        }
        #endregion

        #region Can Input
        public bool CanHold()
        {
            if (PlayerFSM.CurrentState == PlayerFSM.HitState || PlayerFSM.CurrentState == PlayerFSM.ClimbState)
                return false;
            
            var brainrot = interactDetector.CurrentTarget;
            if (brainrot == null)
                return false;

            if (!brainrot.CanPick())
                return false;

            if (carryController.HasBrainrot)
                return false;

            return true;
        }

        public bool CanDrop()
        {
            if (PlayerFSM.CurrentState == PlayerFSM.HitState || PlayerFSM.CurrentState == PlayerFSM.ClimbState)
                return false;

            if (!carryController.HasBrainrot)
                return false;

            var brainrot = carryController.CurrentBrainrot;
            return !brainrot.IsSecured;
        }

        public bool CanSell()
        {
            if (PlayerFSM.CurrentState == PlayerFSM.HitState || PlayerFSM.CurrentState == PlayerFSM.ClimbState)
                return false;

            if (currentSellSlot != null && !IsSell)
            {
                if (currentSellSlot.IsOccupied && currentSellSlot.CurrentBrainrot != null)
                {
                    return true;
                }
            }

            return false;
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

                    tutorialManager.OnDropBrainrot();
                }
                else carryController.CurrentBrainrot.Invalidate(BrainrotInvalidateReason.RemovedByGameRule, false);
            }
            else
            {
                if (ActionController.CurrentAction == ActionController.attackAction)
                {
                    ActionController.EndCurrent();
                }
            }
        }

        public void OnBrainrotPlacedInHouse()
        {
            UpdateBrainrotCollected(carryController.CurrentBrainrot.Id);

            ActionController.EndCurrent();
            carryController.CarryInHouse();
            interactDetector.ClearCurrentTarget();

            tutorialManager.OnBrainrotPlacedToHouse();
        }
        #endregion

        #region Collect
        public void CollectMoney(float amount)
        {
            float finalAmount = amount * BuffStats.MoneyMultiplier;
            int money = Mathf.FloorToInt(finalAmount);

            Money += money;
            GameManager.Instance.UpdateMoney(money);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectMoney);
        }

        private void UpdateBrainrotCollected(string id)
        {
            GameManager.Instance.UpdateBrainrotCollected(id);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBrainrotCollected);
        }

        private void UpdatePlayerCup(int amount)
        {
            GameManager.Instance.UpdateCup(amount);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectMoney);
        }

        #endregion

        #region Steal
        public void SetStealTarget(HouseSlot slot)
        {
            currentStealSlot = slot;
        }

        public void ClearStealTarget()
        {
            currentStealSlot = null;
        }

        public HouseSlot GetStealTarget()
        {
            return currentStealSlot;
        }
        #endregion

        #region Hit
        private void HitTaken(HitInfo hit)
        {
            ResetVerticalVelocity();
            CanAttack = true;
            PlayerFSM.ChangeState(PlayerFSM.HitState);
            SetDropActionWhenHitState();
        }

        public void EndHit()
        {
            hitReaction.EndHit();

            DelayEndHit().Forget();
        }

        private async UniTask DelayEndHit()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));

            if (Grounded)
                PlayerFSM.ChangeState(PlayerFSM.IdleState);
            else
                PlayerFSM.ChangeState(PlayerFSM.FallState);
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
            if (currentSellSlot == null || IsSell)
                return;

            IsSell = true;

            var brainrot = currentSellSlot.CurrentBrainrot;

            if (BrainrotSellResolver.TrySell(this, currentSellSlot))
            {
                CollectMoney(brainrot.Price);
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
            SetCarryMultiplier(brainrot.Weight);

            if (!carryController.HasBrainrot) return;
            brainrot.Events.OnSecured += HandleBrainrotSecured;
            brainrot.Events.OnInvalidated += HandleBrainrotInvalidated;

            tutorialManager.OnBrainrotPicked(brainrot);
        }

        public void HandleCarryDropped(BrainrotController brainrot)
        {
            ClearCarryMultiplier();

            brainrot.Events.OnSecured -= HandleBrainrotSecured;
            brainrot.Events.OnInvalidated -= HandleBrainrotInvalidated;

            tutorialManager.OnDropBrainrot();
        }

        public void HandleBrainrotSecured()
        {
            if (carryController.HasBrainrot)
            {
                UpdatePlayerCup(carryController.CurrentBrainrot.Cup);
            }

            ClearCarryMultiplier();
        }

        public void HandleBrainrotInvalidated(BrainrotController brainrot)
        {
            if (!carryController.HasBrainrot) return;
            if (carryController.CurrentBrainrot != brainrot) return;

            brainrot.Events.OnInvalidated -= HandleBrainrotInvalidated;
            brainrot.Events.OnSecured -= HandleBrainrotSecured;

            ActionController.EndCurrent();
            carryController.Drop();
            interactDetector.ClearCurrentTarget();

            tutorialManager.OnResetBrainrot(brainrot);
        }

        private void ChangeStrengthLevel(int strength)
        {
            carryStrength.UpdateLevel(strength);
        }
        
        private void ChangeSpeedLevel(int speedLevel)
        {
            speedLevelSystem.LevelUp();
        }
        
        private void UpdateEquipInventory(InventoryDataSO dataSO, bool isRequipment)
        {
            switch (dataSO.Type)
            {
                case InventoryType.Weapon:
                    if (isRequipment)
                    {
                        weaponManager.EquipWeapon(dataSO.Id);
                    }
                    else weaponManager.UnEquipWeapon(dataSO.Id);
                    break;
                case InventoryType.Pet:
                    if (isRequipment)
                    {
                        petManager.EquipPet(dataSO.Id);
                        BuffStats.AddMoney(dataSO.Buff.coinPercent);
                        BuffStats.AddMoveSpeed(dataSO.Buff.speedPercent);
                    }
                    else
                    {
                        petManager.DisableCurrentPet();
                        BuffStats.RemoveMoney(dataSO.Buff.coinPercent);
                        BuffStats.RemoveMoveSpeed(dataSO.Buff.speedPercent);
                    }
                    break;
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

        private void HandleStole(ICharacterActor actor)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBaoDong);
        }
        #endregion

#if UNITY_EDITOR
        [Button("Check Buffs")]
        private void CheckBuff()
        {
            GameLogger.Log(ZString.Concat("Buff money: ", BuffStats.MoneyMultiplier, "\n", "Buff speed:", BuffStats.MoveSpeedMultiplier));
        }

        [Button("GetState")]
        private void GetState()
        {
            GameLogger.Log(PlayerFSM.CurrentState.ToString());
        }
#endif
    }
}
