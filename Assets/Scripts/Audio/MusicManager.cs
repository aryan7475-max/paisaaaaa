using UnityEngine;
using AudioSystem;

namespace AudioSystem
{
    public class MusicManager : MonoBehaviour
    {
        [SerializeField] private AudioSource _exploreSource;
        [SerializeField] private AudioSource _combatSource;

        public void SetMusicState(bool isCombat)
        {
            _exploreSource.volume = isCombat ? 0f : 1f;
            _combatSource.volume = isCombat ? 1f : 0f;
        }
    }
}
