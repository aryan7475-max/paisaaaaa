using UnityEngine;

namespace VFXSystem
{
    /// <summary>
    /// Handles surface-specific impact effects including sparks, dust, and decals.
    /// Supports Concrete, Metal, Flesh, Wood, and Water surfaces.
    /// </summary>
    public class ImpactVFX : MonoBehaviour
    {
        [Header("Effect Keys")]
        [SerializeField] private string _concreteEffectKey = "ImpactConcrete";
        [SerializeField] private string _metalEffectKey = "ImpactMetal";
        [SerializeField] private string _fleshEffectKey = "ImpactFlesh";
        [SerializeField] private string _woodEffectKey = "ImpactWood";
        [SerializeField] private string _waterEffectKey = "ImpactWater";

        [Header("Decal Keys")]
        [SerializeField] private string _concreteDecalKey = "DecalConcrete";
        [SerializeField] private string _metalDecalKey = "DecalMetal";

        public void PlayImpact(Vector3 position, Vector3 normal, string surfaceTag, Transform parent = null)
        {
            if (VFXManager.Instance == null) return;

            string effectKey = GetEffectKeyForSurface(surfaceTag);
            string decalKey = GetDecalKeyForSurface(surfaceTag);

            // Play particle effect
            VFXManager.Instance.PlayEffect(effectKey, position, Quaternion.LookRotation(normal));

            // Play decal effect
            if (!string.IsNullOrEmpty(decalKey))
            {
                VFXManager.Instance.PlayEffect(decalKey, position, Quaternion.LookRotation(normal), parent);
            }
        }

        private string GetEffectKeyForSurface(string surfaceTag)
        {
            return surfaceTag switch
            {
                "Concrete" => _concreteEffectKey,
                "Metal" => _metalEffectKey,
                "Flesh" => _fleshEffectKey,
                "Wood" => _woodEffectKey,
                "Water" => _waterEffectKey,
                _ => _concreteEffectKey
            };
        }

        private string GetDecalKeyForSurface(string surfaceTag)
        {
            return surfaceTag switch
            {
                "Concrete" => _concreteDecalKey,
                "Metal" => _metalDecalKey,
                _ => string.Empty
            };
        }
    }
}
