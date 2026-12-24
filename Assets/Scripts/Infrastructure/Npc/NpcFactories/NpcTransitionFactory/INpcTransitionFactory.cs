using Bloodsuckers.Scenarios;
using BloodTargetComponent;
using Health;
using Dreams.Features.NpcPanicController;

namespace Bloodsuckers.Infrastructure
{
    internal interface INpcTransitionFactory
    {
        AlertToIdleTransition CreateAlertToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            AlertState alertState);

        FleeToIdleTransition CreateFleeToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            FleeState fleeState);

        IdleToPatrolTransition CreateIdleToPatrolTransition(
            StateMachine stateMachine,
            PatrolState patrolState,
            IdleState idleState);

        PatrolToIdleTransition CreatePatrolToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            PatrolState patrolState);

        ToAlertTransition CreateToAlertTransition(
            StateMachine stateMachine,
            AlertState alertState, 
            IPlayerDetection playerDetection);

        ToFleeTransition CreateToFleeTransition(
            StateMachine stateMachine,
            FleeState fleeState,
            IPanicController panicController);

        ToExtractionBloodsTransition CreateToExtractionBloodsTransition(
            StateMachine stateMachine,
            ExtractionBloodsState extractionBloodsState,
            IBloodTarget bloodTarget);

        ToShockTransition CreateToShockTransition(
            StateMachine stateMachine,
            ShockState patrolState,
            ExtractionBloodsState extractionState);

        ShockToPatrolTransition CreateShockToPatrolTransition(
            StateMachine stateMachine,
            PatrolState patrolState,
            ShockState shockState);

        public ToDeathTransition CreateToDeathTransition(
            StateMachine stateMachine,
            DeathState deathState,
            IBloodTarget bloodTarget,
            IHealthPool healthPool);
    }
}