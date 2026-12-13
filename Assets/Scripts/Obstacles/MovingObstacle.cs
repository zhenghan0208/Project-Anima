
using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public enum MovementMode
    {
        Circle,
        FourPoints
    }

    [Header("Movement Mode")]
    public MovementMode movementMode = MovementMode.Circle;

    [Header("Circle Movement")]
    public Transform centerPoint;
    public float radius = 3f;
    public float orbitSpeed = 90f;
    public bool clockwise = true;

    [Header("Four Points Movement")]
    public Transform[] points = new Transform[4];
    public float moveSpeed = 3f;
    public float pointReachDistance = 0.05f;

    [Header("Damage")]
    public int damage = 1;

    [Header("Rotation")]
    public bool enableRotation = true;
    public float rotationSpeed = 180f;

    private Rigidbody rb;

    private int currentPointIndex = 0;
    private float currentAngle;

    private float fixedZ;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError(
                "MovingObstacle requires a Rigidbody!",
                this
            );

            enabled = false;
            return;
        }

        // Disable gravity and use script-controlled movement
        rb.useGravity = false;
        rb.isKinematic = true;

        // Keep obstacle on its original Z plane
        fixedZ = transform.position.z;

        if (movementMode == MovementMode.Circle)
        {
            InitializeCircle();
        }
    }

    void InitializeCircle()
    {
        if (centerPoint == null)
        {
            Debug.LogWarning(
                "Please assign Center Point!",
                this
            );

            return;
        }

        Vector2 offset = new Vector2(
            transform.position.x - centerPoint.position.x,
            transform.position.y - centerPoint.position.y
        );

        if (offset.sqrMagnitude > 0.001f)
        {
            currentAngle =
                Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
        }
        else
        {
            currentAngle = 0f;
        }
    }

    void FixedUpdate()
    {
        if (movementMode == MovementMode.Circle)
        {
            MoveInCircle();
        }
        else
        {
            MoveBetweenPoints();
        }

        if (enableRotation)
        {
            RotateObstacle();
        }
    }

    void RotateObstacle()
    {
        Quaternion rotationAmount = Quaternion.Euler(
            0f,
            0f,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(rb.rotation * rotationAmount);
    }

    // =========================
    // Circle Movement
    // =========================

    void MoveInCircle()
    {
        if (centerPoint == null)
            return;

        float direction = clockwise ? -1f : 1f;

        currentAngle +=
            orbitSpeed * direction * Time.fixedDeltaTime;

        float angleRadians = currentAngle * Mathf.Deg2Rad;

        float targetX =
            centerPoint.position.x +
            Mathf.Cos(angleRadians) * radius;

        float targetY =
            centerPoint.position.y +
            Mathf.Sin(angleRadians) * radius;

        Vector3 targetPosition = new Vector3(
            targetX,
            targetY,
            fixedZ
        );

        rb.MovePosition(targetPosition);
    }

    // =========================
    // Four Points Movement
    // =========================

    void MoveBetweenPoints()
    {
        if (points == null || points.Length < 4)
            return;

        Transform targetPoint = points[currentPointIndex];

        if (targetPoint == null)
            return;

        Vector3 targetPosition = new Vector3(
            targetPoint.position.x,
            targetPoint.position.y,
            fixedZ
        );

        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector2.Distance(
            new Vector2(newPosition.x, newPosition.y),
            new Vector2(targetPosition.x, targetPosition.y)
        ) <= pointReachDistance)
        {
            currentPointIndex++;

            if (currentPointIndex >= 4)
            {
                currentPointIndex = 0;
            }
        }
    }

    // =========================
    // Player Damage
    // =========================

    void OnTriggerEnter(Collider other)
    {
        DamagePlayer(other);
    }

    void OnCollisionEnter(Collision collision)
    {
        DamagePlayer(collision.collider);
    }

    void DamagePlayer(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(
                damage,
                transform.position
            );
        }
    }

    // =========================
    // Gizmos
    // =========================

    void OnDrawGizmosSelected()
    {
        if (movementMode == MovementMode.Circle)
        {
            if (centerPoint == null)
                return;

            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(
                centerPoint.position,
                radius
            );
        }
        else
        {
            if (points == null || points.Length < 4)
                return;

            Gizmos.color = Color.cyan;

            for (int i = 0; i < 4; i++)
            {
                if (points[i] == null)
                    continue;

                int nextIndex = (i + 1) % 4;

                if (points[nextIndex] != null)
                {
                    Gizmos.DrawLine(
                        points[i].position,
                        points[nextIndex].position
                    );
                }

                Gizmos.DrawSphere(
                    points[i].position,
                    0.15f
                );
            }
        }
    }
}