
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Header("Death Height")]
    public float deathHeight = -5f;

    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("DeathZone: PlayerHealth not found!");
        }
    }

    void Update()
    {
        if (playerHealth == null)
            return;

        // Check whether player falls below death height
        if (transform.position.y < deathHeight)
        {
            playerHealth.Kill();
        }
    }
}