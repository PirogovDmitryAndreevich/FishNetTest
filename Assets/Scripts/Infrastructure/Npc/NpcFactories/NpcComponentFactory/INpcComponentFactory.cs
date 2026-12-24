using Bloodsuckers.Scenarios;
using Dreams.Features.NpcFieldOfViewSensor;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Features.NpcTriggerObserver;
using UnityEngine;

namespace Bloodsuckers.Infrastructure
{
    internal interface INpcComponentFactory
    {
        IFleeDestinationProvider CreateOppositeFleeDestinationProvider(
            float fleeDistance,
            float sampleDistance,
            int areaMask);

        IPanicController CreatePanicController(
            float startPanicLevel,
            float minPanicLevel,
            float maxPanicLevel,
            float panicIncreaseRate,
            float panicDecreaseRate,
            float panicRecoveryLevel);

        IPlayerDetection CreatePlayerDetection(
            IFieldOfView fieldOfView);

        IThreatPositionProvider CreateThreatPositionProvider(
            ITriggerObserver triggerObserver,
            LayerMask playerLayer);
    }
}