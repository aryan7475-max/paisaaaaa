using UnityEngine;
using UnityEngine.AI;
using Game.Enemies.BehaviorTree;
using FirstPersonController;

namespace AnimationSystem
{
    [RequireComponent(typeof(Animator))]
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private EnemyAI _enemyAI;
        [SerializeField] private NavMeshAgent _agent;
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            if (_agent == null) _agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            if (_agent == null || _animator == null) return;

            // Locomotion parameters
            _animator.SetFloat("Speed", _agent.velocity.magnitude);
            _animator.SetBool("IsGrounded", _agent.isOnNavMesh);

            // Combat parameters
            _animator.SetBool("IsReloading", false);
            _animator.SetBool("IsFiring", false);

            // Enemy-specific states based on behavior tree
            // Can be overridden per archetype
        }

        public void TriggerAttack() => _animator.SetTrigger("Attack");
        public void TriggerAlert() => _animator.SetTrigger("Alert");
        public void TriggerDie() => _animator.SetTrigger("Die");
        public void TriggerSeePlayer() => _animator.SetTrigger("SeePlayer");
    }
}
