using Bloodsuckers.Scenarios;
using BloodTargetComponent;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Infrastructure
{
    internal interface INpcConditionFactory
    {
        IAlertCondition CreateAlertCondition(
            ITimeProvider timeProvider,
            float duration);

        IFleeCondition CreateFleeCondition(
            INpcMovement movement,
            IFleeDestinationProvider fleeDestinationProvider,
            IThreatPositionProvider threatPositionProvider);

        IIdleCondition CreateIdleDurationCondition(
            ITimeProvider timeProvider,
            float duration);

        IPatrolCondition CreatePatrolRouteCondition(
            INpcMovement movement,
            IWayPoint[] patrolPoints);

        IExtractionBloodsCondition CreateExtractionBloodsCondition(
            IBloodTarget bloodTarget);

        IShockCondition CreateShockCondition(
            ITimeProvider timeProvider,
            float duration);
    }
}