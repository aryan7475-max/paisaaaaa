using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

namespace AudioSystem
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance => _instance;

        [SerializeField] private AudioMixer _mainMixer;

        public AudioMixerGroup MasterGroup;
        public AudioMixerGroup MusicGroup;
        public AudioMixerGroup SFXGroup;
        public AudioMixerGroup VoiceGroup;
        public AudioMixerGroup UIGroup;

        private Queue<AudioSource> _pool = new Queue<AudioSource>();
        [SerializeField] private int _poolSize = 32;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializePool();
        }

        private void InitializePool()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                GameObject go = new GameObject("PooledAudioSource");
                go.transform.SetParent(transform);
                AudioSource source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _pool.Enqueue(source);
            }
        }

        public AudioSource GetAudioSource()
        {
            if (_pool.Count > 0)
            {
                AudioSource source = _pool.Dequeue();
                _pool.Enqueue(source); // Simple round-robin, could be better with priority
                return source;
            }
            return null; // Handle stealing logic
        }

        public void PlaySound(AudioClip clip, AudioMixerGroup group, Vector3 position = default, float volume = 1f)
        {
            AudioSource source = GetAudioSource();
            if (source == null) return;

            source.clip = clip;
            source.outputAudioMixerGroup = group;
            source.transform.position = position;
            source.volume = volume;
            source.Play();
        }

        public void TransitionToSnapshot(string snapshotName, float time)
        {
            _mainMixer.FindSnapshot(snapshotName).TransitionTo(time);
        }
    }
}
