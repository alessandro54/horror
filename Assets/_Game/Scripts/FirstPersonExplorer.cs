using UnityEngine;
using UnityEngine.InputSystem;

namespace NarrativeHorror
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonExplorer : MonoBehaviour
    {
        public Camera viewCamera;
        public Light flashlight;
        [Header("Camera comfort")]
        [Range(0.02f, 0.3f)] public float mouseSensitivity = 0.09f;
        [Range(55f, 95f)] public float fieldOfView = 72f;
        public bool headBob;
        public bool invertY;
        [Header("Movement (metres / second)")]
        public float walkingSpeed = 2.2f;
        public float carefulSpeed = 1.1f;
        public float acceleration = 10f;

        public bool Paused { get; private set; } = true;
        public bool Reading { get; private set; }
        public bool Captured => !Paused && !Reading && Cursor.lockState == CursorLockMode.Locked;
        CharacterController body;
        Vector3 velocity;
        Vector3 eyePosition;
        float verticalVelocity;
        float pitch;
        float stepPhase;
        int ignoreLookUntilFrame;
        bool focused = true;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            eyePosition = viewCamera.transform.localPosition;
            viewCamera.fieldOfView = fieldOfView;
            ReleaseCursor();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                if (Reading) SetReading(false);
                else SetPaused(!Paused);
            }
            viewCamera.fieldOfView = fieldOfView;
            if (!Captured || !focused) { velocity = Vector3.zero; return; }

            // Mouse delta already represents movement since the previous frame.
            var delta = Mouse.current != null && Time.frameCount > ignoreLookUntilFrame
                ? Mouse.current.delta.ReadValue() : Vector2.zero;
            transform.Rotate(0f, delta.x * mouseSensitivity, 0f);
            pitch = Mathf.Clamp(pitch + delta.y * mouseSensitivity * (invertY ? 1f : -1f), -82f, 82f);
            viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            Vector2 input = Vector2.zero;
            if (keyboard != null)
            {
                input.x = ((keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) ? 1 : 0)
                    - ((keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) ? 1 : 0);
                input.y = ((keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) ? 1 : 0)
                    - ((keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) ? 1 : 0);
                if (keyboard.fKey.wasPressedThisFrame && flashlight != null) flashlight.enabled = !flashlight.enabled;
            }
            input = Vector2.ClampMagnitude(input, 1f);
            float speed = keyboard != null && keyboard.leftShiftKey.isPressed ? carefulSpeed : walkingSpeed;
            Vector3 target = (transform.right * input.x + transform.forward * input.y) * speed;
            velocity = Vector3.MoveTowards(velocity, target, acceleration * Time.deltaTime);
            if (body.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity = Mathf.Max(-25f, verticalVelocity - 18f * Time.deltaTime);
            body.Move((velocity + Vector3.up * verticalVelocity) * Time.deltaTime);

            // Opt-in, tiny vertical movement; no camera roll or forced motion blur.
            stepPhase += velocity.magnitude * Time.deltaTime * 4f;
            float bob = headBob && body.isGrounded ? Mathf.Sin(stepPhase) * 0.012f * input.magnitude : 0f;
            viewCamera.transform.localPosition = Vector3.Lerp(viewCamera.transform.localPosition,
                eyePosition + Vector3.up * bob, 1f - Mathf.Exp(-12f * Time.deltaTime));
        }

        public void SetPaused(bool paused)
        {
            Paused = paused;
            if (paused || Reading) ReleaseCursor(); else CaptureCursor();
        }

        public void SetReading(bool reading)
        {
            Reading = reading;
            if (reading || Paused) ReleaseCursor(); else CaptureCursor();
        }

        void CaptureCursor()
        {
            ignoreLookUntilFrame = Time.frameCount + 1;
            Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
        }
        void ReleaseCursor() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        void OnApplicationFocus(bool hasFocus)
        {
            focused = hasFocus;
            if (!hasFocus) SetPaused(true);
        }
        void OnDisable() { ReleaseCursor(); }
    }
}
