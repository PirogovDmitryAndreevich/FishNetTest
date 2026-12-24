using BloodTargetComponent;

namespace Bloodsuckers.Scenarios
{
    public sealed class ToExtractionBloodsTransition : Transition
    {
        private readonly IBloodTarget _bloodTarget;

        public ToExtractionBloodsTransition(
            StateMachine stateMachine,
            ExtractionBloodsState targetState,
            IBloodTarget bloodTarget)
            : base(stateMachine, targetState)
        {
            _bloodTarget = bloodTarget;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.ToExtractionBloodsTransition;

        internal override bool IsNeedTransit() =>
            _bloodTarget.IsOccupied;
    }
}