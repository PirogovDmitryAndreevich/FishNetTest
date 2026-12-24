namespace Bloodsuckers.Scenarios
{
    public sealed class ToShockTransition : Transition
    {
        private readonly ExtractionBloodsState _extractionState;

        public ToShockTransition(
            StateMachine stateMachine,
            ShockState shockState,
            ExtractionBloodsState extractionState)
            : base(stateMachine, shockState)
        {
            _extractionState = extractionState;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.ToShockTransition;

        internal override bool IsNeedTransit() =>
            _extractionState.IsFinished;
    }
}