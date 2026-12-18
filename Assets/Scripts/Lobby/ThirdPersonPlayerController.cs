
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 12f;

    [Header("Model Rotation Offset")]
    public Vector3 modelRotationOffset = new Vector3(0f, 90f, 0f);

    [Header("Camera")]
    public Transform cameraTransform;

    [Header("Jump")]
    public float jumpHeight = 2f;
    public float gravity = -25f;

    private CharacterController controller;
    private float verticalVelocity;
    private Vector3 moveDirection;

    private bool controlsLocked;
    private bool blockJumpUntilRelease;

    public float CurrentSpeed { get; private set; }
    public bool HasJumped { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (!controller.enabled)
            return;

        ApplyGravity();
        HandleJump();
        HandleMovement();
    }

    // Dialogue Control Lock
    public void SetControlsLocked(bool locked)
    {
        controlsLocked = locked;

        if (locked)
        {
            CurrentSpeed = 0f;
            moveDirection = Vector3.zero;
        }
        else
        {
            blockJumpUntilRelease = true;
        }
    }

    void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (!controlsLocked)
        {
            horizontal = Input.GetAxisRaw("Horizontal");
            vertical = Input.GetAxisRaw("Vertical");
        }

        Vector3 input = new Vector3(horizontal, 0f, vertical);

        if (input.sqrMagnitude > 1f)
            input.Normalize();

        if (cameraTransform == null)
            return;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        moveDirection = (forward * input.z + right * input.x).normalized;

        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        CurrentSpeed = controlsLocked ? 0f : input.magnitude;

        if (!controlsLocked && moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection) *
                Quaternion.Euler(modelRotationOffset);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    void HandleJump()
    {
        if (blockJumpUntilRelease)
        {
            if (!Input.GetButton("Jump"))
            {
                blockJumpUntilRelease = false;
            }

            return;
        }

        if (controlsLocked)
            return;

        PlayerCarrySystem carrySystem =
            GetComponent<PlayerCarrySystem>();

        if (carrySystem != null && carrySystem.IsCarrying)
            return;

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            HasJumped = true;
            PlayJumpSFX();
        }
    }

    void PlayJumpSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.jumpSFX
            );
        }
    }
}