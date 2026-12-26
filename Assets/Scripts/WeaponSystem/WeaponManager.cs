// ---------------------------------------------------------------------------
// WeaponManager.cs
// ---------------------------------------------------------------------------
// Manages weapon switching, ammo, and attachment handling.
// ---------------------------------------------------------------------------

using System;
using UnityEngine;

namespace WeaponSystem
{
    public class WeaponManager : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] private WeaponData _startingWeaponData;

        private Weapon _currentWeapon;
        private WeaponData _currentWeaponData;
        private AmmoSystem _ammoSystem;
        private AttachmentSystem _attachmentSystem;
        private ProjectileData _projectileData;
        private float _fireTimer;
        private bool _isReloading;

        public Weapon CurrentWeapon => _currentWeapon;
        public WeaponData CurrentWeaponData => _currentWeaponData;
        public bool IsReloading => _isReloading;
        public bool IsFiring => _fireTimer > 0f;

        public event Action<Weapon> OnWeaponEquipped;
        public event Action<WeaponData> OnWeaponChanged;
        public event Action OnAmmoEmpty;
        public event Action OnReloadStart;
        public event Action OnReloadComplete;

        private void Awake()
        {
            if (_startingWeaponData == null)
            {
                Debug.LogError("No starting weapon data assigned!");
                return;
            }

            EquipWeapon(_startingWeaponData);
        }

        public void EquipWeapon(WeaponData data)
        {
            if (data == null)
            {
                Debug.LogError("Cannot equip null weapon data!");
                return;
            }

            _currentWeaponData = data;
            _currentWeapon = data.CreateWeapon();
            _ammoSystem = new AmmoSystem(data.MagazineCapacity, data.MaxReserveAmmo, data.ReloadType);
            _attachmentSystem = new AttachmentSystem();
            _projectileData = ProjectileData.Hitscan(data.BaseDamage, ~0);

            _isReloading = false;
            OnWeaponEquipped?.Invoke(_currentWeapon);
            OnWeaponChanged?.Invoke(data);
        }

        public void SwitchWeapon(WeaponData data)
        {
            if (data == _currentWeaponData) return;

            // Play holster animation for current weapon before switching
            // This would be implemented with animation states
        }

        public void Fire()
        {
            if (_currentWeapon == null) return;
            if (_isReloading) return;
            if (_ammoSystem.CurrentMagazine <= 0) return;
            if (_fireTimer > 0f) return;

            _fireTimer = _currentWeaponData != null ? _currentWeaponData.FireDelay : 0.1f;
            _currentWeapon.Fire();
            _ammoSystem.FireShot();

            // Fire projectile via hitscan with lag compensation
            HitscanUtility.FireWithLagCompensation(_projectileData, transform.position, transform.forward, out _);
        }

        public void Reload()
        {
            if (_isReloading) return;
            if (_ammoSystem.CurrentMagazine > 0) return;

            _isReloading = true;
            OnReloadStart?.Invoke();

            Invoke(nameof(FinishReload), 2f);

            OnReloadComplete?.Invoke();
        }

        private void FinishReload()
        {
            int loaded = _ammoSystem.Reload();
            _isReloading = false;
            if (loaded > 0)
            {
                OnReloadComplete?.Invoke();
            }
        }

        public void AddAttachment(AttachmentType type, AttachmentData attachment, Transform mountPoint = null)
        {
            if (_attachmentSystem != null)
            {
                _attachmentSystem.AddAttachment(type, attachment, mountPoint);
                ApplyAttachmentModifiers(type, attachment);
            }
        }

        public void RemoveAttachment(AttachmentType type)
        {
            if (_attachmentSystem != null)
            {
                _attachmentSystem.RemoveAttachment(type);
                // Reapply base weapon modifiers
            }
        }

        private void ApplyAttachmentModifiers(AttachmentType type, AttachmentData attachment)
        {
            if (_currentWeapon == null) return;

            _currentWeapon.Damage += attachment.DamageModifier;
            _currentWeapon.Spread += attachment.AccuracyModifier;
            _currentWeapon.RoundsPerMinute = Mathf.Max(50f, _currentWeapon.RoundsPerMinute + attachment.FireRateModifier);
            _currentWeapon.RecoilRecoverySpeed = Mathf.Max(0.1f, _currentWeapon.RecoilRecoverySpeed + attachment.RecoilModifier);
        }

        private void Update()
        {
            if (_currentWeapon == null) return;

            // Fire input handling
            if (_currentWeapon.FireMode == FireMode.Auto && Input.GetMouseButton(0) && _fireTimer <= 0f)
            {
                Fire();
            }
            else if (_currentWeapon.FireMode == FireMode.Semi && Input.GetMouseButtonDown(0) && _fireTimer <= 0f)
            {
                Fire();
            }
            else if (_currentWeapon.FireMode == FireMode.Burst && Input.GetMouseButtonDown(0) && _fireTimer <= 0f)
            {
                // Handle burst logic
            }

            // Reload input
            if (Input.GetKeyDown(KeyCode.R) && _ammoSystem.CurrentMagazine <= 0 && !_isReloading)
            {
                Reload();
            }
        }
    }
}
