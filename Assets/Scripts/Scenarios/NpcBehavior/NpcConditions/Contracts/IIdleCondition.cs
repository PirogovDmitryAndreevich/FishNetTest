namespace Bloodsuckers.Scenarios
{
    public interface IIdleCondition
    {
        bool IsFinished { get; }

        void Enter();
    }
}