// ---------------------------------------------------------------------------
// PlayerStats.cs
// ---------------------------------------------------------------------------
// Health / damage / death state for the FPS player.
// Runtime state only; values reset on Awake so a prefab can be reused.
// ---------------------------------------------------------------------------

using System;
using UnityEngine;

namespace FirstPersonController
{
    /// <summary>
    /// Tracks health, invulnerability windows and death.
    /// PlayerController subscribes to <see cref="OnDamaged"/> to trigger shake.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerStats : MonoBehaviour
    {
        public const float DefaultMaxHealth = 100f;

        [Header("Health")]
        [SerializeField] private float _maxHealth = DefaultMaxHealth;

        [Header("Invulnerability")]
        [Tooltip("Grace period after taking damage, in seconds. 0 disables it.")]
        [SerializeField] private float _invulnerabilityTime = 0.25f;

        // Runtime-only
        private float _currentHealth;
        private float _invulnerabilityTimer;

        public float MaxHealth => _maxHealth;
        public float CurrentHealth => _currentHealth;
        public float HealthNormalized => _maxHealth > 0f ? _currentHealth / _maxHealth : 0f;
        public bool IsAlive => _currentHealth > 0f;
        public bool IsInvulnerable => _invulnerabilityTimer > 0f;

        /// <summary>(amountDealt, hitDirection) — direction is zero if unspecified.</summary>
        public event Action<float, Vector3> OnDamaged;

        /// <summary>Fired once when health reaches zero.</summary>
        public event Action OnDied;

        /// <summary>Fired after any health change with the normalized value.</summary>
        public event Action<float> OnHealthChanged;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        private void Update()
        {
            if (_invulnerabilityTimer > 0f)
                _invulnerabilityTimer = Mathf.Max(0f, _invulnerabilityTimer - Time.deltaTime);
        }

        /// <summary>Applies damage. Returns the amount actually dealt.</summary>
        public float TakeDamage(float amount, Vector3 hitDirection = default)
        {
            if (!IsAlive || amount <= 0f || IsInvulnerable) return 0f;

            float before = _currentHealth;
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            float dealt = before - _currentHealth;

            if (_invulnerabilityTime > 0f) _invulnerabilityTimer = _invulnerabilityTime;

            OnHealthChanged?.Invoke(HealthNormalized);
            OnDamaged?.Invoke(dealt, hitDirection);

            if (_currentHealth <= 0f) OnDied?.Invoke();

            return dealt;
        }

        /// <summary>Restores health. Returns the amount actually healed.</summary>
        public float Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return 0f;

            float before = _currentHealth;
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            float healed = _currentHealth - before;

            if (healed > 0f) OnHealthChanged?.Invoke(HealthNormalized);
            return healed;
        }

        /// <summary>Revives / resets to full health, firing change event.</summary>
        public void RestoreFull()
        {
            _currentHealth = _maxHealth;
            _invulnerabilityTimer = 0f;
            OnHealthChanged?.Invoke(HealthNormalized);
        }
    }
}