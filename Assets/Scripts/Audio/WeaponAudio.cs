using UnityEngine;
using AudioSystem;

namespace AudioSystem
{
    public class WeaponAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip _mechanicalClip;
        [SerializeField] private AudioClip _tailClip;
        [SerializeField] private AudioClip _dryFireClip;
        [SerializeField] private AudioClip[] _reloadClips;

        public void PlayFireSound(Vector3 position)
        {
            AudioManager.Instance.PlaySound(_mechanicalClip, AudioManager.Instance.SFXGroup, position);
            AudioManager.Instance.PlaySound(_tailClip, AudioManager.Instance.SFXGroup, position);
        }

        public void PlayDryFireSound(Vector3 position)
        {
            AudioManager.Instance.PlaySound(_dryFireClip, AudioManager.Instance.SFXGroup, position);
        }

        public void PlayReloadSound(int stage, Vector3 position)
        {
            if (stage < _reloadClips.Length)
                AudioManager.Instance.PlaySound(_reloadClips[stage], AudioManager.Instance.SFXGroup, position);
        }
    }
}
