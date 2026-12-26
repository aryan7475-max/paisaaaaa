// ---------------------------------------------------------------------------
// PlayerInputHandler.cs
// ---------------------------------------------------------------------------
// Input abstraction layer for the FPS player controller.
//
// Reads from the Unity Input System (or the legacy Input Manager as a
// fallback) and exposes a simple, poll-friendly API. Keeping input reading
// in one place means PlayerController stays free of input plumbing and the
// whole thing is trivial to swap for a new Input Actions asset later.
// ---------------------------------------------------------------------------

using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FirstPersonController
{
    /// <summary>
    /// Polls raw input and exposes it to <see cref="PlayerController"/>.
    /// Add one of these to the player object. It does not move anything.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputHandler : MonoBehaviour
    {
        [Header("Input Source")]
        [Tooltip("Use the new Input System package. Disable if you only have the legacy Input Manager.")]
        [SerializeField] private bool _useNewInputSystem = true;

        [Header("Key Bindings (Legacy fallback)")]
        [SerializeField] private KeyCode _forwardKey = KeyCode.W;
        [SerializeField] private KeyCode _backKey = KeyCode.S;
        [SerializeField] private KeyCode _leftKey = KeyCode.A;
        [SerializeField] private KeyCode _rightKey = KeyCode.D;
        [SerializeField] private KeyCode _jumpKey = KeyCode.Space;
        [SerializeField] private KeyCode _sprintKey = KeyCode.LeftShift;
        [SerializeField] private KeyCode _crouchKey = KeyCode.LeftControl;
        [SerializeField] private KeyCode _interactKey = KeyCode.E;
        [SerializeField] private KeyCode _pauseKey = KeyCode.Escape;

        // ---- Public read-only state (written every Update by ReadInput) ----
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }

        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool CrouchToggled { get; private set; }

        public bool InteractPressed { get; private set; }
        public bool PausePressed { get; private set; }

        /// <summary>
        /// When false, all input is zeroed (used while the pause menu is open
        /// and the cursor is unlocked).
        /// </summary>
        public bool InputEnabled { get; set; } = true;

        /// <summary>Has the player ever pressed pause this frame?</summary>
        public bool ConsumePausePressed()
        {
            bool p = PausePressed;
            PausePressed = false;
            return p;
        }

        /// <summary>Has the player pressed interact this frame?</summary>
        public bool ConsumeInteractPressed()
        {
            bool i = InteractPressed;
            InteractPressed = false;
            return i;
        }

        private void Update()
        {
            if (!InputEnabled)
            {
                ZeroOut();
                return;
            }

            ReadInput();
        }

        private void ReadInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (_useNewInputSystem)
            {
                ReadNewInput();
                return;
            }
#endif
            ReadLegacyInput();
        }

        private void ReadLegacyInput()
        {
            float x = 0f, y = 0f;
            if (Input.GetKey(_rightKey)) x += 1f;
            if (Input.GetKey(_leftKey)) x -= 1f;
            if (Input.GetKey(_forwardKey)) y += 1f;
            if (Input.GetKey(_backKey)) y -= 1f;

            MoveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
            LookInput = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));

            JumpPressed = Input.GetKeyDown(_jumpKey);
            JumpHeld = Input.GetKey(_jumpKey);
            SprintHeld = Input.GetKey(_sprintKey);
            CrouchHeld = Input.GetKey(_crouchKey);
            CrouchToggled = Input.GetKeyDown(_crouchKey);
            InteractPressed = Input.GetKeyDown(_interactKey);
            PausePressed = Input.GetKeyDown(_pauseKey);
        }

#if ENABLE_INPUT_SYSTEM
        private void ReadNewInput()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;

            Vector2 move = Vector2.zero;
            Vector2 look = Vector2.zero;

            if (kb != null)
            {
                if (kb.wKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed) move.y -= 1f;
                if (kb.dKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed) move.x -= 1f;

                JumpPressed = kb.spaceKey.wasPressedThisFrame;
                JumpHeld = kb.spaceKey.isPressed;
                SprintHeld = kb.leftShiftKey.isPressed;
                CrouchHeld = kb.leftCtrlKey.isPressed;
                CrouchToggled = kb.leftCtrlKey.wasPressedThisFrame;
                InteractPressed = kb.eKey.wasPressedThisFrame;
                PausePressed = kb.escapeKey.wasPressedThisFrame;
            }

            if (mouse != null)
            {
                look = mouse.delta.ReadValue() * 0.01f;
            }

            MoveInput = Vector2.ClampMagnitude(move, 1f);
            LookInput = look;
        }
#endif

        private void ZeroOut()
        {
            MoveInput = Vector2.zero;
            LookInput = Vector2.zero;
            JumpPressed = false;
            JumpHeld = false;
            SprintHeld = false;
            CrouchHeld = false;
            CrouchToggled = false;
            InteractPressed = false;
        }

        private void OnDisable()
        {
            ZeroOut();
        }
    }
}