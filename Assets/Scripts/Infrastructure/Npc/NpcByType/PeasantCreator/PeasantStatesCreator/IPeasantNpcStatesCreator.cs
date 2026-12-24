using Bloodsuckers.Scenarios;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcStaticDataService;

namespace Bloodsuckers.Infrastructure
{
    internal interface IPeasantNpcStatesCreator
    {
        void CreateStates(
            NpcGameConfig npcGameConfig,
            IWayPoint[] patrolPoints,
            NpcView view,
            IThreatPositionProvider playerThreatPositionProvider,
            IFleeDestinationProvider oppositePlayerFleeDestination,
            IPanicController panicController,
            out IdleState idleState,
            out PatrolState patrolState,
            out AlertState alertState,
            out FleeState fleeState);
    }
}