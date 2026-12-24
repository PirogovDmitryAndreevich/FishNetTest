namespace Bloodsuckers.Scenarios
{
    public interface IAlertCondition
    {
        bool IsFinished { get; }

        void Enter();

        void Update();
    }
}