using UnityEngine;
using System.Collections.Generic;

namespace VFXSystem
{
    /// <summary>
    /// Central manager for triggering and pooling visual effects.
    /// Manages muzzle flashes, explosions, impacts, and environmental effects.
    /// </summary>
    public class VFXManager : MonoBehaviour
    {
        private static VFXManager _instance;
        public static VFXManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<VFXManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("VFXManager");
                        _instance = go.AddComponent<VFXManager>();
                    }
                }
                return _instance;
            }
        }

        private Dictionary<string, EffectPool> _pools = new Dictionary<string, EffectPool>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void RegisterPool(string key, EffectPool pool)
        {
            if (!_pools.ContainsKey(key))
                _pools.Add(key, pool);
        }

        /// <summary>
        /// Plays a pooled effect at the specified position and rotation.
        /// </summary>
        public ParticleSystem PlayEffect(string key, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (_pools.TryGetValue(key, out var pool))
            {
                var effect = pool.Get();
                if (effect == null) return null;

                effect.transform.position = position;
                effect.transform.rotation = rotation;
                if (parent != null) effect.transform.SetParent(parent);

                effect.Play();
                return effect;
            }

            Debug.LogWarning($"VFX Pool with key '{key}' not found.");
            return null;
        }

        /// <summary>
        /// Triggers an explosion effect with potential screen shake and physics interaction.
        /// </summary>
        public void TriggerExplosion(string key, Vector3 position, float radius, float force)
        {
            PlayEffect(key, position, Quaternion.identity);

            // Apply physics radial force
            Collider[] colliders = Physics.OverlapSphere(position, radius);
            foreach (var hit in colliders)
            {
                if (hit.TryGetComponent<Rigidbody>(out var rb))
                {
                    rb.AddExplosionForce(force, position, radius);
                }
            }

            // Trigger screen shake (assuming a camera shake system exists)
            // CameraController.Instance.Shake(intensity, duration);
        }
    }
}