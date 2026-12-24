using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Features.NpcOppositePlayerFleeDestination
{
    public sealed class OppositePlayerFleeDestination : IFleeDestinationProvider
    {
        private static readonly Vector3[] Directions =
        {
            Vector3.forward,
            new Vector3(1f, 0f, 1f).normalized,
            Vector3.right,
            new Vector3(1f, 0f, -1f).normalized,
            Vector3.back,
            new Vector3(-1f, 0f, -1f).normalized,
            Vector3.left,
            new Vector3(-1f, 0f, 1f).normalized
        };

        private readonly float _fleeDistance;
        private readonly INavMeshDestinationValidator _destinationValidator;

        public OppositePlayerFleeDestination(
            float fleeDistance, float sampleDistance, int areaMask)
        {
            _fleeDistance = fleeDistance;
            _destinationValidator =
                new NavMeshDestinationValidator(sampleDistance, areaMask);
        }

        public OppositePlayerFleeDestination(
            float fleeDistance,
            INavMeshDestinationValidator destinationValidator)
        {
            _fleeDistance = fleeDistance;
            _destinationValidator = destinationValidator;
        }

        public bool TryGetDestination(
            Vector3 npcPosition,
            IReadOnlyList<Vector3> threatPositions,
            out Vector3 destination)
        {
            destination = default;

            if (threatPositions == null || threatPositions.Count == 0)
                return false;

            float bestScore = float.NegativeInfinity;
            bool hasDestination = false;

            foreach (Vector3 direction in Directions)
            {
                Vector3 candidate = npcPosition + direction * _fleeDistance;

                if (!_destinationValidator.TryGetValidDestination(
                        npcPosition,
                        candidate,
                        out Vector3 validCandidate))
                    continue;

                float minDistance = float.PositiveInfinity;

                foreach (Vector3 threatPosition in threatPositions)
                {
                    Vector3 difference = validCandidate - threatPosition;
                    difference.y = 0f;

                    float distance = difference.sqrMagnitude;

                    if (distance < minDistance)
                        minDistance = distance;
                }

                if (minDistance <= bestScore)
                    continue;

                bestScore = minDistance;
                destination = validCandidate;
                hasDestination = true;
            }

            return hasDestination;
        }
    }
}