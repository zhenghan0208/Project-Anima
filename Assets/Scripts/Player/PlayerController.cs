using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(GroundCheck))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float groundAcceleration = 80f;
    public float groundDeceleration = 100f;
    public float airAcceleration = 45f;
    public float airDeceleration = 50f;

    [Header("Jump")]
    public float jumpForce = 18f;
    public float gravity = -35f;
    public float maxFallSpeed = -18f;

    [Header("Better Jump")]
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 3f;

    [Header("Jump Assist")]
    public float coyoteTime = 0.12f;
    private float coyoteCounter;

    [Header("Double Jump")]
    private bool canDoubleJump;

    [Header("Facing")]
    public bool facingRight = true;

    [Header("Ceiling Check")]
    public Transform ceilingCheck;
    public float ceilingRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Knockback")]
    public float knockbackForce = 10f;
    public float knockbackUpForce = 10f;
    public float knockbackRecoverSpeed = 25f;
    private bool isKnockback;
    private float knockbackTimer;

    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.5f;
    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;

    [Header("Stage Clear")]
    public bool isCelebrating;
    public float celebrationJumpInterval = 0.4f;
    private float celebrationTimer;

    public bool IsRespawnLocked { get; private set; }

    private Rigidbody rb;
    private PlayerInput playerInput;
    private GroundCheck groundCheck;
    private Vector3 velocity;
    private PlayerAbility playerAbility;
    private bool isFrozen;
    private bool isReadLocked;
    private PlayerAnimator playerAnimator;
    private InsecticideAbility insecticideAbility;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        groundCheck = GetComponent<GroundCheck>();
        playerAbility = GetComponent<PlayerAbility>();

        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        playerAnimator = GetComponentInChildren<PlayerAnimator>();
        insecticideAbility = GetComponent<InsecticideAbility>();
    }

    void Update()
    {
        if (isCelebrating)
        {
            HandleCelebration();
            return;
        }

        groundCheck.CheckGround();

        UpdateCoyoteTime();

        HandleJump();

        HandleFacing();

        HandleDash();
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            Dash();

            return;
        }

        if (isKnockback)
        {
            knockbackTimer -= Time.fixedDeltaTime;

            velocity.x = Mathf.MoveTowards(velocity.x, 0, knockbackRecoverSpeed * Time.fixedDeltaTime);

            if (knockbackTimer <= 0)
            {
                isKnockback = false;
            }
        }
        else
        {
            HandleMovement();
        }

        CheckCeiling();

        if (!isDashing)
        {
            ApplyGravity();
        }

        velocity.y = Mathf.Max(velocity.y, maxFallSpeed);

        Vector3 finalVelocity = velocity;

        if (groundCheck.CurrentPlatform != null)
        {
            finalVelocity += groundCheck.CurrentPlatform.PlatformVelocity;
        }

        rb.linearVelocity = finalVelocity;
    }

    void HandleMovement()
    {
        if (isDashing)
            return;

        if (isCelebrating)
            return;

        if (isFrozen || isReadLocked)
            return;

        float targetSpeed = playerInput.MoveInput * moveSpeed;

        float acceleration;

        if (groundCheck.IsGrounded)
        {
            acceleration = Mathf.Abs(targetSpeed) > 0.01f ? groundAcceleration : groundDeceleration;
        }
        else
        {
            acceleration = Mathf.Abs(targetSpeed) > 0.01f ? airAcceleration : airDeceleration;
        }

        velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
    }

    public void ApplyKnockback(Vector3 hitPoint, float duration = 0.2f)
    {
        Vector3 direction = (transform.position - hitPoint).normalized;

        direction.y = 0;

        velocity.x = direction.x * knockbackForce;
        velocity.y = knockbackUpForce;

        isKnockback = true;
        knockbackTimer = duration;
    }

    void HandleFacing()
    {
        if (playerInput.MoveInput > 0.01f)
        {
            facingRight = true;
        }
        else if (playerInput.MoveInput < -0.01f)
        {
            facingRight = false;
        }

        Vector3 scale = transform.localScale;

        scale.x = Mathf.Abs(scale.x) * (facingRight ? 1 : -1);

        transform.localScale = scale;

        // Sync facing direction with InsecticideAbility
        if (insecticideAbility != null)
        {
            insecticideAbility.SetFacingDirection(facingRight);
        }
    }

    void HandleJump()
    {
        if (IsRespawnLocked)
            return;

        if (isCelebrating)
            return;

        if (isFrozen || isReadLocked)
            return;

        if (playerInput.JumpPressed)
        {
            if (coyoteCounter > 0f)
            {
                // Normal Jump
                velocity.y = jumpForce;

                coyoteCounter = 0f;

                playerInput.ResetJump();

                PlayJumpSFX();
            }
            else if (playerAbility.hasDoubleJump && canDoubleJump)
            {
                // Double Jump
                velocity.y = jumpForce;

                canDoubleJump = false;

                playerInput.ResetJump();

                if (playerAnimator != null)
                    playerAnimator.PlayDoubleJump();

                PlayJumpSFX();
            }
        }

        if (!playerInput.JumpHeld && velocity.y > 0)
        {
            velocity.y += gravity * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    void PlayJumpSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.jumpSFX);
        }
    }

    void ApplyGravity()
    {
        if (isFrozen)
            return;

        if (velocity.y < 0)
        {
            velocity.y += gravity * fallMultiplier * Time.fixedDeltaTime;
        }
        else
        {
            velocity.y += gravity * Time.fixedDeltaTime;
        }
    }

    void UpdateCoyoteTime()
    {
        if (groundCheck.IsGrounded)
        {
            coyoteCounter = coyoteTime;

            canDoubleJump = true;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }
    }

    void CheckCeiling()
    {
        bool hitCeiling = Physics.CheckSphere(ceilingCheck.position, ceilingRadius, groundLayer);

        if (hitCeiling && velocity.y > 0)
        {
            velocity.y = 0;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawLine(transform.position, transform.position + velocity);

        if (ceilingCheck != null)
        {
            Gizmos.color = Color.cyan;

            Gizmos.DrawWireSphere(ceilingCheck.position, ceilingRadius);
        }
    }

    void HandleDash()
    {
        if (IsRespawnLocked)
            return;

        if (isCelebrating)
            return;

        if (isFrozen || isReadLocked)
            return;

        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (!playerAbility.hasDash)
            return;

        if (!playerInput.DashPressed)
            return;

        if (isDashing)
            return;

        if (dashCooldownTimer > 0)
            return;

        isDashing = true;

        dashTimer = dashDuration;

        dashCooldownTimer = dashCooldown;

        playerInput.ResetDash();

        // Play Dash Animation
        if (playerAnimator != null)
            playerAnimator.PlayDash();
    }

    void Dash()
    {
        dashTimer -= Time.fixedDeltaTime;

        float direction = facingRight ? 1f : -1f;

        velocity.x = direction * dashSpeed;
        velocity.y = 0;

        if (dashTimer <= 0)
        {
            isDashing = false;
        }
    }

    public float GetMoveSpeed()
    {
        return velocity.x;
    }

    public void StartCelebration()
    {
        isCelebrating = true;
        celebrationTimer = 0f;
    }

    void HandleCelebration()
    {
        groundCheck.CheckGround();

        velocity.x = 0f;

        if (groundCheck.IsGrounded && velocity.y <= 0f)
        {
            celebrationTimer -= Time.deltaTime;

            if (celebrationTimer <= 0f)
            {
                velocity.y = jumpForce;
                celebrationTimer = celebrationJumpInterval;
            }
        }
    }

    public void SetFrozen(bool frozen)
    {
        isFrozen = frozen;

        if (frozen)
        {
            velocity.x = 0f;
            velocity.y = 0f;
        }
    }

    public void SetRead(bool locked)
    {
        isReadLocked = locked;

        if (locked)
        {
            velocity.x = 0f;
        }
    }

    public void SetRespawnLocked(bool locked)
    {
        IsRespawnLocked = locked;

        if (playerInput != null)
        {
            playerInput.SetInputLocked(locked);
        }

        if (locked)
        {
            velocity.x = 0f;
            velocity.y = 0f;

            isDashing = false;
            isKnockback = false;
        }
    }
}