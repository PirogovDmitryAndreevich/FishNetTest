using UnityEngine;

namespace PlayerMovementer
{
    public static class PlayerMovementComposition
    {
        public static IPlayerMovement Create(Transform transform, CharacterController characterController, float speed, float rotationSpeed, float gravity) =>
            new PlayerMovement(transform, characterController, speed, rotationSpeed, gravity);
    }
}
