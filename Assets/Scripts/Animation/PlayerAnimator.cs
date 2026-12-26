using UnityEngine;
using FirstPersonController;
using WeaponSystem;

namespace AnimationSystem
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private WeaponManager _weaponManager;

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (_player == null || _weaponManager == null) return;

            // Movement parameters
            _animator.SetFloat("Speed", _player.CurrentSpeed);
            _animator.SetFloat("VelocityX", _player.Velocity.x);
            _animator.SetFloat("VelocityZ", _player.Velocity.z);
            _animator.SetBool("IsGrounded", _player.IsGrounded);
            _animator.SetBool("IsCrouching", _player.IsCrouching);
            _animator.SetBool("IsSliding", _player.IsSliding);
            _animator.SetBool("IsSprinting", _player.IsSprinting);

            // Weapon parameters
            _animator.SetBool("IsReloading", _weaponManager.IsReloading);
            _animator.SetBool("IsFiring", _weaponManager.IsFiring);
        }

        public void TriggerJump() => _animator.SetTrigger("Jump");
        public void TriggerLand() => _animator.SetTrigger("Land");
        public void TriggerShoot() => _animator.SetTrigger("Shoot");
        public void TriggerReload() => _animator.SetTrigger("Reload");
        public void TriggerInteract() => _animator.SetTrigger("Interact");
        public void TriggerInspect() => _animator.SetTrigger("Inspect");
    }
}
