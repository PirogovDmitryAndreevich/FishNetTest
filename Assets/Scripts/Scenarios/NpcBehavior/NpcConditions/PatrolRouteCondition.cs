using System;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcPatrolWayPoint;

namespace Bloodsuckers.Scenarios
{
    public sealed class PatrolRouteCondition : IPatrolCondition
    {
        private const int EmptyRouteLength = 0;
        private const int FirstPointIndex = 0;

        private readonly INpcMovement _movement;
        private readonly IWayPoint[] _patrolPoints;

        private int _currentPointIndex;
        private bool _isFinished;

        public bool IsFinished => _isFinished;

        public PatrolRouteCondition(INpcMovement movement,
            IWayPoint[] patrolPoints)
        {
            _movement = movement ??
                throw new ArgumentNullException(nameof(movement));

            _patrolPoints = patrolPoints ??
                throw new ArgumentNullException(nameof(patrolPoints));

            for (int i = 0; i < _patrolPoints.Length; i++)
            {
                if (_patrolPoints[i] == null)
                {
                    throw new ArgumentException(
                        $"The patrol point with index {i} is not defined.",
                        nameof(patrolPoints));
                }
            }
        }

        public void Enter()
        {
            _currentPointIndex = FirstPointIndex;
            _isFinished = _patrolPoints.Length == EmptyRouteLength;
        }

        public void MoveToTarget()
        {
            if (_isFinished)
                return;

            _movement.MoveTo(
                _patrolPoints[_currentPointIndex].Position);
        }

        public bool CheckReachedTarget() =>
            !_isFinished && _movement.HasReachedDestination;

        public void ReachedTarget()
        {
            _currentPointIndex++;

            if (_currentPointIndex >= _patrolPoints.Length)
            {
                _isFinished = true;
                _movement.Stop();
            }
        }
    }
}