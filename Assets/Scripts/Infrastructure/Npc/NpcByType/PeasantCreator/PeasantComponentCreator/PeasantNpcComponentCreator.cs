using Bloodsuckers.Scenarios;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Platform.NpcStaticDataService;
using UnityEngine.AI;
using VContainer;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class PeasantNpcComponentCreator : IPeasantNpcComponentCreator
    {
        private const float SampleDistance = 2f;
        private const string WalkableAreaName = "Walkable";

        private readonly INpcComponentFactory _npcComponentFactory;

        [Inject]
        internal PeasantNpcComponentCreator(
            INpcComponentFactory npcComponentFactory) =>
            _npcComponentFactory = npcComponentFactory;

        public void CreateComponents(
            NpcGameConfig npcGameConfig,
            NpcView view,
            out IPlayerDetection playerDetection,
            out IThreatPositionProvider playerThreatPositionProvider,
            out IFleeDestinationProvider oppositePlayerFleeDestination,
            out IPanicController panicController)
        {
            playerDetection = _npcComponentFactory
                .CreatePlayerDetection(view.FieldOfView);

            playerThreatPositionProvider = _npcComponentFactory
                .CreateThreatPositionProvider(
                    view.TriggerObserver,
                    npcGameConfig.PlayerLayerMask);

            oppositePlayerFleeDestination = _npcComponentFactory
                .CreateOppositeFleeDestinationProvider(
                    npcGameConfig.FleeDistance,
                    SampleDistance,
                    1 << NavMesh.GetAreaFromName(WalkableAreaName));

            panicController = _npcComponentFactory
                .CreatePanicController(
                    npcGameConfig.MinPanicLevel,
                    npcGameConfig.MinPanicLevel,
                    npcGameConfig.MaxPanicLevel,
                    npcGameConfig.PanicIncreaseRate,
                    npcGameConfig.PanicDecreaseRate,
                    npcGameConfig.PanicRecoveryLevel);
        }
    }
}