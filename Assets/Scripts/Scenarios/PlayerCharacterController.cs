using EnricoBC.ThirdPersonCamera;
using InputReader;
using PlayerMovementer;
using System;
using UnityEngine;

namespace Scenarios
{
    public sealed class PlayerCharacterController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SimpleInputReader _inputReader;
        [SerializeField] private Transform _cameraFollowTarget;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 10f;

        [Header("Gravity")]
        [SerializeField] private float _gravity = -20f;

        private ThirdPersonCamera _camera;
        private Transform _cameraTransform;
        private IPlayerMovement _playerMovement;
        private UnityEngine.CharacterController _characterController;
        private float _verticalVelocity;
        private bool _hasLocalControl;

        private void Awake()
        {
            _characterController = GetComponent<UnityEngine.CharacterController>();

            _playerMovement = PlayerMovementComposition.Create(
                transform,
                _characterController,
                _moveSpeed,
                _rotationSpeed,
                _gravity);

            _inputReader.enabled = false;
        }

        public void SetLocalControl(bool enabled)
        {
            if (!enabled)
            {
                _inputReader.enabled = false;

                if (!_hasLocalControl)
                    return;

                _hasLocalControl = false;
                _camera.ClearFollowTarget();
                _camera.enabled = false;

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                return;
            }

            Camera mainCamera = Camera.main;

            if (mainCamera == null)
                throw new InvalidOperationException("Main Camera not found.");

            _camera = mainCamera.GetComponent<ThirdPersonCamera>();

            if (_camera == null)
                throw new InvalidOperationException(
                    "ThirdPersonCamera component not found on Main Camera.");

            _camera.SetFollowTarget(_cameraFollowTarget);
            _camera.enabled = true;

            _cameraTransform = mainCamera.transform;

            _hasLocalControl = true;
            _inputReader.enabled = true;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (!_hasLocalControl)
                return;

            _playerMovement.Move(
                _inputReader.MoveInput,
                _cameraTransform);

            RotateCamera();
        }

        private void RotateCamera()
        {
            Vector2 lookInput = _inputReader.LookInput;

            _camera.UpdateCamera(lookInput.x, lookInput.y);
        }
    }
}
