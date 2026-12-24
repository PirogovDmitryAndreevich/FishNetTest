namespace BloodTargetComponent
{
    public interface IBloodTarget
    {
        bool IsOccupied { get; }
        bool IsBloodDepleted { get; }
        float BloodLevel { get; }

        bool TryStartExtraction();
        void StopExtraction();
        float ExtractBlood(float amount);
    }
}
