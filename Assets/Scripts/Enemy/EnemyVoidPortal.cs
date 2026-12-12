
using UnityEngine;

public class EnemyVoidPortal : MonoBehaviour
{
    [Header("Portal Destination")]
    public Transform destination;

    [Header("Enemy Settings")]
    public string enemyTag = "Enemy";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(enemyTag))
            return;

        if (destination == null)
        {
            Debug.LogWarning("EnemyVoidPortal: Destination is missing!");
            return;
        }

        // Move enemy to the top position
        other.transform.position = destination.position;

        // Reset Rigidbody velocity
        Rigidbody rb = other.attachedRigidbody;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Enemy teleported to the top: " + other.name);
    }
}