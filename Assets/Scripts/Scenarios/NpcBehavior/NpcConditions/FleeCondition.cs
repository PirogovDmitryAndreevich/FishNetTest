using System.Collections.Generic;
using UnityEngine;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcOppositePlayerFleeDestination;

namespace Bloodsuckers.Scenarios
{
    public sealed class FleeCondition : IFleeCondition
    {
        private readonly INpcMovement _movement;
        private readonly IFleeDestinationProvider _destinationProvider;
        private readonly IThreatPositionProvider _threatPositionProvider;

        private bool _hasDestination;

        public bool IsFinished =>
            !_hasDestination;

        public FleeCondition(
            INpcMovement movement,
            IFleeDestinationProvider destinationProvider,
            IThreatPositionProvider threatPositionProvider)
        {
            _movement = movement;
            _destinationProvider = destinationProvider;
            _threatPositionProvider = threatPositionProvider;
        }

        public void Enter() => 
            UpdateDestination();

        public void Update()
        {
            if (_hasDestination && !_movement.HasReachedDestination)
                return;

            IReadOnlyList<Vector3> threatPositions =
                _threatPositionProvider.GetThreatPositions();

            if (threatPositions == null || threatPositions.Count == 0)
            {
                StopFleeing();
                return;
            }

            SetDestination(threatPositions);
        }

        private void UpdateDestination()
        {
            IReadOnlyList<Vector3> threatPositions =
                _threatPositionProvider.GetThreatPositions();

            SetDestination(threatPositions);
        }

        private void SetDestination(IReadOnlyList<Vector3> threatPositions)
        {
            if (threatPositions == null || threatPositions.Count == 0 ||
                !_destinationProvider.TryGetDestination(
                    _movement.Position,
                    threatPositions,
                    out Vector3 destination))
            {
                StopFleeing();
                return;
            }

            _hasDestination = true;
            _movement.MoveTo(destination);
        }

        private void StopFleeing()
        {
            _hasDestination = false;
            _movement.Stop();
        }
    }
}