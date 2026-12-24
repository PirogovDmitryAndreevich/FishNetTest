using UnityEngine;

namespace Dreams.Features.NpcOppositePlayerFleeDestination
{
    public interface INavMeshDestinationValidator
    {
        bool TryGetValidDestination(
            Vector3 startPosition,
            Vector3 candidatePosition,
            out Vector3 validDestination);
    }
}