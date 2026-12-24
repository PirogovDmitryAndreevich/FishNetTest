using Bloodsuckers.Scenarios;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Platform.NpcStaticDataService;

namespace Bloodsuckers.Infrastructure
{
    internal interface IPeasantNpcComponentCreator
    {
        void CreateComponents(
            NpcGameConfig npcGameConfig,
            NpcView view,
            out IPlayerDetection playerDetection,
            out IThreatPositionProvider playerThreatPositionProvider,
            out IFleeDestinationProvider oppositePlayerFleeDestination,
            out IPanicController panicController);
    }
}