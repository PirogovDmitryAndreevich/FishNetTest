using InputReader;
using UnityEngine;

namespace Scenarios
{
    [RequireComponent(typeof(CharacterController), typeof(SimpleInputReader))]
    public sealed class PlayerView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SimpleInputReader _inputReader;
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Transform _cameraFollowTarget;

        public Transform CameraFollowTarget => _cameraFollowTarget;

        public SimpleInputReader InputReader => _inputReader ??
            CashesSimpleInputReader();

        public CharacterController CharacterController => _characterController ??
            CashesCharacterController();        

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
