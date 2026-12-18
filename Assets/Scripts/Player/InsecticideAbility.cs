
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsecticideAbility : MonoBehaviour
{
    [Header("Insecticide Settings")]
    public KeyCode useKey = KeyCode.F;
    public float attackRange = 8f;

    [Range(0f, 180f)]
    public float attackAngle = 90f;

    public int damage = 5;

    [Header("Facing Direction")]
    public bool facingRight = true;

    [Header("Animation")]
    public Animator insecticideAnimator;
    public string useAnimationState = "Insecticide";
    public AnimationClip insecticideClip;

    [Header("Insecticide Visual")]
    public SpriteRenderer insecticideSprite;

    private bool hasInsecticide;
    private bool isUsingInsecticide;

    private InsecticideManager manager;
    private Coroutine animationCoroutine;

    void Start()
    {
        // Hide Insecticide Sprite at the beginning
        if (insecticideSprite != null)
        {
            insecticideSprite.enabled = false;
        }
    }

    void Update()
    {
        if (!hasInsecticide || isUsingInsecticide)
            return;

        if (Input.GetKeyDown(useKey))
        {
            UseInsecticide();
        }
    }

    // =========================
    // PICKUP
    // =========================

    public bool TryPickup()
    {
        if (hasInsecticide)
            return false;

        hasInsecticide = true;

        Debug.Log("Press F to use Insecticide!");

        return true;
    }

    public void SetManager(InsecticideManager newManager)
    {
        manager = newManager;
    }

    // =========================
    // FACING DIRECTION
    // =========================

    public void SetFacingDirection(bool isFacingRight)
    {
        facingRight = isFacingRight;
    }

    Vector3 GetAttackDirection()
    {
        return facingRight ? Vector3.right : Vector3.left;
    }

    // =========================
    // USE INSECTICIDE
    // =========================

    void UseInsecticide()
    {
        if (!hasInsecticide || isUsingInsecticide)
            return;

        hasInsecticide = false;
        isUsingInsecticide = true;

        // Enable Insecticide Sprite
        if (insecticideSprite != null)
        {
            insecticideSprite.enabled = true;
        }

        // Play Insecticide Animation
        if (insecticideAnimator != null)
        {
            insecticideAnimator.Play(useAnimationState, 0, 0f);
        }

        // Perform attack
        PerformAttack();

        // Start animation duration
        float duration = insecticideClip != null
            ? insecticideClip.length
            : 1f;

        animationCoroutine = StartCoroutine(
            HideInsecticideAfterAnimation(duration)
        );

        Debug.Log("Insecticide Used!");

        // Start pickup respawn cooldown
        if (manager != null)
        {
            manager.StartRespawnCooldown();
        }
    }

    // =========================
    // ATTACK
    // =========================


    void PerformAttack()
    {
        Vector2 attackDirection = facingRight
            ? Vector2.right
            : Vector2.left;

        // Detect colliders in the XY plane, ignoring Z distance
        Collider[] hitColliders = Physics.OverlapBox(
            transform.position,
            new Vector3(attackRange, attackRange, 100f),
            Quaternion.identity,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        int detectedEnemies = 0;

        foreach (Collider hit in hitColliders)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null || damagedEnemies.Contains(enemy))
                continue;

            Vector2 directionToEnemy =
                (Vector2)(enemy.transform.position - transform.position);

            // Check attack distance using X and Y only
            if (directionToEnemy.sqrMagnitude >
                attackRange * attackRange)
                continue;

            float angle = Vector2.Angle(
                attackDirection,
                directionToEnemy
            );

            // Check attack angle
            if (angle <= attackAngle / 2f)
            {
                damagedEnemies.Add(enemy);
                detectedEnemies++;

                enemy.TakeDamage(damage, transform.position);

                Debug.Log("Insecticide hit: " + enemy.name);
            }
        }

        Debug.Log("Insecticide detected enemies: " + detectedEnemies);
    }

    // =========================
    // HIDE SPRITE AFTER ANIMATION
    // =========================

    IEnumerator HideInsecticideAfterAnimation(float duration)
    {
        yield return new WaitForSeconds(duration);

        if (insecticideSprite != null)
        {
            insecticideSprite.enabled = false;
        }

        isUsingInsecticide = false;
        animationCoroutine = null;
    }

    // =========================
    // ATTACK RANGE GIZMOS
    // =========================

    void OnDrawGizmosSelected()
    {
        Vector3 attackDirection = GetAttackDirection();

        Vector3 leftDirection = Quaternion.Euler(
            0f, 0f, attackAngle / 2f
        ) * attackDirection;

        Vector3 rightDirection = Quaternion.Euler(
            0f, 0f, -attackAngle / 2f
        ) * attackDirection;

        Gizmos.color = Color.green;

        Gizmos.DrawRay(
            transform.position,
            leftDirection * attackRange
        );

        Gizmos.DrawRay(
            transform.position,
            rightDirection * attackRange
        );

        int segments = 30;

        Vector3 previousPoint =
            transform.position + leftDirection * attackRange;

        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(
                attackAngle / 2f,
                -attackAngle / 2f,
                i / (float)segments
            );

            Vector3 direction = Quaternion.Euler(
                0f,
                0f,
                facingRight ? -angle : 180f + angle
            ) * Vector3.right;

            Vector3 currentPoint =
                transform.position + direction * attackRange;

            Gizmos.DrawLine(previousPoint, currentPoint);

            previousPoint = currentPoint;
        }
    }
}