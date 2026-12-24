using Bloodsuckers.Scenarios;
using Dreams.Features.NpcPanicController;
using VContainer;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class PeasantNpcTransitionsCreator : IPeasantNpcTransitionsCreator
    {
        private readonly INpcTransitionFactory _npcTransitionFactory;

        [Inject]
        internal PeasantNpcTransitionsCreator(
            INpcTransitionFactory npcTransitionFactory) =>
            _npcTransitionFactory = npcTransitionFactory;

        public void CreateTransitions(
            IPanicController panicController,
            IPlayerDetection playerDetection,
            IdleState idleState,
            PatrolState patrolState,
            AlertState alertState,
            FleeState fleeState,
            StateMachine stateMachine)
        {
            ToAlertTransition toAlertTransition = _npcTransitionFactory
                .CreateToAlertTransition(
                    stateMachine,
                    alertState,
                    playerDetection);

            AddIdleStateTransitions(
                idleState,
                patrolState,
                stateMachine,
                toAlertTransition);

            AddPatrolStateTransitions(
                idleState,
                patrolState,
                stateMachine,
                toAlertTransition);

            AddAlertStateTransitions(
                panicController,
                idleState,
                alertState,
                fleeState,
                stateMachine);

            AddFleeStateTransitions(
                idleState,
                fleeState,
                stateMachine);
        }

        private void AddIdleStateTransitions(
            IdleState idleState,
            PatrolState patrolState,
            StateMachine stateMachine,
            ToAlertTransition toAlertTransition)
        {
            idleState.AddTransition(toAlertTransition);

            idleState.AddTransition(
                _npcTransitionFactory.CreateIdleToPatrolTransition(
                    stateMachine,
                    patrolState,
                    idleState));
        }

        private void AddPatrolStateTransitions(
            IdleState idleState,
            PatrolState patrolState,
            StateMachine stateMachine,
            ToAlertTransition toAlertTransition)
        {
            patrolState.AddTransition(toAlertTransition);

            patrolState.AddTransition(
                _npcTransitionFactory.CreatePatrolToIdleTransition(
                    stateMachine,
                    idleState,
                    patrolState));
        }

        private void AddAlertStateTransitions(
            IPanicController panicController,
            IdleState idleState,
            AlertState alertState,
            FleeState fleeState,
            StateMachine stateMachine)
        {
            alertState.AddTransition(
                _npcTransitionFactory.CreateToFleeTransition(
                    stateMachine,
                    fleeState,
                    panicController));

            alertState.AddTransition(
                _npcTransitionFactory.CreateAlertToIdleTransition(
                    stateMachine,
                    idleState,
                    alertState));
        }

        private void AddFleeStateTransitions(
            IdleState idleState,
            FleeState fleeState,
            StateMachine stateMachine)
        {
            fleeState.AddTransition(
                _npcTransitionFactory.CreateFleeToIdleTransition(
                    stateMachine,
                    idleState,
                    fleeState));
        }
    }
}