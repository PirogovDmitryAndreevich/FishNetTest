namespace Bloodsuckers.Scenarios
{
    public sealed class PatrolToIdleTransition : Transition
    {
        private readonly PatrolState _patrolState;

        public PatrolToIdleTransition(
            StateMachine stateMachine,
            IdleState targetState,
            PatrolState patrolState)
            : base(stateMachine, targetState)
        {
            _patrolState = patrolState;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.PatrolToIdleTransition;

        internal override bool IsNeedTransit()
        {
            return _patrolState.IsFinished;
        }
    }
}