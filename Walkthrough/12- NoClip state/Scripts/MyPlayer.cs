using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KinematicCharacterController;
using KinematicCharacterController.Examples;
using System.Linq;
using UnityEngine.InputSystem;

namespace KinematicCharacterController.Walkthrough.NoClipState
{
    public class MyPlayer : MonoBehaviour
    {
        public ExampleCharacterCamera OrbitCamera;
        public Transform CameraFollowPoint;
        public MyCharacterController Character;

        [Header("Input Action References")]
        [SerializeField] private InputActionReference moveActionReference;
        [SerializeField] private InputActionReference lookActionReference;
        [SerializeField] private InputActionReference scrollActionReference;
        [SerializeField] private InputActionReference jumpActionReference;
        [SerializeField] private InputActionReference crouchActionReference;
        [SerializeField] private InputActionReference resetZoomActionReference;
        [SerializeField] private InputActionReference noClipActionReference;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;

            // Tell camera to follow transform
            OrbitCamera.SetFollowTransform(CameraFollowPoint);

            // Ignore the character's collider(s) for camera obstruction checks
            OrbitCamera.IgnoredColliders.Clear();
            OrbitCamera.IgnoredColliders.AddRange(Character.GetComponentsInChildren<Collider>());
        }

        private void Update()
        {
            HandleCharacterInput();
        }

        private void LateUpdate()
        {
            HandleCameraInput();
        }

        private void HandleCameraInput()
        {
            // Create the look input vector for the camera
            Vector2 mouseLook = lookActionReference.action.ReadValue<Vector2>();
            Vector3 lookInputVector = new Vector3(mouseLook.x, mouseLook.y, 0f);

            // Prevent moving the camera while the cursor isn't locked
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                lookInputVector = Vector3.zero;
            }

            // Input for zooming the camera (disabled in WebGL because it can cause problems)
            float scrollInput = scrollActionReference.action.ReadValue<float>();
#if UNITY_WEBGL
        scrollInput = 0f;
#endif

            // Apply inputs to the camera
            OrbitCamera.UpdateWithInput(Time.deltaTime, scrollInput, lookInputVector);

            // Handle toggling zoom level
            if (resetZoomActionReference.action.WasPressedThisFrame())
            {
                OrbitCamera.TargetDistance = (OrbitCamera.TargetDistance == 0f) ? OrbitCamera.DefaultDistance : 0f;
            }
        }

        private void HandleCharacterInput()
        {
            PlayerCharacterInputs characterInputs = new PlayerCharacterInputs();

            // Build the CharacterInputs struct
            Vector2 moveVector = moveActionReference.action.ReadValue<Vector2>();
            characterInputs.MoveAxisForward = moveVector.y;
            characterInputs.MoveAxisRight = moveVector.x;
            characterInputs.CameraRotation = OrbitCamera.Transform.rotation;

            InputAction jumpAction = jumpActionReference.action;
            characterInputs.JumpDown = jumpAction.WasPressedThisFrame();
            characterInputs.JumpHeld = jumpAction.IsPressed();

            InputAction crouchAction = crouchActionReference.action;
            characterInputs.CrouchDown = crouchAction.WasPressedThisFrame();
            characterInputs.CrouchUp = crouchAction.WasReleasedThisFrame();
            characterInputs.CrouchHeld = crouchAction.IsPressed();

            characterInputs.NoClipDown = noClipActionReference.action.WasReleasedThisFrame();

            // Apply inputs to character
            Character.SetInputs(ref characterInputs);
        }
    }
}