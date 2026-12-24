using UnityEngine;

namespace BloodTargetComponent
{
    public sealed class BloodTarget : MonoBehaviour, IBloodTarget
    {
        [SerializeField] private float _startBloodLevel = 100f;
        [SerializeField] private float _minBloodLevel = 0f;
        [SerializeField] private float _maxBloodLevel = 100f;

        public bool IsOccupied { get; private set; }

        public bool IsBloodDepleted =>
            BloodLevel <= _minBloodLevel;

        public float BloodLevel { get; private set; }

        private void Awake()
        {
            BloodLevel = Mathf.Clamp(
                _startBloodLevel,
                _minBloodLevel,
                _maxBloodLevel);
        }

        public bool TryStartExtraction()
        {
            if (IsOccupied || IsBloodDepleted)
                return false;

            IsOccupied = true;
            return true;
        }

        public void StopExtraction()
        {
            IsOccupied = false;
        }

        public float ExtractBlood(float amount)
        {
            if (!IsOccupied || amount <= 0f)
                return 0f;

            float extractedAmount = Mathf.Min(
                amount,
                BloodLevel - _minBloodLevel);

            BloodLevel -= extractedAmount;

            return extractedAmount;
        }
    }
}
