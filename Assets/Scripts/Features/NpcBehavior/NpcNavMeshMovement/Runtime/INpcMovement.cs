using UnityEngine;

namespace Dreams.Features.NpcNavMeshMovement
{
    public interface INpcMovement
    {
        Vector3 Position { get; }

        bool IsMoving { get; }

        bool HasReachedDestination { get; }

        void MoveTo(Vector3 destination);

        void Stop();
    }
}
