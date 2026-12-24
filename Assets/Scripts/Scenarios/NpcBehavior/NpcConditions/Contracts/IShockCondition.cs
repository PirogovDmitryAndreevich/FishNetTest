namespace Bloodsuckers.Scenarios
{
    public interface IShockCondition
    {
        bool IsFinished { get; }

        void Enter();
    }
}