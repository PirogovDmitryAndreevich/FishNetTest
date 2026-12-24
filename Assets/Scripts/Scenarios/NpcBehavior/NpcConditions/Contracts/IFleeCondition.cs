namespace Bloodsuckers.Scenarios
{
    public interface IFleeCondition
    {
        bool IsFinished { get; }

        void Enter();

        void Update();
    }
}