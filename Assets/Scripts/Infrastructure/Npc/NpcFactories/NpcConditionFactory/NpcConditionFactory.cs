using Bloodsuckers.Scenarios;
using BloodTargetComponent;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcConditionFactory : INpcConditionFactory
    {
        public IIdleCondition CreateIdleDurationCondition(
            ITimeProvider timeProvider,
            float duration) =>
            new IdleDurationCondition(timeProvider, duration);

        public IPatrolCondition CreatePatrolRouteCondition(
            INpcMovement movement,
            IWayPoint[] patrolPoints) =>
            new PatrolRouteCondition(movement, patrolPoints);

        public IAlertCondition CreateAlertCondition(
            ITimeProvider timeProvider,
            float duration) =>
            new AlertCondition(timeProvider, duration);

        public IFleeCondition CreateFleeCondition(
            INpcMovement movement,
            IFleeDestinationProvider fleeDestinationProvider,
            IThreatPositionProvider threatPositionProvider) =>
            new FleeCondition(movement, fleeDestinationProvider, threatPositionProvider);

        public IExtractionBloodsCondition CreateExtractionBloodsCondition(
            IBloodTarget bloodTarget) =>
            new ExtractionBloodsCondition(bloodTarget);

        public IShockCondition CreateShockCondition(
            ITimeProvider timeProvider,
            float duration) =>
            new ShockCondition(timeProvider, duration);        
    }
}