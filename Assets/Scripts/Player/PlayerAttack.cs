
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Enemy Attack")]
    public Transform enemyAttackPoint;
    public float enemyAttackRadius = 1f;
    public LayerMask enemyLayer;

    [Header("Ground Attack")]
    public Transform groundAttackPoint;
    public float groundAttackRadius = 1f;
    public LayerMask groundLayer;

    [Header("Cooldown")]
    public float attackCooldown = 0.3f;

    private PlayerAbility playerAbility;
    private PlayerAnimator playerAnimator;
    private PlayerController playerController;
    private PlayerHealth playerHealth;

    private float attackTimer;

    void Start()
    {
        playerAbility = GetComponent<PlayerAbility>();
        playerAnimator = GetComponentInChildren<PlayerAnimator>();
        playerController = GetComponentInParent<PlayerController>();
        playerHealth = GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth = GetComponentInChildren<PlayerHealth>();
        }

        if (playerController == null)
        {
            playerController = GetComponentInChildren<PlayerController>();
        }

        if (playerController == null)
        {
            Debug.LogError("PlayerAttack: PlayerController not found!", this);
        }
    }

    void Update()
    {
        if (playerHealth == null || playerHealth.IsDead)
            return;

        attackTimer -= Time.deltaTime;

        if (playerAbility == null || !playerAbility.hasWeapon)
            return;

        if (Input.GetMouseButtonDown(0) && attackTimer <= 0f)
        {
            Attack();
        }
    }

    void Attack()
    {
        if (playerHealth == null || playerHealth.IsDead)
            return;

        // Extra protection
        if (playerController == null || playerController.IsRespawnLocked)
            return;

        attackTimer = attackCooldown;

        // Play attack animation
        if (playerAnimator != null)
        {
            playerAnimator.PlayAttack();
        }

        // Play attack sound
        PlayAttackSFX();

        // =========================
        // Enemy Attack
        // =========================

        if (enemyAttackPoint != null)
        {
            Collider[] enemyHits = Physics.OverlapSphere(
                enemyAttackPoint.position,
                enemyAttackRadius,
                enemyLayer
            );

            foreach (Collider hit in enemyHits)
            {
                EnemyHealth enemyHealth =
                    hit.GetComponentInParent<EnemyHealth>();

                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(1, transform.position);
                }
            }
        }

        // =========================
        // Ground / Environment Attack
        // =========================

        if (groundAttackPoint != null)
        {
            Collider[] groundHits = Physics.OverlapSphere(
                groundAttackPoint.position,
                groundAttackRadius,
                groundLayer
            );

            foreach (Collider hit in groundHits)
            {
                // Breakable Block
                BreakableBlock breakableBlock =
                    hit.GetComponentInParent<BreakableBlock>();

                if (breakableBlock != null)
                {
                    breakableBlock.TakeDamage(1);
                }

                // L Shape Obstacle
                LShapeObstacle lShapeObstacle =
                    hit.GetComponentInParent<LShapeObstacle>();

                if (lShapeObstacle != null)
                {
                    lShapeObstacle.Hit(hit);
                }

                // Ice Prison
                IcePrison icePrison =
                    hit.GetComponentInParent<IcePrison>();

                if (icePrison != null)
                {
                    icePrison.TakeDamage();
                }

                // Ice Block
                IceBlock iceBlock =
                    hit.GetComponentInParent<IceBlock>();

                if (iceBlock != null)
                {
                    iceBlock.TakeDamage();
                }
            }
        }
    }

    void PlayAttackSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.attackSFX
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        // Enemy Attack Range
        if (enemyAttackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(
                enemyAttackPoint.position,
                enemyAttackRadius
            );

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(
                enemyAttackPoint.position,
                0.05f
            );
        }

        // Ground Attack Range
        if (groundAttackPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundAttackPoint.position,
                groundAttackRadius
            );

            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(
                groundAttackPoint.position,
                0.05f
            );
        }
    }
}