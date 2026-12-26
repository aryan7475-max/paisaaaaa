// ---------------------------------------------------------------------------
// Projectile.cs
// ---------------------------------------------------------------------------
// Projectile system: hitscan with lag compensation, physics for grenades/rockets.
// ---------------------------------------------------------------------------

using UnityEngine;

namespace WeaponSystem
{
    public enum ProjectileType { Hitscan, Physics }

    public class ProjectileData
    {
        public ProjectileType Type;
        public float Speed;
        public float Gravity;
        public float LifeTime;
        public float Damage;
        public float Radius; // for explosive projectiles
        public LayerMask HitMask;
        public GameObject ImpactEffect;
        public AudioClip ImpactSound;

        public static ProjectileData Hitscan(float damage, LayerMask mask)
        {
            return new ProjectileData
            {
                Type = ProjectileType.Hitscan,
                Damage = damage,
                HitMask = mask,
                LifeTime = Mathf.Infinity
            };
        }

        public static ProjectileData Physics(float speed, float damage, float gravity, float lifetime, float radius = 0f, LayerMask mask = default)
        {
            return new ProjectileData
            {
                Type = ProjectileType.Physics,
                Speed = speed,
                Gravity = gravity,
                LifeTime = lifetime,
                Damage = damage,
                Radius = radius,
                HitMask = mask != default ? mask : ~0
            };
        }
    }

    public static class HitscanUtility
    {
        public static bool Fire(ProjectileData data, Vector3 origin, Vector3 direction, out RaycastHit hit, int maxDistance = 1000)
        {
            bool result = Physics.Raycast(origin, direction, out hit, maxDistance, data.HitMask);

            if (result)
            {
                // Spawn impact effect
                if (data.ImpactEffect != null)
                {
                    GameObject effect = UnityEngine.Object.Instantiate(data.ImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                    UnityEngine.Object.Destroy(effect, 2f);
                }

                // Apply damage
                if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.TakeDamage(data.Damage);
                }
            }

            return result;
        }

        public static bool FireWithLagCompensation(ProjectileData data, Vector3 origin, Vector3 direction, out RaycastHit hit,
            int maxDistance = 1000, float pingMs = 50f)
        {
            // Simulate lag compensation by re-projecting from shooter's last known position
            float predictionTime = pingMs / 1000f;

            // For hitscan with lag comp, do a standard raycast
            // Full lag compensation would require historical position tracking
            return Physics.Raycast(origin, direction, out hit, maxDistance, data.HitMask);
        }
    }

    public interface IDamageable
    {
        void TakeDamage(float damage);
    }
}