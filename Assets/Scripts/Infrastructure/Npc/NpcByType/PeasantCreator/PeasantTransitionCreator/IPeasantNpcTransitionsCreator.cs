using Bloodsuckers.Scenarios;
using Dreams.Features.NpcPanicController;

namespace Bloodsuckers.Infrastructure
{
    internal interface IPeasantNpcTransitionsCreator
    {
        void CreateTransitions(
            IPanicController panicController,
            IPlayerDetection playerDetection,
            IdleState idleState,
            PatrolState patrolState,
            AlertState alertState,
            FleeState fleeState,
            StateMachine stateMachine);
    }
}