using UnityEngine;

namespace Health
{
    public sealed class HealthPool : MonoBehaviour, IHealthPool
    {
        [SerializeField] private float _startHealth = 100f;
        [SerializeField] private float _maxHealth = 100f;

        public float Health { get; private set; }

        public bool IsDeath => Health <= 0f;

        private void Awake()
        {
            Health = Mathf.Clamp(_startHealth, 0f, _maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (IsDeath || amount <= 0f)
                return;

            Health = Mathf.Max(0f, Health - amount);
        }

        public void Restore(float amount)
        {
            if (IsDeath || amount <= 0f)
                return;

            Health = Mathf.Min(_maxHealth, Health + amount);
        }
    }
}