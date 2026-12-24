using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcNavMeshMovement;

namespace Bloodsuckers.Scenarios
{
    public sealed class ShockState : State
    {
        private readonly IShockCondition _condition;
        private readonly INpcMovement _npcMovement;
        private readonly INpcAnimator _npcAnimator;

        internal bool IsFinished => _condition.IsFinished;

        public ShockState(
            IShockCondition condition,
            INpcMovement npcMovement,
            INpcAnimator npcAnimator)
        {
            _condition = condition;
            _npcMovement = npcMovement;
            _npcAnimator = npcAnimator;
        }

        internal override void Enter()
        {
            _condition.Enter();
            _npcMovement.Stop();
            _npcAnimator.StartShock();
        }

        internal override void Exit() => 
            _npcAnimator.StopShock();
    }
}