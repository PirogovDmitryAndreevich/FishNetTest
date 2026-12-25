using Health;
using InputReader;
using System;
using UnityEngine;

namespace Scenarios
{
    [RequireComponent(typeof(CharacterController), typeof(SimpleInputReader), typeof(HealthPool))]
    public sealed class PlayerView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SimpleInputReader _inputReader;
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Transform _cameraFollowTarget;
        [SerializeField] private HealthPool _healthPool;

        public Transform CameraFollowTarget => _cameraFollowTarget;

        public SimpleInputReader InputReader => _inputReader ??
            CashesSimpleInputReader();

        public CharacterController CharacterController => _characterController ??
            CashesCharacterController();

        public HealthPool HealthPool => _healthPool ??
            CashesHealthPool();

        private HealthPool CashesHealthPool()
        {
            _healthPool = GetComponent<HealthPool>();
            return _healthPool;
        }

        private CharacterController CashesCharacterController()
        {
            _characterController = GetComponent<CharacterController>();
            return _characterController;
        }

        private SimpleInputReader CashesSimpleInputReader()
        {
            _inputReader = GetComponent<SimpleInputReader>();
            return _inputReader;
        }
    }
}
