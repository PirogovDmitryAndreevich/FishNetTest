using UnityEngine.Rendering;

namespace Bloodsuckers.Scenarios
{
    public sealed class AlertToIdleTransition : Transition
    {
        private readonly AlertState _alertState;

        public AlertToIdleTransition(
            StateMachine stateMachine,
            IdleState targetState,
            AlertState alertState)
            : base(stateMachine, targetState)
        {
            _alertState = alertState;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.AlertToIdleTransition;

        internal override bool IsNeedTransit()
        {
            return _alertState.IsFinished;
        }
    }
}