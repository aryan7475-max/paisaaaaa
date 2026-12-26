using UnityEngine;

namespace AnimationSystem
{
    [RequireComponent(typeof(Animator))]
    public class IKController : MonoBehaviour
    {
        [Header("Foot IK")]
        [SerializeField] private bool _useFootIK = true;
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private float _footOffset = 0.1f;

        [Header("Look At")]
        [SerializeField] private bool _useLookAt = true;
        [SerializeField] private Transform _lookAtTarget;
        [SerializeField] [Range(0, 1)] private float _lookAtWeight = 1f;

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (_animator == null) return;

            // Handle Foot IK
            if (_useFootIK)
            {
                // Perform raycasts for left/right foot and adjust IK
                // Implementation details for foot placement
            }

            // Handle Look At
            if (_useLookAt && _lookAtTarget != null)
            {
                _animator.SetLookAtWeight(_lookAtWeight);
                _animator.SetLookAtPosition(_lookAtTarget.position);
            }
        }
    }
}
