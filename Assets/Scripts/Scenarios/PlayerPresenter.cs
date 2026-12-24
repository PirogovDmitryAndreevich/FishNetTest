using EnricoBC.ThirdPersonCamera;
using PlayerMovementer;
using System;
using UnityEngine;

namespace Scenarios
{
    public sealed class PlayerPresenter
    {
        private readonly PlayerView _view;
        private readonly IPlayerMovement _movement;

        private ThirdPersonCamera _camera;
        private Transform _cameraTransform;

        private bool _hasLocalControl;

        public PlayerPresenter(
            PlayerView view,
            IPlayerMovement movement)
        {
            _view = view;
            _movement = movement;
        }

        public PlayerView View => _view;

        public void SetLocalControl(bool enabled)
        {
            if (_hasLocalControl == enabled)
                return;

            if (!enabled)
            {
                _view.InputReader.enabled = false;

                if (_camera != null)
                {
                    _camera.ClearFollowTarget();
                    _camera.enabled = false;
                    _camera = null;
                    _cameraTransform = null;
                }

                _hasLocalControl = false;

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

            _camera.SetFollowTarget(_view.CameraFollowTarget);
            _camera.enabled = true;

            _cameraTransform = mainCamera.transform;

            _view.InputReader.enabled = true;

            _hasLocalControl = true;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Update()
        {
            if (!_hasLocalControl)
                return;

            _movement.Move(
                _view.InputReader.MoveInput,
                _cameraTransform);

            _camera.UpdateCamera(
                _view.InputReader.LookInput.x,
                _view.InputReader.LookInput.y);
        }
    }
}
