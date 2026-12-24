namespace Bloodsuckers.Scenarios
{
    public sealed class ShockToPatrolTransition : Transition
    {
        private readonly ShockState _shockState;

        public ShockToPatrolTransition(
            StateMachine stateMachine,
            PatrolState patrolState,
            ShockState shockState)
            : base(stateMachine, patrolState)
        {
            _shockState = shockState;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.ShockToPatrolTransition;

        internal override bool IsNeedTransit() =>
            _shockState.IsFinished;
    }
}