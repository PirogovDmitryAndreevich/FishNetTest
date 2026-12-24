namespace Bloodsuckers.Scenarios
{
    public interface IExtractionBloodsCondition
    {
        bool IsFinished { get; }

        bool IsBloodDepleted { get; }

        void Enter();

        void Update();
    }
}