using UnityEngine;

namespace Dreams.Features.NpcOppositePlayerFleeDestination.Tests
{
    public sealed class FakeNavMeshDestinationValidator : INavMeshDestinationValidator
    {
        public bool IsValid { get; set; } = true;

        public bool TryGetValidDestination(
            Vector3 startPosition,
            Vector3 candidatePosition,
            out Vector3 validDestination)
        {
            validDestination = candidatePosition;
            return IsValid;
        }
    }
}