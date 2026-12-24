using UnityEngine;
using UnityEngine.AI;

namespace Dreams.Features.NpcNavMeshMovement
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NavMeshMovement : MonoBehaviour, INpcMovement
    {
        private const float MovementThreshold = 0.01f;

        private NavMeshAgent _agent;
        private bool _hasDestination;

        public Vector3 Position => transform.position;

        public bool IsMoving =>
            _agent.hasPath && _agent.velocity.sqrMagnitude > MovementThreshold;

        public bool HasReachedDestination =>
            _hasDestination &&
            !_agent.pathPending &&
            _agent.remainingDistance <= _agent.stoppingDistance &&
            _agent.velocity.sqrMagnitude <= MovementThreshold;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        public void MoveTo(Vector3 destination)
        {
            _agent.isStopped = false;

            _hasDestination = _agent.SetDestination(destination);
        }

        public void Stop()
        {
            _hasDestination = false;
            _agent.isStopped = true;
        }
    }
}
