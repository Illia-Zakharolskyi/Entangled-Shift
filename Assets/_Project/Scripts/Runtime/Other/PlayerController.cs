// UnityEngine using directives
// Project Common using directives
using EntangledShift.Runtime.Bootstrap;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;


namespace EntangledShift.Runtime.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Settings")]
        [SerializeField] private float forwardSpeed = 5f;
        [SerializeField] private float backwardSpeed = 3f;
        [SerializeField] private float strafeSpeed = 4f;
        [SerializeField] private float jumpForce = 6f;

        [Header("References Settings")]
        [SerializeField] private AudioClip _walkClip;
        [SerializeField] private float _delay = 0.3f;
        [SerializeField] private VisualEffect _effect;
        [SerializeField] private float _delayBetweenStepsEffect = 0.75f;

        [Header("SphereCast Settings")]
        [SerializeField] private float sphereCastRadius = 0.5f;
        [SerializeField] private float sphereCastDistance = 0.3f;

        [Header("Layers Settings")]
        [SerializeField] private LayerMask groundLayer;

        private Rigidbody rb;
        private Actions _action;
        private const string EventName = "OnStep";
        private float _lastStepTime = -999f; // so the first step will work

        // Lifecycle Methods
        private void Awake()
        {
            if (!TryGetComponent(out rb))
            {
                Debug.LogError("Rigidbody component is missing on the player object.");
                return;
            }
            rb.freezeRotation = true;
            _action = new Actions();
        }

        private void OnEnable()
        {
            _action.Enable();
            _action.Player.Jump.performed += Jump;
        }

        private void FixedUpdate()
        {
            bool isGrounded = IsGrounded();

            Vector2 move = _action.Player.Move.ReadValue<Vector2>();

            float x = move.x;
            float z = move.y;

            float speedZ = z > 0 ? forwardSpeed : backwardSpeed;

            if (x != 0 || z != 0)
            {
                if (Time.time - _lastStepTime > _delayBetweenStepsEffect)
                {
                    _lastStepTime = Time.time;
                    _effect.SendEvent(EventName);
                }

                if (AudioController.Instance && !AudioController.Instance.SFXLooped)
                {
                    AudioController.Instance.PlaySFXLoop(_walkClip, _delay);
                }
            }
            else
            {
                if (AudioController.Instance)
                    AudioController.Instance.StopSFXLoop();
            }

            Vector3 movement = new(x * strafeSpeed, 0, z * speedZ);
            movement = transform.TransformDirection(movement);

            rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);
        }

        private void OnDisable()
        {
            _action.Player.Jump.performed -= Jump;
            _action.Disable();
        }

        // Functional Methods
        private void Jump(InputAction.CallbackContext context)
        {
            if (IsGrounded())
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            }
        }
        private bool IsGrounded()
        {
            return Physics.SphereCast(transform.position, sphereCastRadius, Vector3.down, out _, sphereCastDistance, groundLayer);
        }
    }
}