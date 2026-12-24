using System;
using UnityEngine;

namespace Dreams.Features.NpcAnimatorController
{
    [RequireComponent(typeof(Animator))]
    public sealed class NpcAnimator : MonoBehaviour, INpcAnimator
    {
        private static readonly int Walking = Animator.StringToHash("Walking");
        private static readonly int Running = Animator.StringToHash("Running");
        private static readonly int Alerting = Animator.StringToHash("Jump");
        private static readonly int Death = Animator.StringToHash("Death");
        private static readonly int ExtractionBlood = Animator.StringToHash("ExtractionBlood");
        private static readonly int Shook = Animator.StringToHash("Shock");

        private Animator _animator;

        private Action<int> _setNetworkTrigger;
        private Action<int> _resetNetworkTrigger;

        private void Awake() => 
            _animator = GetComponent<Animator>();

        public void BindNetworkTriggers(
            Action<int> setTrigger,
            Action<int> resetTrigger)
        {
            _setNetworkTrigger = setTrigger;
            _resetNetworkTrigger = resetTrigger;
        }

        public void Alert() => 
            SetTrigger(Alerting);

        public void ResetAlert() => 
            ResetTrigger(Alerting);

        public void Move() =>
            _animator.SetBool(Walking, true);

        public void StopMove() =>
            _animator.SetBool(Walking, false);

        public void Run() =>
            _animator.SetBool(Running, true);

        public void StopRunning() =>
            _animator.SetBool(Running, false);

        private void SetTrigger(int hash)
        {
            if (_setNetworkTrigger != null)
                _setNetworkTrigger(hash);
            else
                _animator.SetTrigger(hash);
        }

        private void ResetTrigger(int hash)
        {
            if (_resetNetworkTrigger != null)
                _resetNetworkTrigger(hash);
            else
                _animator.ResetTrigger(hash);
        }

        public void StartDeath() =>
            _animator.SetBool(Death, true);

        public void StopDeath() =>
            _animator.SetBool(Death, false);

        public void StartExtractionBlood() =>
            _animator.SetBool(ExtractionBlood, true);

        public void StopExtractionBlood() =>
            _animator.SetBool(ExtractionBlood, false);

        public void StartShock() =>
            _animator.SetBool(Shook, true);

        public void StopShock() =>
            _animator.SetBool(Shook, false);
    }
}