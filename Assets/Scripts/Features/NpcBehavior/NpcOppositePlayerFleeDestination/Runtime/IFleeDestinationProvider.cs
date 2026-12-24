using System.Collections.Generic;
using UnityEngine;

namespace Dreams.Features.NpcOppositePlayerFleeDestination
{
    public interface IFleeDestinationProvider
    {
        bool TryGetDestination(
            Vector3 npcPosition,
            IReadOnlyList<Vector3> threatPositions,
            out Vector3 destination);
    }
}