using Bloodsuckers.Scenarios;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcStaticDataService;
using Dreams.Platform.TimeProvider;
using VContainer;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class PeasantNpcStatesCreator : IPeasantNpcStatesCreator
    {
        private readonly INpcStateFactory _npcStateFactory;
        private readonly ITimeProvider _timeProvider;

        [Inject]
        internal PeasantNpcStatesCreator(
            INpcStateFactory npcStateFactory, ITimeProvider timeProvider)
        {
            _npcStateFactory = npcStateFactory;
            _timeProvider = timeProvider;
        }

        public void CreateStates(
            NpcGameConfig npcGameConfig,
            IWayPoint[] patrolPoints,
            NpcView view,
            IThreatPositionProvider playerThreatPositionProvider,
            IFleeDestinationProvider oppositePlayerFleeDestination,
            IPanicController panicController,            
            out IdleState idleState,
            out PatrolState patrolState,
            out AlertState alertState,
            out FleeState fleeState)
        {
            idleState = _npcStateFactory
                .CreateIdleStateWithIdleDurationCondition(
                    npcGameConfig.IdleDuration,
                    panicController);

            patrolState = _npcStateFactory
                .CreatePatrolState(
                    view.Animator,
                    view.NpcMovement,
                    patrolPoints,
                    panicController);

            alertState = _npcStateFactory
                .CreateAlertState(
                    view.Animator,
                    view.NpcMovement,
                    npcGameConfig.AlertDuration,
                    panicController);

            fleeState = _npcStateFactory
                .CreateFleeState(
                    view.Animator,
                    view.NpcMovement,
                    oppositePlayerFleeDestination,
                    playerThreatPositionProvider);
        }
    }
}