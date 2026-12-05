
using UnityEngine;

public class FallingHazard : MonoBehaviour
{
    [Header("Falling Settings")]
    public float fallSpeed = 5f;
    public float destroyHeight = -5f;

    void Update()
    {
        // Constant speed falling
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // Destroy when below the specified height
        if (transform.position.y < destroyHeight)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(1, transform.position);
        }

        Destroy(gameObject);
    }
}