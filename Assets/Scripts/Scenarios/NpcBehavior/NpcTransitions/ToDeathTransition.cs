using BloodTargetComponent;
using Health;

namespace Bloodsuckers.Scenarios
{
    public sealed class ToDeathTransition : Transition
    {
        private readonly IBloodTarget _bloodTarget;
        private readonly IHealthPool _healthPool;

        public ToDeathTransition(
            StateMachine stateMachine,
            DeathState targetState,
            IBloodTarget bloodTarget,
            IHealthPool healthPool)
            : base(stateMachine, targetState)
        {
            _bloodTarget = bloodTarget;
            _healthPool = healthPool;
        }

        internal override NpcTransitionsPriority Priority => 
            NpcTransitionsPriority.ToDeathTransition;

        internal override bool IsNeedTransit() =>
            _bloodTarget.IsBloodDepleted || _healthPool.IsDeath;
    }
}