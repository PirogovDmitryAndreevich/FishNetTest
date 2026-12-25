namespace Scenarios
{
    public sealed class PlayerModel
    {
        public float Health { get; private set; }
        public float BloodLevel { get; private set; }

        public bool IsAlive { get; private set; }
        public bool IsExtractingBlood { get; private set; }

        public PlayerModel(float health, float bloodLevel, bool isAlive)
        {
            Health = health;
            BloodLevel = bloodLevel;
            IsAlive = isAlive;
        }

        internal void SetHealth(float health) =>
            Health = health;

        internal void SetIsAlive(bool isAlive) =>
            IsAlive = isAlive;

        internal void SetBloodLevel(float bloodLevel) =>
            BloodLevel = bloodLevel;

        internal void SetIsExtractingBlood(bool isExtracting) =>
            IsExtractingBlood = isExtracting;
    }
}
