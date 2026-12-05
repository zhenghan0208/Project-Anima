
using UnityEngine;

public class WindmillObstacle : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 90f;

    // True = Clockwise
    // False = Counterclockwise
    public bool clockwise = true;

    [Header("Player Lift Settings")]
    public float liftForce = 25f;
    public float slideForce = 5f;

    [Tooltip("Minimum upward blade speed required to lift the player")]
    public float minLiftSpeed = 0.5f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("WindmillObstacle requires a Rigidbody!");
            return;
        }

        // The windmill is controlled by script
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        float direction = clockwise ? -1f : 1f;

        float rotationAmount =
            rotationSpeed * direction * Time.fixedDeltaTime;

        Quaternion rotation =
            Quaternion.Euler(0f, 0f, rotationAmount);

        rb.MoveRotation(rb.rotation * rotation);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!collision.collider.CompareTag("Player"))
            return;

        Rigidbody playerRb =
            collision.collider.GetComponentInParent<Rigidbody>();

        if (playerRb == null)
            return;

        float direction = clockwise ? -1f : 1f;

        // Angular velocity in radians per second
        float angularVelocity =
            rotationSpeed * direction * Mathf.Deg2Rad;

        float bestUpwardSpeed = 0f;
        float bestDownwardSpeed = 0f;

        Vector3 bestContactPoint = transform.position;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            // Only consider contact with the top/bottom surface
            if (Mathf.Abs(contact.normal.y) < 0.4f)
                continue;

            // Player must be above the contact point
            if (playerRb.position.y < contact.point.y)
                continue;

            // Distance from windmill pivot to contact point
            Vector3 radius = contact.point - rb.position;

            // Tangential vertical speed:
            // Positive = blade moving upward
            // Negative = blade moving downward
            float tangentialY =
                angularVelocity * radius.x;

            if (tangentialY > bestUpwardSpeed)
            {
                bestUpwardSpeed = tangentialY;
                bestContactPoint = contact.point;
            }

            if (tangentialY < bestDownwardSpeed)
            {
                bestDownwardSpeed = tangentialY;
                bestContactPoint = contact.point;
            }
        }

        // Blade is moving upward: lift the player
        if (bestUpwardSpeed > minLiftSpeed)
        {
            float strength =
                Mathf.Clamp01(bestUpwardSpeed / 5f);

            playerRb.AddForce(
                Vector3.up * liftForce * strength,
                ForceMode.Acceleration
            );
        }
        // Blade is moving downward: encourage the player to slide off
        else if (bestDownwardSpeed < -minLiftSpeed)
        {
            playerRb.AddForce(
                Vector3.down * slideForce,
                ForceMode.Acceleration
            );
        }
    }
}