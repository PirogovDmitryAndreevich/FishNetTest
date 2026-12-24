using UnityEngine;

namespace Dreams.Platform.TimeProvider
{
    public sealed class UnityTimeProvider : ITimeProvider
    {
        public float CurrentTime => Time.time;

        public float DeltaTime => Time.deltaTime;
    }
}
