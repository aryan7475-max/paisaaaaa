using UnityEngine;

namespace VFXSystem
{
    /// <summary>
    /// Handles character-specific visual effects for both enemies and the player.
    /// Supports spawn-in, death dissolution, damage, status effects, and movement effects.
    /// </summary>
    public class CharacterVFX : MonoBehaviour
    {
        [Header("Keys")]
        [SerializeField] private string _spawnEffectKey = "SpawnIn";
        [SerializeField] private string _deathEffectKey = "DeathDissolve";
        [SerializeField] private string _hitEffectKey = "HitSparks";
        [SerializeField] private string _statusBurnKey = "StatusBurn";
        [SerializeField] private string _statusShockKey = "StatusShock";
        [SerializeField] private string _statusPoisonKey = "StatusPoison";
        [SerializeField] private string _sprintDustKey = "SprintDust";
        [SerializeField] private string _slideDustKey = "SlideDust";
        [SerializeField] private string _healGlowKey = "HealGlow";

        public void PlaySpawnEffect(Vector3 position)
        {
            VFXManager.Instance.PlayEffect(_spawnEffectKey, position, Quaternion.identity);
        }

        public void PlayDeathEffect(Vector3 position)
        {
            VFXManager.Instance.PlayEffect(_deathEffectKey, position, Quaternion.identity);
        }

        public void PlayHitEffect(Vector3 position, Vector3 normal)
        {
            VFXManager.Instance.PlayEffect(_hitEffectKey, position, Quaternion.LookRotation(normal));
        }

        public void SetStatusEffect(string statusType, bool active)
        {
            string key = statusType.ToLower() switch
            {
                "burn" => _statusBurnKey,
                "shock" => _statusShockKey,
                "poison" => _statusPoisonKey,
                _ => string.Empty
            };

            if (!string.IsNullOrEmpty(key) && active)
            {
                VFXManager.Instance.PlayEffect(key, transform.position, Quaternion.identity, transform);
            }
        }

        public void PlayMovementEffect(string movementType)
        {
            string key = movementType.ToLower() switch
            {
                "sprint" => _sprintDustKey,
                "slide" => _slideDustKey,
                _ => string.Empty
            };

            if (!string.IsNullOrEmpty(key))
            {
                VFXManager.Instance.PlayEffect(key, transform.position, Quaternion.identity, transform);
            }
        }
    }
}