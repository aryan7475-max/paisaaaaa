using UnityEngine;
using AudioSystem;

namespace AudioSystem
{
    public class FootstepSystem : MonoBehaviour
    {
        [System.Serializable]
        public struct SurfaceSounds
        {
            public string Tag;
            public AudioClip[] Clips;
        }

        [SerializeField] private SurfaceSounds[] _surfaces;

        public void PlayFootstep(Vector3 position, string tag)
        {
            foreach (var surface in _surfaces)
            {
                if (surface.Tag == tag && surface.Clips.Length > 0)
                {
                    int index = Random.Range(0, surface.Clips.Length);
                    AudioManager.Instance.PlaySound(surface.Clips[index], AudioManager.Instance.SFXGroup, position);
                    return;
                }
            }
        }
    }
}
