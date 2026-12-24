namespace Bloodsuckers.Scenarios
{
    public interface IPatrolCondition
    {
        bool IsFinished { get; }

        void Enter();

        void MoveToTarget();

        bool CheckReachedTarget();

        void ReachedTarget();
    }
}