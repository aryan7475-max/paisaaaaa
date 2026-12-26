using UnityEngine;
using UnityEngine.AI;
using Game.Enemies.BehaviorTree;

namespace Game.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private EnemyData _data;
        private NavMeshAgent _agent;
        private Node _rootNode;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            // Initialize Behavior Tree here
        }

        private void Update()
        {
            if (_rootNode != null)
                _rootNode.Evaluate();
        }

        public void SetAlertTarget(Vector3 targetPosition)
        {
            // Set alert level and navigate to target
            _agent.SetDestination(targetPosition);
        }
    }
}
