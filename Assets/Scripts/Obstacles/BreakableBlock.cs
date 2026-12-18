
using System.Collections;
using UnityEngine;

public class BreakableBlock : MonoBehaviour
{
    [Header("Health")]
    public int health = 1;

    [Header("Break Animation (Optional)")]
    public Animator animator;
    public string breakTriggerName = "Break";
    public float breakAnimationDuration = 0.5f;

    private bool isBroken;

    public void TakeDamage(int damage)
    {
        if (isBroken)
            return;

        health -= damage;

        if (health <= 0)
        {
            Break();
        }
    }

    void Break()
    {
        isBroken = true;

        PlayDestroySFX();

        // No Animator: Destroy immediately
        if (animator == null)
        {
            Destroy(gameObject);
            return;
        }

        // Has Animator: Play Break Animation
        animator.SetTrigger(breakTriggerName);

        StartCoroutine(DestroyAfterAnimation());
    }

    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(breakAnimationDuration);

        Destroy(gameObject);
    }

    void PlayDestroySFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.destroySFX
            );
        }
    }
}