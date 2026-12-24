namespace Dreams.Platform.TimeProvider
{
    public interface ITimeProvider
    {
        float CurrentTime { get; }

        float DeltaTime { get; }
    }
}