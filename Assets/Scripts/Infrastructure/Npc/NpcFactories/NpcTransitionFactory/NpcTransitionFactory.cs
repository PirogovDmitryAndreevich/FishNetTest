using Bloodsuckers.Scenarios;
using BloodTargetComponent;
using Health;
using Dreams.Features.NpcPanicController;

namespace Bloodsuckers.Infrastructure
{
    internal sealed class NpcTransitionFactory : INpcTransitionFactory
    {
        public ToAlertTransition CreateToAlertTransition(
            StateMachine stateMachine,
            AlertState alertState,
            IPlayerDetection playerDetection) =>
            new ToAlertTransition(
                stateMachine,
                alertState,
                playerDetection);

        public IdleToPatrolTransition CreateIdleToPatrolTransition(
            StateMachine stateMachine,
            PatrolState patrolState,
            IdleState idleState) =>
            new IdleToPatrolTransition(
                    stateMachine,
                    patrolState,
                    idleState);

        public PatrolToIdleTransition CreatePatrolToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            PatrolState patrolState) =>
            new PatrolToIdleTransition(
                    stateMachine,
                    idleState,
                    patrolState);

        public ToFleeTransition CreateToFleeTransition(
            StateMachine stateMachine,
            FleeState fleeState,
            IPanicController panicController) =>
            new ToFleeTransition(
                    stateMachine,
                    fleeState,
                    panicController);

        public AlertToIdleTransition CreateAlertToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            AlertState alertState) =>
            new AlertToIdleTransition(
                    stateMachine,
                    idleState,
                    alertState);

        public FleeToIdleTransition CreateFleeToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            FleeState fleeState) =>
            new FleeToIdleTransition(
                    stateMachine,
                    idleState,
                    fleeState);

        public ToExtractionBloodsTransition CreateToExtractionBloodsTransition(
            StateMachine stateMachine,
            ExtractionBloodsState extractionBloodsState,
            IBloodTarget bloodTarget) =>
            new ToExtractionBloodsTransition(
                stateMachine,
                extractionBloodsState,
                bloodTarget);

        public ToShockTransition CreateToShockTransition(
            StateMachine stateMachine,
            ShockState patrolState,
            ExtractionBloodsState extractionState) =>
            new ToShockTransition(
                stateMachine,
                patrolState,
                extractionState);

        public ShockToPatrolTransition CreateShockToPatrolTransition(
            StateMachine stateMachine,
            PatrolState patrolState,
            ShockState shockState) =>
            new ShockToPatrolTransition(
                stateMachine,
                patrolState,
                shockState);

        public ToDeathTransition CreateToDeathTransition(
            StateMachine stateMachine,
            DeathState deathState,
            IBloodTarget bloodTarget,
            IHealthPool healthPool) =>
            new ToDeathTransition(
                stateMachine,
                deathState,
                bloodTarget,
                healthPool);
    }
}