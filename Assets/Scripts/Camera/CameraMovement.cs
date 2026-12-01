using CompanyOfGenerals.Scripts.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyOfGenerals.Scripts.Camera
{
    public class CameraMovement : MonoBehaviour
    {
        [SerializeField, Header("Movement Settings")]
        private float _panSpeed = 25.0f;

        [SerializeField]
        private float _panBorderThickness = 15.0f;

        [SerializeField]
        private bool _useEdgeScrolling = true;

        [SerializeField]
        private Vector2 _mapLimits = new Vector2(50.0f, 50.0f);


        [SerializeField, Header("Zoom Settings")]
        private Transform _camera;

        [SerializeField]
        private float _zoomSpeed = 200.0f;

        [SerializeField]
        private float _minZoomY = 8.0f;

        [SerializeField]
        private float _maxZoomY = 45.0f;

        [SerializeField, Header("Rotation Settings")]
        private float _rotationSpeed = 100.0f;


        [SerializeField]
        private CameraInputListener _inputListener;




        // Game Loop Methods-----------------------------------------------------------------------

        private void Update()
        {
            HandleMovement();
            HandleZoom();
            HandleRotation();
        }

        // Member Methods--------------------------------------------------------------------------

        private void HandleMovement()
        {
            Vector3 moveDirection = Vector3.zero;

            if (_inputListener.MovementInput.x != 0)
            {
                moveDirection.x += _inputListener.MovementInput.x > 0 ? 1 : -1;
            }

            if (_inputListener.MovementInput.y != 0)
            {
                moveDirection.z += _inputListener.MovementInput.y > 0 ? 1 : -1;
            }

            // Mouse on screen ege
            if (_useEdgeScrolling)
            {
                // if (InputSystem.)
                // if (_inputListener.MousePosition != Vector2.zero)
                // {
                //     if (_inputListener.MousePosition.y > Screen.height - _panBorderThickness)
                //     {
                //         moveDirection.y += 1;
                //     }
                //     if (_inputListener.MousePosition.y < _panBorderThickness)
                //     {
                //         moveDirection.y += -1;
                //     }
                //     if (_inputListener.MousePosition.x > Screen.width - _panBorderThickness)
                //     {
                //         moveDirection.x += 1;
                //     }
                //     if (_inputListener.MousePosition.x < _panBorderThickness)
                //     {
                //         moveDirection.x += -1;
                //     }
                    
                // }

                // if (_inputListener.MousePosition.y != 0)
                // {
                    
                // }
            }

            moveDirection.y = 0.0f;
            moveDirection.Normalize();

            Vector3 targetPosition = transform.position + moveDirection * _panSpeed * Time.deltaTime;

            // Clamp within map boundries
            targetPosition.x = Mathf.Clamp(targetPosition.x, -_mapLimits.x, _mapLimits.x);
            targetPosition.z = Mathf.Clamp(targetPosition.z, -_mapLimits.y, _mapLimits.y);

            transform.position = targetPosition;
        }

        private void HandleZoom()
        {
            float scroll = _inputListener.ZoomInput;
            
            // Move the camera forward along its local view angle
            Vector3 zoomDirection = _camera.forward * scroll * _zoomSpeed * Time.deltaTime;
            Vector3 nextPosition = _camera.localPosition + zoomDirection;

            // clamp the height of the camera
            if (nextPosition.y >= _minZoomY && nextPosition.y <= _maxZoomY)
            {
                _camera.localPosition = nextPosition;
            }
        }

        private void HandleRotation()
        {
            // Rotate camera horizontally using Q and E
            float rotateInput = _inputListener.RotateKeys;

            if (rotateInput != 0.0f)
            {
                transform.Rotate(Vector3.up, rotateInput * _rotationSpeed * Time.deltaTime);
            }
        }
    }
}