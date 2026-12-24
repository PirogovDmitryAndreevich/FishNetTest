namespace Health
{
    public interface IHealthPool
    {
        float Health { get; }
        bool IsDeath { get; }

        void TakeDamage(float amount);
        void Restore(float amount);
    }
}