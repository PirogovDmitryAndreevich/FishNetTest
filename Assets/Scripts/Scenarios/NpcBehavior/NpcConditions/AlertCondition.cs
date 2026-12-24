using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Scenarios
{
    public sealed class AlertCondition : IAlertCondition
    {
        private readonly ITimeProvider _timeProvider;
        private readonly float _duration;
        private float _startTime;

        public bool IsFinished =>
            _timeProvider.CurrentTime >= _startTime + _duration;

        public AlertCondition(ITimeProvider timeProvider, float duration)
        {
            _timeProvider = timeProvider;
            _duration = duration;
        }

        public void Enter()
        {
            _startTime = _timeProvider.CurrentTime;
        }

        public void Update()
        {
        }
    }
}