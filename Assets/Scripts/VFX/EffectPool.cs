using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VFXSystem
{
    /// <summary>
    /// Generic pooling system for ParticleSystems and VFX Graphs.
    /// Supports automatic return to pool when the effect finishes.
    /// </summary>
    public class EffectPool : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _prefab;
        [SerializeField] private int _initialSize = 10;
        [SerializeField] private bool _autoReturn = true;

        private Queue<ParticleSystem> _pool = new Queue<ParticleSystem>();

        public void Initialize(ParticleSystem prefab, int initialSize = 10)
        {
            _prefab = prefab;
            _initialSize = initialSize;

            for (int i = 0; i < _initialSize; i++)
            {
                CreateNewInstance();
            }
        }

        private void Awake()
        {
            if (_prefab != null)
            {
                Initialize(_prefab, _initialSize);
            }
        }

        private ParticleSystem CreateNewInstance()
        {
            if (_prefab == null) return null;

            var instance = Instantiate(_prefab, transform);
            instance.gameObject.SetActive(false);

            if (_autoReturn)
            {
                var main = instance.main;
                main.stopAction = ParticleSystemStopAction.Callback;
                var bridge = instance.gameObject.AddComponent<ParticlePoolBridge>();
                bridge.Pool = this;
                bridge.PS = instance;
            }

            _pool.Enqueue(instance);
            return instance;
        }

        public ParticleSystem Get()
        {
            if (_pool.Count == 0) return CreateNewInstance();
            var instance = _pool.Dequeue();
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Return(ParticleSystem instance)
        {
            instance.gameObject.SetActive(false);
            instance.transform.SetParent(transform);
            _pool.Enqueue(instance);
        }
    }

    /// <summary>
    /// Helper component to bridge ParticleSystem callbacks back to the pool.
    /// </summary>
    internal class ParticlePoolBridge : MonoBehaviour
    {
        public EffectPool Pool;
        public ParticleSystem PS;

        private void OnParticleSystemStopped()
        {
            if (Pool != null && PS != null)
            {
                Pool.Return(PS);
            }
        }
    }
}
