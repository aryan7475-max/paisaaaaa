using UnityEngine;
using UnityEngine.Events;

namespace AnimationSystem
{
    public class AnimationEvents : MonoBehaviour
    {
        [SerializeField] private UnityEvent _onFootstep;
        [SerializeField] private UnityEvent<string> _onWeaponEvent;

        // Called via Animation Events in clips
        public void OnFootstep()
        {
            _onFootstep?.Invoke();
        }

        // Called via Animation Events in clips
        public void OnWeaponEvent(string eventName)
        {
            _onWeaponEvent?.Invoke(eventName);
        }
    }
}
