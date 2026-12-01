using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyOfGenerals.Scripts.Input
{
    public class CameraInputListener : MonoBehaviour
    {
        private InputSystem_Actions _inputSystem;


        private InputAction _movementAction;
        private InputAction _lookAction;
        private InputAction _rotateAction;
        private InputAction _zoomAction;



        // Game Loop Methods-----------------------------------------------------------------------

        private void Start()
        {
            _inputSystem = new InputSystem_Actions();
            _inputSystem.Enable();

            _movementAction = _inputSystem.Camera.Move;
            // _lookAction = _inputSystem.Camera.LookModified;
            _rotateAction = _inputSystem.Camera.Rotate;
            _zoomAction = _inputSystem.Camera.LookModified;
        }

        private void OnDestroy()
        {
            _inputSystem.Disable();
            _inputSystem.Dispose();
        }

        // Member Methods--------------------------------------------------------------------------

        // Getters and Setters---------------------------------------------------------------------

        public Vector2 MovementInput
        {
            get
            {
                return new Vector2(_movementAction.ReadValue<Vector2>().x, _movementAction.ReadValue<Vector2>().y);
            }
        }

        // public Vector2 MousePosition
        // {
        //     get
        //     {
        //         return new Vector2(_lookAction.ReadValue<Vector2>().x, _lookAction.ReadValue<Vector2>().y);
        //     }
        // }

        public float RotateKeys
        {
            get
            {
                return _rotateAction.ReadValue<float>();
            }
        }

        public float ZoomInput
        {
            get
            {
                return _zoomAction.ReadValue<float>();
            }
        }
    }
}