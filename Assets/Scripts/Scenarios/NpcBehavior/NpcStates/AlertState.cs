using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcPanicController;
using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Scenarios
{
    public sealed class AlertState : State
    {
        private readonly INpcAnimator _animator;
        private readonly INpcMovement _movement;
        private readonly IAlertCondition _condition;
        private readonly IPanicController _panicController;
        private readonly ITimeProvider _timeProvider;

        internal bool IsFinished => _condition.IsFinished;

        public AlertState(INpcAnimator animator, INpcMovement movement,
            IAlertCondition condition, IPanicController panicController,
            ITimeProvider timeProvider)
        {
            _animator = animator;
            _movement = movement;
            _condition = condition;
            _panicController = panicController;
            _timeProvider = timeProvider;
        }

        internal override void Enter()
        {
            _movement.Stop();
            _animator.StopMove();

            _animator.Alert();
            _condition.Enter();
        }

        internal override void Update()
        {
            _panicController.IncreasePanic(_timeProvider.DeltaTime);
            _condition.Update();
        }

        internal override void Exit() =>
            _animator.ResetAlert();
    }
}