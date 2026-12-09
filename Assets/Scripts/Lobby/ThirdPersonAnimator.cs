using UnityEngine;

public class ThirdPersonAnimator : MonoBehaviour
{
    private Animator animator;
    private ThirdPersonPlayerController controller;

    void Awake()
    {
        animator = GetComponent<Animator>();

        controller = GetComponentInParent<ThirdPersonPlayerController>();
    }

    void Update()
    {
        if (animator == null || controller == null)
            return;

        animator.SetFloat("Speed", controller.CurrentSpeed);
    }
}