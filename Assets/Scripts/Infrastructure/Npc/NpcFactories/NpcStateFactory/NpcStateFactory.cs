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
    internal sealed class NpcStateFactory : INpcStateFactory
    {
        private readonly ITimeProvider _timeProvider;
        private readonly INpcConditionFactory _npcConditionFactory;

        internal NpcStateFactory(
            ITimeProvider timeProvider,
            INpcConditionFactory npcConditionFactory)
        {
            _timeProvider = timeProvider;
            _npcConditionFactory = npcConditionFactory;
        }

        public IdleState CreateIdleStateWithIdleDurationCondition(
            float duration,
            IPanicController panicController) =>
            new IdleState(
                _npcConditionFactory.CreateIdleDurationCondition(
                    _timeProvider,
                    duration),
                panicController,
                _timeProvider);

        public PatrolState CreatePatrolState(
            INpcAnimator animator,
            INpcMovement movement,
            IWayPoint[] patrolPoints,
            IPanicController panicController) =>
            new PatrolState(
                animator,
                _npcConditionFactory.CreatePatrolRouteCondition(
                    movement,
                    patrolPoints),
                panicController,
                _timeProvider);

        public AlertState CreateAlertState(
            INpcAnimator animator,
            INpcMovement movement,
            float duration,
            IPanicController panicController) =>
            new AlertState(
                animator,
                movement,
                _npcConditionFactory.CreateAlertCondition(
                    _timeProvider,
                    duration),
                panicController,
                _timeProvider);

        public FleeState CreateFleeState(
            INpcAnimator animator,
            INpcMovement movement,
            IFleeDestinationProvider fleeDestinationProvider,
            IThreatPositionProvider threatPositionProvider) =>
            new FleeState(
                animator,
                _npcConditionFactory.CreateFleeCondition(
                    movement,
                    fleeDestinationProvider,
                    threatPositionProvider));

        public ExtractionBloodsState CreateExtractionBloodsState(
            IBloodTarget bloodTarget,
            INpcMovement npcMovement,
            INpcAnimator npcAnimator) =>
            new ExtractionBloodsState(
                _npcConditionFactory.CreateExtractionBloodsCondition(
                    bloodTarget),
                npcMovement,
                npcAnimator);

        public ShockState CreateShockState(
            ITimeProvider timeProvider,
            float shockDuration,
            INpcMovement npcMovement,
            INpcAnimator npcAnimator) =>
            new ShockState(
                _npcConditionFactory.CreateShockCondition(
                    timeProvider,
                    shockDuration),
                npcMovement,
                npcAnimator);

        public DeathState CreateDeathState(
            INpcMovement npcMovement,
            INpcAnimator npcAnimator) =>
            new DeathState(
                npcMovement,
                npcAnimator);
    }
}