using Bloodsuckers.Scenarios;
using BloodTargetComponent;
using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Infrastructure
{
    internal interface INpcStateFactory
    {
        AlertState CreateAlertState(
            INpcAnimator animator,
            INpcMovement movement,
            float duration,
            IPanicController panicController);

        FleeState CreateFleeState(
            INpcAnimator animator,
            INpcMovement movement,
            IFleeDestinationProvider fleeDestinationProvider,
            IThreatPositionProvider threatPositionProvider);

        IdleState CreateIdleStateWithIdleDurationCondition(
            float duration,
            IPanicController panicController);

        PatrolState CreatePatrolState(
            INpcAnimator animator,
            INpcMovement movement,
            IWayPoint[] patrolPoints,
            IPanicController panicController);

        ExtractionBloodsState CreateExtractionBloodsState(
            IBloodTarget bloodTarget,
            INpcMovement npcMovement,
            INpcAnimator npcAnimator);

        ShockState CreateShockState(
            ITimeProvider timeProvider,
            float shockDuration,
            INpcMovement npcMovement,
            INpcAnimator npcAnimator);

        DeathState CreateDeathState(
            INpcMovement npcMovement,
            INpcAnimator npcAnimator);
    }
}