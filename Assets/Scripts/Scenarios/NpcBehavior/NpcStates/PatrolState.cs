using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcPanicController;
using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Scenarios
{
    public sealed class PatrolState : State
    {
        private readonly INpcAnimator _animator;
        private readonly IPatrolCondition _condition;
        private readonly IPanicController _panicController;
        private readonly ITimeProvider _timeProvider;

        internal bool IsFinished => _condition.IsFinished;

        public PatrolState(
            INpcAnimator animator,
            IPatrolCondition condition,
            IPanicController panicController,
            ITimeProvider timeProvider)
        {
            _animator = animator;
            _condition = condition;
            _panicController = panicController;
            _timeProvider = timeProvider;
        }

        internal override void Enter()
        {
            _condition.Enter();

            if (_condition.IsFinished)
                return;

            _animator.Move();
            _condition.MoveToTarget();
        }

        internal override void Update()
        {
            _panicController.DecreasePanic(_timeProvider.DeltaTime);

            if (!_condition.CheckReachedTarget())
                return;

            _condition.ReachedTarget();

            if (!_condition.IsFinished)
                _condition.MoveToTarget();
        }

        internal override void Exit() =>
            _animator.StopMove();
    }
}