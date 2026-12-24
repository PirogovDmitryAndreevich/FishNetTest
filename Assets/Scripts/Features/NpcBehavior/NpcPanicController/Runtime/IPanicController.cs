namespace Dreams.Features.NpcPanicController
{
    public interface IPanicController
    {
        bool IsPanicked { get; }

        float PanicLevel { get; }

        void IncreasePanic(float deltaTime);

        void DecreasePanic(float deltaTime);
    }
}