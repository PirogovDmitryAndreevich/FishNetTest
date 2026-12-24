using Dreams.Features.NpcPanicController;

namespace Bloodsuckers.Scenarios
{
    public sealed class ToFleeTransition : Transition
    {
        private readonly IPanicController _panicDetection;

        public ToFleeTransition(
            StateMachine stateMachine,
            FleeState targetState,
            IPanicController panicDetection)
            : base(stateMachine, targetState)
        {
            _panicDetection = panicDetection;
        }

        internal override NpcTransitionsPriority Priority =>
            NpcTransitionsPriority.ToFleeTransition;

        internal override bool IsNeedTransit()
        {
            return _panicDetection.IsPanicked;
        }
    }
}