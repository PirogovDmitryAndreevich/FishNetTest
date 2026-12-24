using UnityEngine;

namespace PlayerMovementer
{
    public interface IPlayerMovement
    {
        void Move(Vector2 input, Transform cameraTransform);
    }
}
