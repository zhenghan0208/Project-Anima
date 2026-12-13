
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Heart UI")]
    public GameObject[] hearts;

    [Header("Death Animation")]
    public string deathParameter = "IsDead";

    [Header("Respawn Settings")]
    public float returnSpeed = 4f;
    public float maxReturnSpeed = 44f;
    public float distanceForMaxSpeed = 20f;
    public float graveDuration = 2f;
    public float blinkInterval = 0.25f;

    [Header("Respawn Invincibility")]
    public float invincibilityDuration = 1f;
    private bool isInvincible;

    [Header("Grave")]
    public GameObject gravePrefab;
    private GameObject currentGrave;
    public Vector3 graveOffset = Vector3.zero;
    public int blinkCount = 4;

    private bool isDead;
    public bool IsDead => isDead;

    private PlayerController playerController;
    private PlayerAnimator playerAnimator;
    private Animator animator;
    private Rigidbody rb;

    private Vector3 checkpointPosition;

    private bool originalIsKinematic;
    private bool originalUseGravity;

    private Collider[] playerColliders;
    private bool[] originalColliderStates;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        playerAnimator = GetComponentInChildren<PlayerAnimator>();
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();

        currentHealth = maxHealth;
        checkpointPosition = transform.position;

        if (rb != null)
        {
            originalIsKinematic = rb.isKinematic;
            originalUseGravity = rb.useGravity;
        }

        playerColliders = GetComponentsInChildren<Collider>();
        originalColliderStates = new bool[playerColliders.Length];

        for (int i = 0; i < playerColliders.Length; i++)
        {
            originalColliderStates[i] = playerColliders[i].enabled;
        }

        UpdateHealthUI();

        // Initial animation parameter
        if (animator != null)
        {
            animator.SetBool(deathParameter, false);
        }
    }

    // =========================
    // CHECKPOINT
    // =========================

    public void SetCheckpoint(Vector3 newPosition)
    {
        checkpointPosition = newPosition;
        Debug.Log("New Checkpoint: " + checkpointPosition);
    }

    // =========================
    // DAMAGE
    // =========================

    public void TakeDamage(int damage, Vector3 hitPoint)
    {
        if (isDead || isInvincible)
            return;

        if (playerController != null)
            playerController.ApplyKnockback(hitPoint);

        if (playerAnimator != null)
            playerAnimator.PlayHit();

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
        PlayHurtSFX();

        if (currentHealth <= 0)
            Die();
    }

    // =========================
    // HEAL
    // =========================

    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
    }

    // =========================
    // HEALTH UI
    // =========================

    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].SetActive(i < currentHealth);
        }
    }

    // =========================
    // INSTANT DEATH
    // =========================

    public void Kill()
    {
        if (isDead)
            return;

        currentHealth = 0;
        UpdateHealthUI();

        Die();
    }

    // =========================
    // DEATH
    // =========================

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        PlayDieSFX();

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        // Disable player movement
        if (playerController != null)
            playerController.enabled = false;

        // Stop player physics
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Disable player colliders
        SetPlayerColliders(false);

        // Trigger Death Animation through Animator Transition
        if (animator != null)
            animator.SetBool(deathParameter, true);

        // Wait for the death animation to enter
        yield return null;

        // Return to checkpoint while Death animation loops
        yield return StartCoroutine(ReturnToCheckpoint());

        // Spawn grave at checkpoint
        if (gravePrefab != null)
        {
            currentGrave = Instantiate(
                gravePrefab,
                checkpointPosition + graveOffset,
                Quaternion.identity
            );

            // Blink grave
            for (int i = 0; i < blinkCount; i++)
            {
                currentGrave.SetActive(false);
                yield return new WaitForSeconds(blinkInterval);

                currentGrave.SetActive(true);
                yield return new WaitForSeconds(blinkInterval);
            }

            // Keep grave visible for remaining duration
            float elapsedBlinkTime =
                blinkCount * blinkInterval * 2f;

            float remainingTime =
                Mathf.Max(0f, graveDuration - elapsedBlinkTime);

            if (remainingTime > 0f)
                yield return new WaitForSeconds(remainingTime);

            // Remove grave
            Destroy(currentGrave);
            currentGrave = null;
        }
        else
        {
            yield return new WaitForSeconds(graveDuration);
        }

        // Respawn player
        Respawn();
    }

    // =========================
    // RETURN TO CHECKPOINT
    // =========================

    IEnumerator ReturnToCheckpoint()
    {
        Vector3 targetPosition = checkpointPosition;

        // Calculate distance between death position and checkpoint
        float deathDistance = Vector3.Distance(
            transform.position,
            targetPosition
        );

        // Calculate return speed based on distance
        float speedMultiplier = Mathf.Clamp01(
            deathDistance / distanceForMaxSpeed
        );

        float currentReturnSpeed = Mathf.Lerp(
            returnSpeed,
            maxReturnSpeed,
            speedMultiplier
        );

        Debug.Log(
            "Death Distance: " + deathDistance +
            " | Return Speed: " + currentReturnSpeed
        );

        // Move player towards checkpoint
        while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                currentReturnSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;
    }

    // =========================
    // RESPAWN
    // =========================

    void Respawn()
    {
        transform.position = checkpointPosition;

        if (rb != null)
        {
            rb.position = checkpointPosition;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.useGravity = originalUseGravity;
            rb.isKinematic = originalIsKinematic;
        }

        SetPlayerColliders(true);

        currentHealth = maxHealth;
        UpdateHealthUI();

        // Leave Death animation through Animator Transition
        if (animator != null)
            animator.SetBool(deathParameter, false);

        if (playerController != null)
        {
            playerController.enabled = true;

            // Lock movement abilities during respawn
            playerController.SetRespawnLocked(true);
        }

        isDead = false;

        StartCoroutine(InvincibilityRoutine());

        Debug.Log("Player Respawned!");
    }

    IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;

        Debug.Log("Player is invincible!");

        yield return new WaitForSeconds(invincibilityDuration);

        isInvincible = false;

        // Unlock player movement abilities
        if (playerController != null)
        {
            playerController.SetRespawnLocked(false);
        }

        Debug.Log("Player invincibility ended!");
    }

    // =========================
    // COLLIDER CONTROL
    // =========================

    void SetPlayerColliders(bool state)
    {
        if (playerColliders == null)
            return;

        for (int i = 0; i < playerColliders.Length; i++)
        {
            if (playerColliders[i] != null)
            {
                playerColliders[i].enabled =
                    state ? originalColliderStates[i] : false;
            }
        }
    }

    // =========================
    // AUDIO
    // =========================

    void PlayDieSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.dieSFX
            );
        }
    }

    void PlayHurtSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.hurtSFX
            );
        }
    }
}
