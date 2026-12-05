
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public Transform respawnPoint;

    private bool activated;

    void Awake()
    {
        if (respawnPoint == null)
        {
            respawnPoint = transform;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        if (activated)
            return;

        activated = true;

        playerHealth.SetCheckpoint(respawnPoint.position);

        Debug.Log("Checkpoint Activated: " + gameObject.name);
    }
}