using Bloodsuckers.Scenarios;
using Dreams.Features.NpcOppositePlayerFleeDestination;
using Dreams.Features.NpcPanicController;
using Dreams.Features.NpcPatrolWayPoint;
using Dreams.Platform.NpcAssetManagement;
using Dreams.Platform.NpcStaticDataService;
using UnityEngine;
using VContainer;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class PeasantNpcCreator : IPeasantNpcCreator
    {
        private readonly INpcPrefabCreator _npcPrefabCreator;
        private readonly IPeasantNpcComponentCreator _peasantNpcComponentCreator;
        private readonly IPeasantNpcStatesCreator _peasantNpcStatesCreator;
        private readonly IPeasantNpcTransitionsCreator _peasantNpcTransitionsCreator;

        [Inject]
        internal PeasantNpcCreator(
            INpcPrefabCreator npcPrefabCreator,
            IPeasantNpcComponentCreator peasantNpcComponentCreator,
            IPeasantNpcStatesCreator peasantNpcStatesCreator,
            IPeasantNpcTransitionsCreator peasantNpcTransitionsCreator)
        {
            _npcPrefabCreator =
                npcPrefabCreator;

            _peasantNpcComponentCreator =
                peasantNpcComponentCreator;

            _peasantNpcStatesCreator =
                peasantNpcStatesCreator;

            _peasantNpcTransitionsCreator =
                peasantNpcTransitionsCreator;
        }

        public NpcPresenter CreatePeasant(
            NpcGameConfig npcGameConfig,
            Vector3 at,
            IWayPoint[] patrolPoints)
        {
            NpcView view = _npcPrefabCreator.Create(
                AssetPaths.NpcPeasantPrefabPatch,
                at: at);

            view.FieldOfView.Bind(
                npcGameConfig.PlayerLayerMask,
                npcGameConfig.Obstacle);

            _peasantNpcComponentCreator.CreateComponents(
                npcGameConfig,
                view,
                out IPlayerDetection playerDetection,
                out IThreatPositionProvider playerThreatPositionProvider,
                out IFleeDestinationProvider oppositePlayerFleeDestination,
                out IPanicController panicController);

            _peasantNpcStatesCreator.CreateStates(
                npcGameConfig,
                patrolPoints,
                view,
                playerThreatPositionProvider,
                oppositePlayerFleeDestination,
                panicController,
                out IdleState idleState,
                out PatrolState patrolState,
                out AlertState alertState,
                out FleeState fleeState);

            StateMachine stateMachine = new(initialState: idleState);

            _peasantNpcTransitionsCreator.CreateTransitions(
                panicController,
                playerDetection,
                idleState,
                patrolState,
                alertState,
                fleeState,
                stateMachine);

            NpcModel model = new NpcModel();
            NpcPresenter presenter =
                new NpcPresenter(
                model,
                view,
                stateMachine,
                playerThreatPositionProvider,
                panicController);

            return presenter;
        }
    }
}