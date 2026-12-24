using UnityEngine;

namespace PlayerMovementer
{
    internal sealed class PlayerMovement : IPlayerMovement
    {
        private readonly Transform _transform;
        private readonly CharacterController _characterController;
        private readonly float _moveSpeed;
        private readonly float _rotationSpeed;
        private readonly float _gravity;

        private float _verticalVelocity;

        internal PlayerMovement(
            Transform transform,
            CharacterController characterController,
            float moveSpeed,
            float rotationSpeed,
            float gravity)
        {
            _transform = transform;
            _characterController = characterController;
            _moveSpeed = moveSpeed;
            _rotationSpeed = rotationSpeed;
            _gravity = gravity;
        }

        public void Move(Vector2 input, Transform cameraTransform)
        {
            Vector3 direction = CalculateMovementDirection(input, cameraTransform);

            RotateTowardsMovement(direction);
            CalculateVerticalVelocity();
            ApplyMovement(direction);
        }

        private Vector3 CalculateMovementDirection(
            Vector2 input, Transform cameraTransform)
        {
            Vector3 forward = Vector3.ProjectOnPlane(
                cameraTransform.forward, Vector3.up).normalized;

            Vector3 right = Vector3.ProjectOnPlane(
                cameraTransform.right, Vector3.up).normalized;

            Vector3 direction = forward * input.y + right * input.x;

            return Vector3.ClampMagnitude(direction, 1f);
        }

        private void RotateTowardsMovement(Vector3 direction)
        {
            if (direction.sqrMagnitude <= 0.001f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            _transform.rotation = Quaternion.Slerp(
                _transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime);
        }

        private void CalculateVerticalVelocity()
        {
            if (_characterController.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            _verticalVelocity += _gravity * Time.deltaTime;
        }

        private void ApplyMovement(Vector3 direction)
        {
            Vector3 velocity = direction * _moveSpeed;
            velocity.y = _verticalVelocity;

            _characterController.Move(velocity * Time.deltaTime);
        }
    }
}
