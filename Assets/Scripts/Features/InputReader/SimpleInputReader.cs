using UnityEngine;
using UnityEngine.InputSystem;

namespace InputReader
{
    public class SimpleInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionReference _move;
        [SerializeField] private InputActionReference _look;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }

        private void OnEnable()
        {
            _move.action.Enable();
            _look.action.Enable();
        }

        private void OnDisable()
        {
            _move.action.Disable();
            _look.action.Disable();

            MoveInput = Vector2.zero;
            LookInput = Vector2.zero;
        }

        private void Update()
        {
            MoveInput = _move.action.ReadValue<Vector2>();
            LookInput = _look.action.ReadValue<Vector2>();
        }
    }
}
