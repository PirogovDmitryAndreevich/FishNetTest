using Dreams.Features.NpcFieldOfViewSensor;
using System;

namespace Bloodsuckers.Scenarios
{
    public sealed class PlayerDetector : IPlayerDetection
    {
        private readonly IFieldOfView _fieldOfView;

        public PlayerDetector(IFieldOfView fieldOfView)
        {
            _fieldOfView = fieldOfView ??
                throw new ArgumentNullException(nameof(fieldOfView));
        }

        public bool IsPlayerDetected =>
            _fieldOfView.IsPlayerDetected;
    }
}