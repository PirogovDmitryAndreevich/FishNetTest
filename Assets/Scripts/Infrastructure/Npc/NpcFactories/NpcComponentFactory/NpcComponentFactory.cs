using Bloodsuckers.Scenarios;
using Dreams.Features.NpcFieldOfViewSensor;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Features.NpcTriggerObserver;
using UnityEngine;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcComponentFactory : INpcComponentFactory
    {
        public IPlayerDetection CreatePlayerDetection(
            IFieldOfView fieldOfView) =>
            new PlayerDetector(fieldOfView);

        public IThreatPositionProvider CreateThreatPositionProvider(
            ITriggerObserver triggerObserver,
            LayerMask playerLayer) =>
            new PlayerThreatPositionProvider(
                triggerObserver,
                playerLayer);

        public IFleeDestinationProvider CreateOppositeFleeDestinationProvider(
            float fleeDistance,
            float sampleDistance,
            int areaMask) =>
            new OppositePlayerFleeDestination(
                fleeDistance,
                sampleDistance,
                areaMask);

        public IPanicController CreatePanicController(
            float startPanicLevel,
            float minPanicLevel,
            float maxPanicLevel,
            float panicIncreaseRate,
            float panicDecreaseRate,
            float panicRecoveryLevel) =>
            new PanicController(
                startPanicLevel,
                minPanicLevel,
                maxPanicLevel,
                panicIncreaseRate,
                panicDecreaseRate,
                panicRecoveryLevel);
    }
}