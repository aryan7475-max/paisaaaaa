// ---------------------------------------------------------------------------
// PlayerController.cs
// ---------------------------------------------------------------------------
// Production-ready FPS character controller with:
//   • CharacterController movement (walk, run, crouch, jump, slide)
//   • Smooth mouse look (sensitivity, inversion, FOV scaling)
//   • Head bob & footstep events
//   • Stamina-backed sprint
//   • Camera shake (landing, damage)
//   • Coyote time + jump buffering
//   • Ledge detection + mantle/climb
//   • Raycast interaction + highlight
//   • Pause / cursor lock handling
//
// Requires:
//   PlayerInputHandler, StaminaSystem, PlayerStats on the same GameObject.
//   A Camera child with PlayerCameraController script (separate file) or
//   this class driving a public Camera field.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

namespace FirstPersonController
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputHandler))]
    [RequireComponent(typeof(StaminaSystem))]
    [RequireComponent(typeof(PlayerStats))]
    public sealed class PlayerController : MonoBehaviour
    {
        // ===================================================================
        // Nested types / constants
        // ===================================================================
        private const float DefaultCoyoteTime = 0.1f;
        private const float DefaultJumpBuffer = 0.1f;
        private const float DefaultStepInterval = 0.45f;
        private const float DefaultSlideSpeed = 10f;
        private const float DefaultSlideTime = 1f;
        private const float MantleHeight = 1.8f;
        private const float MantleReach = 1.5f;

        // ===================================================================
        // Serialized fields — grouped by feature
        // ===================================================================
        [Header("References")]
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private LayerMask _groundMask = 1;
        [SerializeField] private LayerMask _interactMask = 1;
        [SerializeField] private LayerMask _ledgeMask = 1;

        [Header("Movement Speeds")]
        [SerializeField] private float _walkSpeed = 5f;
        [SerializeField] private float _sprintSpeed = 9f;
        [SerializeField] private float _crouchSpeed = 2.5f;
        [SerializeField] private float _airSpeed = 3f;
        [SerializeField] private float _slideSpeed = DefaultSlideSpeed;

        [Header("Jump / Gravity")]
        [SerializeField] private float _jumpHeight = 1.2f;
        [SerializeField] private float _gravity = -25f;
        [SerializeField] private float _terminalVelocity = -40f;
        [SerializeField] private float _coyoteTime = DefaultCoyoteTime;
        [SerializeField] private float _jumpBuffer = DefaultJumpBuffer;
        [SerializeField] private int _maxAirJumps = 0; // 0 = no double jump

        [Header("Crouch / Slide")]
        [SerializeField] private float _crouchHeight = 1f;
        [SerializeField] private float _standHeight = 1.8f;
        [SerializeField] private float _heightTransitionSpeed = 10f;
        [SerializeField] private float _slideDuration = DefaultSlideTime;
        [SerializeField] private float _slideCooldown = 0.5f;

        [Header("Mouse Look")]
        [SerializeField] private float _mouseSensitivity = 2f;
        [SerializeField] private bool _invertY = false;
        [SerializeField] private float _minPitch = -85f;
        [SerializeField] private float _maxPitch = 85f;
        [SerializeField] private float _fovWalk = 60f;
        [SerializeField] private float _fovSprint = 70f;
        [SerializeField] private float _fovTransitionSpeed = 10f;

        [Header("Head Bob")]
        [SerializeField] private bool _useHeadBob = true;
        [SerializeField] private float _bobFrequencyWalk = 8f;
        [SerializeField] private float _bobFrequencySprint = 12f;
        [SerializeField] private float _bobAmplitudeHorizontal = 0.05f;
        [SerializeField] private float _bobAmplitudeVertical = 0.03f;
        [SerializeField] private float _bobSmoothing = 10f;

        [Header("Footsteps")]
        [SerializeField] private float _stepIntervalWalk = DefaultStepInterval;
        [SerializeField] private float _stepIntervalSprint = 0.3f;
        [SerializeField] private float _stepIntervalCrouch = 0.6f;
        [SerializeField] private AudioClip[] _footstepClips;
        [SerializeField] private AudioClip[] _landingClips;

        [Header("Camera Shake")]
        [SerializeField] private float _landingShakeIntensity = 0.4f;
        [SerializeField] private float _landingShakeDuration = 0.2f;
        [SerializeField] private float _damageShakeIntensity = 0.6f;
        [SerializeField] private float _damageShakeDuration = 0.3f;

        [Header("Interaction")]
        [SerializeField] private float _interactDistance = 3f;
        [SerializeField] private float _interactSphereRadius = 0.15f;
        [SerializeField] private Material _highlightMaterial;

        [Header("Pause / Cursor")]
        [SerializeField] private GameObject _pauseMenuUI;

        // ===================================================================
        // Component references (cached in Awake)
        // ===================================================================
        private CharacterController _cc;
        private PlayerInputHandler _input;
        private StaminaSystem _stamina;
        private PlayerStats _stats;

        // ===================================================================
        // Runtime state
        // ===================================================================
        private Vector3 _velocity;
        private Vector3 _moveInput;
        private float _yaw;
        private float _pitch;
        private float _targetFov;

        private bool _isCrouching;
        private bool _isSliding;
        private float _slideTimer;
        private float _slideCooldownTimer;
        private float _crouchTargetHeight;

        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private int _airJumpsUsed;
        private bool _wasGrounded;

        // Head bob
        private Vector3 _cameraLocalPos;
        private float _bobTimer;
        private float _bobSpeed;
        private float _bobAmount;

        // Footsteps
        private float _stepTimer;

        // Camera shake
        private Coroutine _shakeRoutine;
        private Vector3 _shakeOffset;

        // Interaction
        private IInteractable _currentInteractable;
        private Material _originalInteractableMaterial;

        // Pause
        private bool _isPaused;

        // ===================================================================
        // Properties
        // ===================================================================
        public CharacterController Controller => _cc;
        public PlayerInputHandler Input => _input;
        public StaminaSystem Stamina => _stamina;
        public PlayerStats Stats => _stats;
        public Camera PlayerCamera => _playerCamera;
        public bool IsGrounded => _cc.isGrounded;
        public bool IsCrouching => _isCrouching;
        public bool IsSliding => _isSliding;
        public bool IsSprinting => _input.SprintHeld && !_isCrouching && !_isSliding && IsGrounded && _stamina.CanSprint;
        public Vector3 Velocity => _velocity;
        public float CurrentSpeed => new Vector3(_velocity.x, 0, _velocity.z).magnitude;

        // ===================================================================
        // Unity lifecycle
        // ===================================================================
        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputHandler>();
            _stamina = GetComponent<StaminaSystem>();
            _stats = GetComponent<PlayerStats>();

            if (_playerCamera == null) _playerCamera = GetComponentInChildren<Camera>();
            if (_audioSource == null) _audioSource = GetComponent<AudioSource>();

            _cameraLocalPos = _playerCamera.transform.localPosition;
            _yaw = transform.eulerAngles.y;
            _pitch = _playerCamera.transform.localEulerAngles.x;
            if (_pitch > 180f) _pitch -= 360f;

            _targetFov = _fovWalk;
            _crouchTargetHeight = _standHeight;

            _stats.OnDamaged += OnDamaged;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (_pauseMenuUI) _pauseMenuUI.SetActive(false);
        }

        private void OnDestroy()
        {
            _stats.OnDamaged -= OnDamaged;
        }

        private void Update()
        {
            HandlePause();
            if (_isPaused) return;

            HandleMouseLook();
            HandleHeightTransition();
            HandleMovement();
            HandleJumpBufferCoyote();
            HandleSlide();
            HandleInteraction();
            HandleHeadBob();
            HandleFootsteps();
            HandleFOV();
        }

        private void LateUpdate()
        {
            // Apply camera shake offset after look rotation
            if (_shakeOffset != Vector3.zero)
            {
                _playerCamera.transform.localPosition = _cameraLocalPos + _shakeOffset;
            }
        }

        // ===================================================================
        // Pause / cursor
        // ===================================================================
        private void HandlePause()
        {
            if (_input.ConsumePausePressed())
            {
                _isPaused = !_isPaused;
                _input.InputEnabled = !_isPaused;

                if (_pauseMenuUI) _pauseMenuUI.SetActive(_isPaused);

                Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = _isPaused;
            }
        }

        // ===================================================================
        // Mouse look
        // ===================================================================
        private void HandleMouseLook()
        {
            Vector2 look = _input.LookInput * _mouseSensitivity;
            _yaw += look.x;
            _pitch -= _invertY ? -look.y : look.y;
            _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            _playerCamera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        // ===================================================================
        // FOV transition (walk <-> sprint)
        // ===================================================================
        private void HandleFOV()
        {
            float target = IsSprinting ? _fovSprint : _fovWalk;
            if (Mathf.Abs(_targetFov - target) > 0.01f)
            {
                _targetFov = target;
            }
            _playerCamera.fieldOfView = Mathf.Lerp(_playerCamera.fieldOfView, _targetFov, _fovTransitionSpeed * Time.deltaTime);
        }

        // ===================================================================
        // Height transition (crouch / stand)
        // ===================================================================
        private void HandleHeightTransition()
        {
            float targetHeight = _isCrouching ? _crouchHeight : _standHeight;
            _crouchTargetHeight = Mathf.Lerp(_crouchTargetHeight, targetHeight, _heightTransitionSpeed * Time.deltaTime);

            float delta = _crouchTargetHeight - _cc.height;
            _cc.height = _crouchTargetHeight;
            _cc.center = new Vector3(0f, _cc.height * 0.5f, 0f);

            // Move camera with capsule
            _cameraLocalPos.y = _cc.center.y + _cc.height * 0.5f - 0.1f; // small offset for eye level
        }

        // ===================================================================
        // Movement (walk, sprint, crouch, slide, air control)
        // ===================================================================
        private void HandleMovement()
        {
            Vector2 input = _input.MoveInput;
            _moveInput = new Vector3(input.x, 0f, input.y);
            _moveInput = transform.TransformDirection(_moveInput);
            _moveInput = Vector3.ClampMagnitude(_moveInput, 1f);

            float targetSpeed = GetTargetSpeed();
            Vector3 targetVelocity = _moveInput * targetSpeed;

            if (IsGrounded)
            {
                // Grounded: snappy acceleration
                Vector3 horizVel = new Vector3(_velocity.x, 0f, _velocity.z);
                horizVel = Vector3.MoveTowards(horizVel, targetVelocity, GetAcceleration() * Time.deltaTime);
                _velocity.x = horizVel.x;
                _velocity.z = horizVel.z;

                // Small downward force to stay grounded on slopes
                if (_velocity.y < 0f) _velocity.y = -2f;
            }
            else
            {
                // Air: limited control
                Vector3 horizVel = new Vector3(_velocity.x, 0f, _velocity.z);
                Vector3 airAccel = _moveInput * _airSpeed * Time.deltaTime;
                horizVel += airAccel;
                horizVel = Vector3.ClampMagnitude(horizVel, targetSpeed * 1.2f);
                _velocity.x = horizVel.x;
                _velocity.z = horizVel.z;

                // Gravity
                _velocity.y += _gravity * Time.deltaTime;
                _velocity.y = Mathf.Max(_velocity.y, _terminalVelocity);
            }

            // Crouch toggle
            if (_input.CrouchToggled && !_isSliding)
            {
                _isCrouching = !_isCrouching;
                if (_isCrouching && IsGrounded && _input.SprintHeld && _stamina.CanSprint)
                {
                    // Initiate slide from sprint-to-crouch
                    TryStartSlide();
                }
            }

            // Drain stamina while sprinting
            if (IsSprinting)
            {
                _stamina.Drain();
            }

            // Apply final velocity
            _cc.Move(_velocity * Time.deltaTime);
        }

        private float GetTargetSpeed()
        {
            if (_isSliding) return _slideSpeed;
            if (IsSprinting) return _sprintSpeed;
            if (_isCrouching) return _crouchSpeed;
            if (!IsGrounded) return _airSpeed;
            return _walkSpeed;
        }

        private float GetAcceleration()
        {
            if (_isSliding) return 30f;
            return IsGrounded ? 60f : 15f;
        }

        // ===================================================================
        // Jump buffering + coyote time
        // ===================================================================
        private void HandleJumpBufferCoyote()
        {
            bool grounded = IsGrounded;

            // Coyote timer
            if (grounded) _coyoteTimer = _coyoteTime;
            else _coyoteTimer -= Time.deltaTime;

            // Jump buffer
            if (_input.JumpPressed) _jumpBufferTimer = _jumpBuffer;
            else _jumpBufferTimer -= Time.deltaTime;

            // Detect ground contact
            if (grounded && !_wasGrounded)
            {
                _airJumpsUsed = 0;
                OnLanded();
            }
            _wasGrounded = grounded;

            // Execute jump
            bool canCoyoteJump = _coyoteTimer > 0f && _jumpBufferTimer > 0f;
            bool canAirJump = !grounded && _airJumpsUsed < _maxAirJumps && _jumpBufferTimer > 0f;

            if (canCoyoteJump || canAirJump)
            {
                DoJump();
                _jumpBufferTimer = 0f;
                if (!grounded) _airJumpsUsed++;
            }
        }

        private void DoJump()
        {
            _velocity.y = Mathf.Sqrt(-2f * _gravity * _jumpHeight);
            _isCrouching = false; // auto-stand on jump
        }

        private void OnLanded()
        {
            // Camera shake
            TriggerShake(_landingShakeIntensity, _landingShakeDuration);

            // Landing sound
            PlayRandomClip(_landingClips, 0.6f);

            // Reset slide if we were sliding
            _isSliding = false;
        }

        // ===================================================================
        // Slide
        // ===================================================================
        private bool TryStartSlide()
        {
            if (_slideCooldownTimer > 0f) return false;
            if (!IsSprinting) return false;
            if (!IsGrounded) return false;

            _isSliding = true;
            _slideTimer = _slideDuration;
            _isCrouching = true;
            return true;
        }

        private void HandleSlide()
        {
            if (!_isSliding) return;

            _slideTimer -= Time.deltaTime;

            if (_slideTimer <= 0f || !IsGrounded || !_input.SprintHeld)
            {
                _isSliding = false;
                _slideCooldownTimer = _slideCooldown;
            }

            _slideCooldownTimer = Mathf.Max(0f, _slideCooldownTimer - Time.deltaTime);
        }

        // ===================================================================
        // Head bob
        // ===================================================================
        private void HandleHeadBob()
        {
            if (!_useHeadBob || _playerCamera == null) return;

            float speed = CurrentSpeed;
            if (speed < 0.1f)
            {
                // Smoothly return to center
                _playerCamera.transform.localPosition = Vector3.Lerp(
                    _playerCamera.transform.localPosition,
                    _cameraLocalPos,
                    _bobSmoothing * Time.deltaTime);
                return;
            }

            _bobSpeed = IsSprinting ? _bobFrequencySprint : _bobFrequencyWalk;
            _bobAmount = IsSprinting ? 1.2f : 1f;
            if (_isCrouching) _bobAmount *= 0.5f;

            _bobTimer += Time.deltaTime * _bobSpeed;
            float x = Mathf.Sin(_bobTimer) * _bobAmplitudeHorizontal * _bobAmount;
            float y = Mathf.Sin(_bobTimer * 2f) * _bobAmplitudeVertical * _bobAmount;

            Vector3 target = _cameraLocalPos + new Vector3(x, y, 0f);
            _playerCamera.transform.localPosition = Vector3.Lerp(
                _playerCamera.transform.localPosition,
                target,
                _bobSmoothing * Time.deltaTime);
        }

        // ===================================================================
        // Footsteps (synced to head bob cycle)
        // ===================================================================
        private void HandleFootsteps()
        {
            if (!IsGrounded || CurrentSpeed < 0.5f) return;

            float interval = IsSprinting ? _stepIntervalSprint :
                             _isCrouching ? _stepIntervalCrouch :
                             _stepIntervalWalk;

            _stepTimer += Time.deltaTime;
            if (_stepTimer >= interval)
            {
                _stepTimer = 0f;
                PlayRandomClip(_footstepClips, 0.5f);
            }
        }

        private void PlayRandomClip(AudioClip[] clips, float volume = 1f)
        {
            if (_audioSource == null || clips == null || clips.Length == 0) return;
            AudioClip clip = clips[Random.Range(0, clips.Length)];
            _audioSource.PlayOneShot(clip, volume);
        }

        // ===================================================================
        // Interaction (raycast with highlight)
        // ===================================================================
        private void HandleInteraction()
        {
            Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward);
            bool hit = Physics.SphereCast(ray, _interactSphereRadius, out RaycastHit hitInfo, _interactDistance, _interactMask);
            IInteractable interactable = hit ? hitInfo.collider.GetComponent<IInteractable>() : null;

            if (interactable != _currentInteractable)
            {
                SetHighlight(_currentInteractable, false);
                _currentInteractable = interactable;
                SetHighlight(_currentInteractable, true);
            }

            if (_input.ConsumeInteractPressed() && _currentInteractable != null)
            {
                _currentInteractable.Interact(this);
            }
        }

        private void SetHighlight(IInteractable target, bool on)
        {
            if (target == null || _highlightMaterial == null) return;
            var renderer = (target as Component).GetComponent<Renderer>();
            if (renderer == null) return;

            if (on)
            {
                _originalInteractableMaterial = renderer.material;
                renderer.material = _highlightMaterial;
            }
            else if (_originalInteractableMaterial != null)
            {
                renderer.material = _originalInteractableMaterial;
                _originalInteractableMaterial = null;
            }
        }

        // ===================================================================
        // Camera shake
        // ===================================================================
        public void TriggerShake(float intensity, float duration)
        {
            if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
            _shakeRoutine = StartCoroutine(ShakeRoutine(intensity, duration));
        }

        private IEnumerator ShakeRoutine(float intensity, float duration)
        {
            float elapsed = 0f;
            Vector3 originalPos = _cameraLocalPos;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                float falloff = 1f - t; // linear decay
                float currentIntensity = intensity * falloff;

                _shakeOffset = Random.insideUnitSphere * currentIntensity;
                _shakeOffset.z = 0f; // don't shake forward/back

                elapsed += Time.deltaTime;
                yield return null;
            }

            _shakeOffset = Vector3.zero;
            _shakeRoutine = null;
        }

        private void OnDamaged(float amount, Vector3 direction)
        {
            TriggerShake(_damageShakeIntensity, _damageShakeDuration);
        }

        // ===================================================================
        // Ledge detection & mantle
        // ===================================================================
        /// <summary>
        /// Call this from an external trigger or LateUpdate to attempt a mantle.
        /// Returns true if mantle started.
        /// </summary>
        public bool TryMantle()
        {
            if (!IsGrounded) return false; // only from ground for simplicity

            Vector3 origin = transform.position + Vector3.up * _cc.height * 0.5f;
            Vector3 forward = transform.forward;

            // Check for ledge at chest height
            if (Physics.Raycast(origin, forward, out RaycastHit hit, MantleReach, _ledgeMask))
            {
                // Check space above ledge
                Vector3 topCheck = hit.point + Vector3.up * 0.5f;
                if (!Physics.CheckSphere(topCheck, _cc.radius * 0.9f, _ledgeMask))
                {
                    StartCoroutine(MantleRoutine(hit.point));
                    return true;
                }
            }
            return false;
        }

        private IEnumerator MantleRoutine(Vector3 ledgePoint)
        {
            _input.InputEnabled = false;
            _cc.enabled = false;

            Vector3 start = transform.position;
            Vector3 target = ledgePoint + transform.forward * _cc.radius + Vector3.up * (_standHeight * 0.5f);
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = t * t * (3f - 2f * t); // smoothstep
                transform.position = Vector3.Lerp(start, target, t);
                yield return null;
            }

            _cc.enabled = true;
            _input.InputEnabled = true;
        }

        // ===================================================================
        // Gizmos for debugging
        // ===================================================================
        private void OnDrawGizmosSelected()
        {
            if (_cc == null) return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * _cc.height * 0.5f, _cc.radius);

            // Interaction ray
            if (_playerCamera != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(_playerCamera.transform.position, _playerCamera.transform.forward * _interactDistance);
            }
        }
    }

    // =======================================================================
    // Interaction interface
    // =======================================================================
    public interface IInteractable
    {
        void Interact(PlayerController player);
        string Prompt { get; }
    }
}