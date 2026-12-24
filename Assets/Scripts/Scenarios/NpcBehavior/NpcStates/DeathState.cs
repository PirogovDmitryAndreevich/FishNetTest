using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcNavMeshMovement;

namespace Bloodsuckers.Scenarios
{
    public sealed class DeathState : State
    {
        private readonly INpcMovement _npcMovement;
        private readonly INpcAnimator _npcAnimator;

        public DeathState(INpcMovement npcMovement, INpcAnimator npcAnimator)
        {
            _npcMovement = npcMovement;
            _npcAnimator = npcAnimator;
        }

        internal override void Enter()
        {
            _npcMovement.Stop();
            _npcAnimator.StartDeath();
        }

        internal override void Update()
        {
        }

        internal override void Exit()
        {
        }
    }
}