
using System;
using UnityEngine;

public class FallingArrow : MonoBehaviour
{
    [Header("Arrow Animation")]
    public Animator arrowAnimator;

    private RectTransform rectTransform;

    private float fallSpeed;
    private float destroyY;

    private Action onFinished;
    private bool isMoving;
    private bool isFinished;

    public float CurrentY =>
        rectTransform != null
            ? rectTransform.anchoredPosition.y
            : 0f;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (arrowAnimator == null)
            arrowAnimator = GetComponent<Animator>();
    }

    public void Initialize(
        float speed,
        float bottomY,
        Action finishedCallback)
    {
        fallSpeed = speed;
        destroyY = bottomY;
        onFinished = finishedCallback;

        isMoving = true;
        isFinished = false;
    }

    void Update()
    {
        if (!isMoving)
            return;

        rectTransform.anchoredPosition +=
            Vector2.down * fallSpeed * Time.deltaTime;

        if (CurrentY <= destroyY)
        {
            FinishArrow();
        }
    }

    void FinishArrow()
    {
        if (isFinished)
            return;

        isFinished = true;
        isMoving = false;

        onFinished?.Invoke();

        Destroy(gameObject);
    }
}