
using UnityEngine;

public class FallingArrow : MonoBehaviour
{
    [Header("Arrow Animation")]
    public Animator arrowAnimator;
    public string pressedParameter = "IsPressed";

    [Header("Release Settings")]
    public float releaseDestroyDelay = 0.15f;

    private RectTransform rectTransform;
    private RhythmGameManager gameManager;

    private float fallSpeed;
    private float destroyY;

    private bool isMoving;
    private bool isHit;

    public float CurrentY =>
        rectTransform != null
            ? rectTransform.anchoredPosition.y
            : 0f;

    public bool IsHit => isHit;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (arrowAnimator == null)
            arrowAnimator = GetComponent<Animator>();
    }

    public void Initialize(
        float speed,
        float bottomY,
        RhythmGameManager manager)
    {
        fallSpeed = speed;
        destroyY = bottomY;
        gameManager = manager;

        isMoving = true;
        isHit = false;

        // 初始播放 Normal Animation
        SetPressed(false);
    }

    void Update()
    {
        if (!isMoving)
            return;

        rectTransform.anchoredPosition +=
            Vector2.down * fallSpeed * Time.deltaTime;

        if (CurrentY <= destroyY)
        {
            isMoving = false;

            if (!isHit && gameManager != null)
                gameManager.RegisterMiss();

            Destroy(gameObject);
        }
    }

    public void SetPressed(bool pressed)
    {
        if (arrowAnimator != null)
        {
            arrowAnimator.SetBool(
                pressedParameter,
                pressed
            );
        }
    }

    public void Hit()
    {
        if (isHit)
            return;

        isHit = true;
        isMoving = false;

        // 切换 Pressed Animation
        SetPressed(true);

        if (gameManager != null)
            gameManager.RegisterHit();
    }

    public void Release()
    {
        if (!isHit)
            return;

        // 恢复 Normal Animation
        SetPressed(false);

        Destroy(gameObject, releaseDestroyDelay);
    }
}