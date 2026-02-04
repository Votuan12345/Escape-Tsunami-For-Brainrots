using Sirenix.OdinInspector;
using UnityEngine;
using Lean.Touch;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("Character Input Values")]
        public Vector2 Move;
        public Vector2 Look;
        public bool Jump;
        public bool Sprint;
        public bool Attack;
        public bool HoldBrainrot;
        public bool DropBrainrot;
        public bool Steal;
        public bool Sell;

        [Header("Look Sensitivity")]
        public float LookSensitivity = 0.22f;

        [Header("Movement Settings")]
        public bool AnalogMovement;

        [Header("Mobile UI References")]
        public FloatingJoystick MoveJoystick;

        private Vector2 _swipeLook;
        
        [ShowInInspector]
        private bool IsMobileBuild;
        private LeanFinger _lookFinger;
        private bool _canSwipeLook;

#if ENABLE_INPUT_SYSTEM
        private PlayerInputActions _actions;
#endif

        private void Awake()
        {
            if (Application.isMobilePlatform)
            {
                IsMobileBuild = true;
            }
            else
            {
                IsMobileBuild = false;
            }

#if ENABLE_INPUT_SYSTEM
            if (!IsMobileBuild)
            {
                _actions = new PlayerInputActions();
            }
#endif
        }

        private void OnEnable()
        {
#if ENABLE_INPUT_SYSTEM
            if (!IsMobileBuild)
            {
                _actions.Enable();

                _actions.Player.Move.performed += OnMove;
                _actions.Player.Move.canceled += OnMove;

                _actions.Player.Jump.performed += OnJump;
                _actions.Player.Jump.canceled += OnJump;

                _actions.Player.Sprint.performed += OnSprint;
                _actions.Player.Sprint.canceled += OnSprint;

                _actions.Player.Attack.performed += OnAttack;
                _actions.Player.Attack.canceled += OnAttack;

                _actions.Player.HoldBrainrot.performed += OnHoldBrainrot;
                _actions.Player.HoldBrainrot.canceled += OnHoldBrainrot;

                _actions.Player.DropBrainrot.performed += OnDropBrainrot;
                _actions.Player.DropBrainrot.canceled += OnDropBrainrot;

                _actions.Player.Steal.performed += OnSteal;
                _actions.Player.Steal.canceled += OnSteal;

                _actions.Player.Sell.performed += OnSell;
                _actions.Player.Sell.canceled += OnSell;
            }
#endif

            // LeanTouch for both PC and Mobile
            LeanTouch.OnFingerDown += OnFingerDown;
            LeanTouch.OnFingerUpdate += OnFingerUpdate;
            LeanTouch.OnFingerUp += OnFingerUp;
        }

        private void OnDisable()
        {
#if ENABLE_INPUT_SYSTEM
            if (!IsMobileBuild && _actions != null)
            {
                _actions.Player.Move.performed -= OnMove;
                _actions.Player.Move.canceled -= OnMove;

                _actions.Player.Jump.performed -= OnJump;
                _actions.Player.Jump.canceled -= OnJump;

                _actions.Player.Sprint.performed -= OnSprint;
                _actions.Player.Sprint.canceled -= OnSprint;

                _actions.Player.Attack.performed -= OnAttack;
                _actions.Player.Attack.canceled -= OnAttack;

                _actions.Player.HoldBrainrot.performed -= OnHoldBrainrot;
                _actions.Player.HoldBrainrot.canceled -= OnHoldBrainrot;

                _actions.Player.DropBrainrot.performed -= OnDropBrainrot;
                _actions.Player.DropBrainrot.canceled -= OnDropBrainrot;

                _actions.Player.Steal.performed -= OnSteal;
                _actions.Player.Steal.canceled -= OnSteal;

                _actions.Player.Sell.performed -= OnSell;
                _actions.Player.Sell.canceled -= OnSell;

                _actions.Disable();
            }
#endif

            LeanTouch.OnFingerDown -= OnFingerDown;
            LeanTouch.OnFingerUpdate -= OnFingerUpdate;
            LeanTouch.OnFingerUp -= OnFingerUp;
        }

        private void Update()
        {
            // Mobile: Get move from joystick
            if (IsMobileBuild && MoveJoystick != null)
            {
                Move = MoveJoystick.Direction;
            }
        }

        private void LateUpdate()
        {
            // Reset swipe look every frame (gesture-based)
            _swipeLook = Vector2.zero;

            // reset one-shot inputs
            Attack = false;
            HoldBrainrot = false;
            DropBrainrot = false;
            Steal = false;
            Sell = false;
            Jump = false;
        }

#if ENABLE_INPUT_SYSTEM
        /* ================= PC INPUT CALLBACKS ================= */

        private void OnMove(InputAction.CallbackContext ctx)
        {
            Move = ctx.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext ctx)
        {
            if(ctx.performed)
                Jump = true;
        }

        private void OnSprint(InputAction.CallbackContext ctx)
        {
            Sprint = ctx.ReadValueAsButton();
        }

        private void OnAttack(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
                Attack = true;
        }

        private void OnHoldBrainrot(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
                HoldBrainrot = true;
        }

        private void OnDropBrainrot(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
                DropBrainrot = true;
        }

        private void OnSteal(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
                Steal = true;
        }

        private void OnSell(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
                Sell = true;
        }
#endif

        /* ================= UI BUTTON CLICK ================= */

        public void OnAttackButtonClick()
        {
            Attack = true;
        }

        public void OnDropButtonClick()
        {
            DropBrainrot = true;
        }

        public void OnStealButtonClick()
        {
            Steal = true;
        }

        public void OnSellButtonClick()
        {
            Sell = true;
        }

        public void OnHoldButtonClick()
        {
            HoldBrainrot = true;
        }

        public void OnJumpButtonClick()
        {
            Jump = true;
        }

        /* ================= LEAN TOUCH LOOK ================= */

        private void OnFingerDown(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                _canSwipeLook = false;
                return;
            }

            _canSwipeLook = true;
            _lookFinger = finger;
        }

        private void OnFingerUpdate(LeanFinger finger)
        {
            if (!_canSwipeLook)
                return;

            if (finger != _lookFinger)
                return;

            // Vuốt -> look
            _swipeLook = finger.ScreenDelta * LookSensitivity;
            Look = _swipeLook;
        }

        private void OnFingerUp(LeanFinger finger)
        {
            if (finger != _lookFinger)
                return;

            _canSwipeLook = false;
            _lookFinger = null;

            Look = Vector2.zero;
        }
    }
}