using Dreams.Features.NpcAnimatorController;

namespace Bloodsuckers.Scenarios
{
    public sealed class FleeState : State
    {
        private readonly INpcAnimator _animator;
        private readonly IFleeCondition _condition;

        internal bool IsFinished =>
            _condition.IsFinished;

        public FleeState(INpcAnimator animator, IFleeCondition condition)
        {
            _animator = animator;
            _condition = condition;
        }

        internal override void Enter()
        {
            _animator.Run();
            _condition.Enter();
        }

        internal override void Update() => 
            _condition.Update();

        internal override void Exit() =>
            _animator.StopRunning();
    }
}