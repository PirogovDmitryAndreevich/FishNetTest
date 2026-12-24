namespace Bloodsuckers.Scenarios
{
    public sealed class FleeToIdleTransition : Transition
    {
        private readonly FleeState _fleeState;

        public FleeToIdleTransition(
            StateMachine stateMachine,
            IdleState idleState,
            FleeState fleeState
            ) : base(stateMachine, idleState)
        {
            _fleeState = fleeState; 
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.FleeToIdleTransition;

        internal override bool IsNeedTransit()
        {
            return _fleeState.IsFinished;
        }
    }
}