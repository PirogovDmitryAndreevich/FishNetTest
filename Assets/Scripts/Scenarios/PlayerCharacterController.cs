using EnricoBC.ThirdPersonCamera;
using InputReader;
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
        private UnityEngine.CharacterController _characterController;
        private float _verticalVelocity;
        private bool _hasLocalControl;

        private void Awake()
        {
            _characterController = GetComponent<UnityEngine.CharacterController>();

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

            Move();
            RotateCamera();
        }

        private void Move()
        {
            Vector2 input = _inputReader.MoveInput;

            Vector3 forward = Vector3.ProjectOnPlane(
                _cameraTransform.forward, Vector3.up).normalized;

            Vector3 right = Vector3.ProjectOnPlane(
                _cameraTransform.right, Vector3.up).normalized;

            Vector3 direction = forward * input.y + right * input.x;

            direction = Vector3.ClampMagnitude(direction, 1f);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    _rotationSpeed * Time.deltaTime);
            }

            if (_characterController.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            _verticalVelocity += _gravity * Time.deltaTime;

            Vector3 velocity = direction * _moveSpeed;
            velocity.y = _verticalVelocity;

            _characterController.Move(velocity * Time.deltaTime);
        }

        private void RotateCamera()
        {
            Vector2 lookInput = _inputReader.LookInput;

            _camera.UpdateCamera(lookInput.x, lookInput.y);
        }
    }
}
