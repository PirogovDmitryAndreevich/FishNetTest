using BloodTargetComponent;

namespace Bloodsuckers.Scenarios
{
    public sealed class ExtractionBloodsCondition : IExtractionBloodsCondition
    {
        private readonly IBloodTarget _bloodTarget;

        public bool IsFinished { get; private set; }
        public bool IsBloodDepleted => _bloodTarget.IsBloodDepleted;

        public ExtractionBloodsCondition(IBloodTarget bloodTarget)
        {
            _bloodTarget = bloodTarget;
        }

        public void Enter()
        {
            IsFinished = false;
        }

        public void Update()
        {
            if (!_bloodTarget.IsOccupied)
                IsFinished = true;
        }
    }
}