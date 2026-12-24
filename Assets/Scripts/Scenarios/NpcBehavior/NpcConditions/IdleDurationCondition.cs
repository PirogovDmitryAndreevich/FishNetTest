using System;
using Dreams.Platform.TimeProvider;

namespace Bloodsuckers.Scenarios
{
    public sealed class IdleDurationCondition : IIdleCondition
    {
        private readonly float _duration;
        private readonly ITimeProvider _timeProvider;
        private float _startTime;

        public bool IsFinished =>
            _timeProvider.CurrentTime >= _startTime + _duration;

        public IdleDurationCondition(ITimeProvider timeProvider,
            float duration)
        {
            _timeProvider = timeProvider ??
                throw new ArgumentNullException(nameof(timeProvider));

            if (duration < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(duration),
                    duration,
                    "[IdleDurationCondition] Idle duration cannot be negative. Expected a value greater than or equal to 0.");
            }

            _duration = duration;
        }

        public void Enter() =>
            _startTime = _timeProvider.CurrentTime;
    }
}