using UnityEngine;

namespace VFXSystem
{
    /// <summary>
    /// Handles bullet tracer effects and impact sparks for physics projectiles.
    /// Supports tracer rounds, visual distortion, and spark effects on impact.
    /// </summary>
    public class BulletTrailVFX : MonoBehaviour
    {
        [Header("Tracer Settings")]
        [SerializeField] private string _tracerKey = "TracerRound";
        [SerializeField] private string _impactSparkKey = "ImpactSpark";
        [SerializeField] private float _trailDuration = 0.5f;

        public void FireTracer(Vector3 origin, Vector3 direction, Transform parent = null)
        {
            if (VFXManager.Instance == null) return;

            // Play tracer effect (longer visible trail)
            VFXManager.Instance.PlayEffect(_tracerKey, origin, Quaternion.LookRotation(direction), parent);
        }

        public void PlayImpactSparks(Vector3 position, Vector3 normal, Transform parent = null)
        {
            if (VFXManager.Instance == null) return;

            VFXManager.Instance.PlayEffect(_impactSparkKey, position, Quaternion.LookRotation(normal), parent);
        }
    }
}