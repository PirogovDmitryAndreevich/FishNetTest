namespace Bloodsuckers.Scenarios
{
    public sealed class IdleToPatrolTransition : Transition
    {
        private readonly IdleState _idleState;

        public IdleToPatrolTransition(StateMachine stateMachine, PatrolState targetState,
            IdleState idleState) : base(stateMachine, targetState)
        {
            _idleState = idleState;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.IdleToPatrolTransition;

        internal override bool IsNeedTransit() =>
            _idleState.IsFinished;
    }
}