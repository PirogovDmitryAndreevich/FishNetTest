using UnityEngine;

namespace Dreams.Features.NpcPanicController
{
    public sealed class PanicController : IPanicController
    {
        private readonly float _minPanicLevel;
        private readonly float _maxPanicLevel;
        private readonly float _panicIncreaseRate;
        private readonly float _panicDecreaseRate;
        private readonly float _panicRecoveryLevel;

        public bool IsPanicked { get; private set; }

        public float PanicLevel { get; private set; }

        public PanicController(
            float startPanicLevel, float minPanicLevel,
            float maxPanicLevel, float panicIncreaseRate,
            float panicDecreaseRate, float panicRecoveryLevel)
        {
            _minPanicLevel = minPanicLevel;
            _maxPanicLevel = maxPanicLevel;
            _panicIncreaseRate = panicIncreaseRate;
            _panicDecreaseRate = panicDecreaseRate;
            _panicRecoveryLevel = panicRecoveryLevel;

            PanicLevel = Mathf.Clamp(
                startPanicLevel,
                _minPanicLevel,
                _maxPanicLevel);

            IsPanicked = PanicLevel >= _maxPanicLevel;
        }

        public void IncreasePanic(float deltaTime)
        {
            PanicLevel = Mathf.MoveTowards(
                PanicLevel,
                _maxPanicLevel,
                _panicIncreaseRate * deltaTime);

            UpdatePanicState();
        }

        public void DecreasePanic(float deltaTime)
        {
            PanicLevel = Mathf.MoveTowards(
                PanicLevel,
                _minPanicLevel,
                _panicDecreaseRate * deltaTime);

            UpdatePanicState();
        }

        private void UpdatePanicState()
        {
            if (!IsPanicked && PanicLevel >= _maxPanicLevel)
            {
                IsPanicked = true;
                return;
            }

            if (IsPanicked && PanicLevel <= _panicRecoveryLevel)
                IsPanicked = false;
        }
    }
}