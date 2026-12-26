using UnityEngine;
using AudioSystem;

namespace AudioSystem
{
    public class AmbientAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip _ambientClip;
        private AudioSource _source;

        private void Start()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.loop = true;
            _source.clip = _ambientClip;
            _source.outputAudioMixerGroup = AudioManager.Instance.SFXGroup;
            _source.spatialBlend = 0f; // 2D for background ambience
            _source.Play();
        }
    }
}
