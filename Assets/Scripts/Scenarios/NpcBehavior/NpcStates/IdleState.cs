using Dreams.Platform.TimeProvider;
using Dreams.Features.NpcPanicController;

namespace Bloodsuckers.Scenarios
{
    public sealed class IdleState : State
    {
        private readonly IIdleCondition _condition;
        private readonly IPanicController _panicController;
        private readonly ITimeProvider _timeProvider;

        internal bool IsFinished =>
            _condition.IsFinished;

        public IdleState(
            IIdleCondition condition,
            IPanicController panicController,
            ITimeProvider timeProvider)
        {
            _condition = condition;
            _panicController = panicController;
            _timeProvider = timeProvider;
        }

        internal override void Enter() =>
            _condition.Enter();

        internal override void Update() =>
            _panicController.DecreasePanic(_timeProvider.DeltaTime);
    }
}