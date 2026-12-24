using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcNavMeshMovement;

namespace Bloodsuckers.Scenarios
{
    public sealed class ExtractionBloodsState : State
    {
        private readonly IExtractionBloodsCondition _condition;
        private readonly INpcMovement _npcMovement;
        private readonly INpcAnimator _npcAnimator;

        internal bool IsFinished =>_condition.IsFinished;

        public ExtractionBloodsState(
            IExtractionBloodsCondition condition,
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
            _npcAnimator.StartExtractionBlood();
        }

        internal override void Update() =>
            _condition.Update();

        internal override void Exit() => 
            _npcAnimator.StopExtractionBlood();
    }
}