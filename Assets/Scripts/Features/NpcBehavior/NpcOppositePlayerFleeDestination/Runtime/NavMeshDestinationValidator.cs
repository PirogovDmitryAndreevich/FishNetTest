using UnityEngine;
using UnityEngine.AI;

namespace Dreams.Features.NpcOppositePlayerFleeDestination
{
    internal sealed class NavMeshDestinationValidator : INavMeshDestinationValidator
    {
        private readonly float _sampleDistance;
        private readonly int _areaMask;

        private readonly NavMeshPath _path = new();

        internal NavMeshDestinationValidator(
            float sampleDistance,
            int areaMask)
        {
            _sampleDistance = sampleDistance;
            _areaMask = areaMask;
        }

        public bool TryGetValidDestination(
            Vector3 startPosition,
            Vector3 candidatePosition,
            out Vector3 validDestination)
        {
            validDestination = default;

            bool hasNavMeshPosition = NavMesh.SamplePosition(
                candidatePosition,
                out NavMeshHit hit,
                _sampleDistance,
                _areaMask);

            if (!hasNavMeshPosition)
                return false;

            bool hasPath = NavMesh.CalculatePath(
                startPosition,
                hit.position,
                _areaMask,
                _path);

            if (!hasPath || _path.status != NavMeshPathStatus.PathComplete)
                return false;

            validDestination = hit.position;
            return true;
        }
    }
}