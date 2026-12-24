using System;

namespace Dreams.Features.NpcAnimatorController
{
    public interface INpcAnimator
    {
        void BindNetworkTriggers(
            Action<int> setTrigger,
            Action<int> resetTrigger);
        void Move();
        void StopMove();
        void Run();
        void StopRunning();
        void StartDeath();
        void StopDeath();
        void StartExtractionBlood();
        void StopExtractionBlood();
        void StartShock();
        void StopShock();
        void Alert();
        void ResetAlert();
    }
}