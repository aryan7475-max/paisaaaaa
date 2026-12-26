using UnityEngine;

namespace VFXSystem
{
    /// <summary>
    /// Handles per-weapon visual effects such as muzzle flashes, light flashes, smoke, and shell ejection.
    /// </summary>
    public class WeaponVFX : MonoBehaviour
    {
        [Header("Keys")]
        [SerializeField] private string _muzzleFlashKey = "MuzzleFlash";
        [SerializeField] private string _shellEjectKey = "ShellEject";
        [SerializeField] private string _smokeKey = "MuzzleSmoke";

        [Header("References")]
        [SerializeField] private Transform _muzzlePoint;
        [SerializeField] private Transform _shellEjectPoint;
        [SerializeField] private Light _muzzleLight;

        [Header("Settings")]
        [SerializeField] private float _lightFlashDuration = 0.05f;

        private float _lightTimer;

        public void PlayFireEffects()
        {
            if (VFXManager.Instance == null) return;

            // Muzzle Flash
            if (_muzzlePoint != null)
            {
                VFXManager.Instance.PlayEffect(_muzzleFlashKey, _muzzlePoint.position, _muzzlePoint.rotation, _muzzlePoint);
                VFXManager.Instance.PlayEffect(_smokeKey, _muzzlePoint.position, _muzzlePoint.rotation, _muzzlePoint);
            }

            // Shell Ejection
            if (_shellEjectPoint != null)
            {
                VFXManager.Instance.PlayEffect(_shellEjectKey, _shellEjectPoint.position, _shellEjectPoint.rotation);
            }

            // Light Flash
            if (_muzzleLight != null)
            {
                _muzzleLight.enabled = true;
                _lightTimer = _lightFlashDuration;
            }
        }

        private void Update()
        {
            if (_muzzleLight != null && _muzzleLight.enabled)
            {
                _lightTimer -= Time.deltaTime;
                if (_lightTimer <= 0)
                {
                    _muzzleLight.enabled = false;
                }
            }
        }
    }
}
