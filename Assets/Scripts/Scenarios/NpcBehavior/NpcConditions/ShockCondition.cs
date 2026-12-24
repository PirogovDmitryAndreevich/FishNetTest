using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Scenarios
{
    public sealed class ShockCondition : IShockCondition
    {
        private readonly ITimeProvider _timeProvider;
        private readonly float _duration;

        private float _endTime;

        public bool IsFinished => _timeProvider.CurrentTime >= _endTime;

        public ShockCondition(ITimeProvider timeProvider, float duration)
        {
            _timeProvider = timeProvider;
            _duration = duration;
        }

        public void Enter()
        {
            _endTime = _timeProvider.CurrentTime + _duration;
        }
    }
}