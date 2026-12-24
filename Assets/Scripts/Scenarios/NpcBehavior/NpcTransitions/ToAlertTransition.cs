namespace Bloodsuckers.Scenarios
{
    public sealed class ToAlertTransition : Transition
    {
        private readonly IPlayerDetection _playerDetection;

        public ToAlertTransition(
            StateMachine stateMachine,
            AlertState targetState,
            IPlayerDetection playerDetection)
            : base(stateMachine, targetState)
        {
            _playerDetection = playerDetection;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.ToAlertTransition;

        internal override bool IsNeedTransit()
        {
            return _playerDetection.IsPlayerDetected;
        }
    }
}