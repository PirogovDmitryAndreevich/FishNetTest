namespace Bloodsuckers.Scenarios
{
    public abstract class Transition
    {
        internal abstract NpcTransitionsPriority Priority { get; }

        protected readonly StateMachine StateMachine;
        protected readonly State TargetState;

        protected Transition(StateMachine stateMachine, State targetState)
        {
            StateMachine = stateMachine;
            TargetState = targetState;
        }

        internal abstract bool IsNeedTransit();

        internal void Transit()
        {
            StateMachine.ChangeState(TargetState);
        }
    }
}