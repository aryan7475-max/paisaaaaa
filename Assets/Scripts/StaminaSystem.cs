// ---------------------------------------------------------------------------
// StaminaSystem.cs
// ---------------------------------------------------------------------------
// Sprint stamina pool.
//
// Usage contract:
//   • Call Drain(perSecond) every frame while the player is sprinting.
//   • Stamina recovers automatically on frames where Drain is NOT called.
//   • Once exhausted, the player cannot sprint again until stamina has
//     recharged past <see cref="_recoverThreshold"/>.
// ---------------------------------------------------------------------------

using System;
using UnityEngine;

namespace FirstPersonController
{
    [DisallowMultipleComponent]
    public sealed class StaminaSystem : MonoBehaviour
    {
        public const float DefaultMaxStamina = 100f;
        public const float DefaultDrainPerSecond = 25f;
        public const float DefaultRecoverPerSecond = 18f;

        [Header("Stamina")]
        [SerializeField] private float _maxStamina = DefaultMaxStamina;
        [SerializeField] private float _drainPerSecond = DefaultDrainPerSecond;
        [SerializeField] private float _recoverPerSecond = DefaultRecoverPerSecond;

        [Tooltip("Fraction of max stamina that must recharge before sprinting is allowed again after exhaustion.")]
        [Range(0f, 1f)]
        [SerializeField] private float _recoverThreshold = 0.25f;

        private float _currentStamina;
        private bool _exhausted;
        private bool _drainingThisFrame;

        public float MaxStamina => _maxStamina;
        public float CurrentStamina => _currentStamina;
        public float Normalized => _maxStamina > 0f ? _currentStamina / _maxStamina : 0f;
        public float DrainPerSecond => _drainPerSecond;

        /// <summary>True when the pool is empty and sprint is locked out.</summary>
        public bool IsExhausted => _exhausted;

        /// <summary>True if the player currently has enough stamina to sprint.</summary>
        public bool CanSprint => !_exhausted && _currentStamina > 0f;

        public event Action<float> OnStaminaChanged; // normalized 0..1
        public event Action OnExhausted;
        public event Action OnRecovered;

        private void Awake()
        {
            _currentStamina = _maxStamina;
        }

        private void Update()
        {
            if (!_drainingThisFrame)
                Recover(Time.deltaTime);

            _drainingThisFrame = false;
        }

        /// <summary>Consume stamina. Call once per frame while sprinting.</summary>
        public void Drain(float perSecondOverride = -1f)
        {
            if (_exhausted) return;

            _drainingThisFrame = true;
            float rate = perSecondOverride >= 0f ? perSecondOverride : _drainPerSecond;

            _currentStamina = Mathf.Max(0f, _currentStamina - rate * Time.deltaTime);
            OnStaminaChanged?.Invoke(Normalized);

            if (_currentStamina <= 0f)
            {
                _exhausted = true;
                OnExhausted?.Invoke();
            }
        }

        /// <summary>Refills the pool fully (e.g. consumable).</summary>
        public void Refill()
        {
            _currentStamina = _maxStamina;
            _exhausted = false;
            OnStaminaChanged?.Invoke(Normalized);
            OnRecovered?.Invoke();
        }

        private void Recover(float dt)
        {
            if (_currentStamina >= _maxStamina) return;

            _currentStamina = Mathf.Min(_maxStamina, _currentStamina + _recoverPerSecond * dt);
            OnStaminaChanged?.Invoke(Normalized);

            if (_exhausted && _currentStamina >= _maxStamina * _recoverThreshold)
            {
                _exhausted = false;
                OnRecovered?.Invoke();
            }
        }
    }
}