
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class PuzzleTile : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image tileImage;

    [HideInInspector] public int correctIndex;

    private PuzzleGameManager manager;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas canvas;

    private Transform originalParent;
    private int originalSiblingIndex;
    private Vector2 originalAnchoredPosition;

    private bool isLocked;
    private bool isDragging;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (tileImage == null)
            tileImage = GetComponent<Image>();
    }

    public void Initialize(
        PuzzleGameManager puzzleManager,
        Sprite sprite,
        int correct)
    {
        manager = puzzleManager;
        correctIndex = correct;

        tileImage.sprite = sprite;
        tileImage.preserveAspect = false;

        canvas = manager.GetComponentInParent<Canvas>();

        isLocked = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked || manager == null)
            return;

        isDragging = true;

        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();
        originalAnchoredPosition = rectTransform.anchoredPosition;

        canvasGroup.blocksRaycasts = false;

        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        rectTransform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        isDragging = false;

        PuzzleSlot target = null;

        if (eventData.pointerEnter != null)
        {
            target = eventData.pointerEnter
                .GetComponentInParent<PuzzleSlot>();
        }

        bool placed = manager.TryPlaceTile(this, target);

        if (!placed)
            ReturnToOriginalPosition();
    }

    void ReturnToOriginalPosition()
    {
        transform.SetParent(originalParent, false);

        transform.SetSiblingIndex(originalSiblingIndex);

        rectTransform.anchoredPosition = originalAnchoredPosition;

        canvasGroup.blocksRaycasts = true;
    }

    public void LockIntoSlot(PuzzleSlot slot)
    {
        isLocked = true;

        slot.SetOccupied();

        transform.SetParent(slot.transform, false);

        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        rectTransform.localScale = Vector3.one;
        rectTransform.localRotation = Quaternion.identity;

        canvasGroup.blocksRaycasts = false;

        tileImage.raycastTarget = false;
    }
}