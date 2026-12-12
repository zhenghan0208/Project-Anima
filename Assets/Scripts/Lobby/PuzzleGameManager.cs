
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleGameManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject puzzleGamePanel;
    public Transform puzzleBoard;
    public Transform puzzlePiecesArea;
    public GameObject puzzleTilePrefab;
    public GameObject correctPanel;
    public Button closeButton;

    [Header("Puzzle Image")]
    public Texture2D puzzleImage;

    [Header("Puzzle Settings")]
    public int gridSize = 5;

    [Header("Puzzle Reward")]
    public GameObject pillow;
    public GameObject pillowTower;

    private readonly List<PuzzleTile> tiles = new List<PuzzleTile>();
    private readonly List<PuzzleSlot> slots = new List<PuzzleSlot>();
    private readonly List<Sprite> generatedSprites = new List<Sprite>();

    private int correctTileCount;
    private bool isCompleted;

    void Start()
    {
        if (puzzleGamePanel != null)
            puzzleGamePanel.SetActive(false);

        if (correctPanel != null)
            correctPanel.SetActive(false);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePuzzle);
    }

    void Update()
    {
        if (puzzleGamePanel != null && puzzleGamePanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePuzzle();
        }
    }

    void OnDestroy()
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePuzzle);

        ClearGeneratedSprites();
    }

    public void OpenPuzzle()
    {
        if (puzzleGamePanel == null)
            return;

        puzzleGamePanel.SetActive(true);

        GeneratePuzzle();
    }

    void GeneratePuzzle()
    {
        if (puzzleImage == null ||
            puzzleBoard == null ||
            puzzlePiecesArea == null ||
            puzzleTilePrefab == null)
        {
            Debug.LogError("Puzzle Manager: Missing references!");
            return;
        }

        isCompleted = false;
        correctTileCount = 0;

        correctPanel.SetActive(false);

        ClearOldTiles();
        ClearGeneratedSprites();

        CreateSlots();
        CreateTiles();
    }

    void CreateSlots()
    {
        for (int i = 0; i < gridSize * gridSize; i++)
        {
            GameObject slotObject = new GameObject(
                "PuzzleSlot_" + i,
                typeof(RectTransform),
                typeof(Image),
                typeof(PuzzleSlot)
            );

            slotObject.transform.SetParent(puzzleBoard, false);

            Image slotImage = slotObject.GetComponent<Image>();

            // Slightly visible empty slot.
            slotImage.color = new Color(1f, 1f, 1f, 0.12f);
            slotImage.raycastTarget = true;

            PuzzleSlot slot = slotObject.GetComponent<PuzzleSlot>();

            slot.Initialize(i);

            slots.Add(slot);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            puzzleBoard.GetComponent<RectTransform>()
        );
    }

    void CreateTiles()
    {
        List<int> shuffledIndices = new List<int>();

        for (int i = 0; i < gridSize * gridSize; i++)
            shuffledIndices.Add(i);

        // Shuffle
        for (int i = shuffledIndices.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            int temp = shuffledIndices[i];
            shuffledIndices[i] = shuffledIndices[randomIndex];
            shuffledIndices[randomIndex] = temp;
        }

        float tileWidth = (float)puzzleImage.width / gridSize;
        float tileHeight = (float)puzzleImage.height / gridSize;

        foreach (int correctIndex in shuffledIndices)
        {
            Sprite sprite = CreateTileSprite(
                correctIndex,
                tileWidth,
                tileHeight
            );

            GameObject tileObject = Instantiate(
                puzzleTilePrefab,
                puzzlePiecesArea
            );

            PuzzleTile tile = tileObject.GetComponent<PuzzleTile>();

            if (tile == null)
            {
                Debug.LogError("PuzzleTile prefab needs PuzzleTile.cs!");
                Destroy(tileObject);
                continue;
            }

            tile.Initialize(this, sprite, correctIndex);

            tiles.Add(tile);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            puzzlePiecesArea.GetComponent<RectTransform>()
        );
    }

    Sprite CreateTileSprite(
        int index,
        float tileWidth,
        float tileHeight)
    {
        int row = index / gridSize;
        int column = index % gridSize;

        int x = Mathf.RoundToInt(column * tileWidth);

        int y = Mathf.RoundToInt(
            puzzleImage.height - (row + 1) * tileHeight
        );

        int width = Mathf.RoundToInt(tileWidth);
        int height = Mathf.RoundToInt(tileHeight);

        Sprite sprite = Sprite.Create(
            puzzleImage,
            new Rect(x, y, width, height),
            new Vector2(0.5f, 0.5f),
            100f
        );

        generatedSprites.Add(sprite);

        return sprite;
    }

    public bool TryPlaceTile(PuzzleTile tile, PuzzleSlot slot)
    {
        if (isCompleted || tile == null || slot == null)
            return false;

        if (slot.IsOccupied)
            return false;

        // Check whether the piece belongs to this slot.
        if (tile.correctIndex != slot.slotIndex)
            return false;

        // Correct placement.
        tile.LockIntoSlot(slot);

        correctTileCount++;

        Debug.Log(
            "Correct! " + correctTileCount + "/" +
            (gridSize * gridSize)
        );

        if (correctTileCount >= gridSize * gridSize)
            CompletePuzzle();

        return true;
    }

    void CompletePuzzle()
    {
        isCompleted = true;

        // Show completion UI
        correctPanel.SetActive(true);

        // Hide Pillow
        if (pillow != null)
            pillow.SetActive(false);

        // Show Pillow Tower
        if (pillowTower != null)
            pillowTower.SetActive(true);

        Debug.Log("Puzzle Completed!");
    }

    void ClearOldTiles()
    {
        foreach (PuzzleTile tile in tiles)
        {
            if (tile != null)
                Destroy(tile.gameObject);
        }

        tiles.Clear();

        foreach (PuzzleSlot slot in slots)
        {
            if (slot != null)
                Destroy(slot.gameObject);
        }

        slots.Clear();
    }

    void ClearGeneratedSprites()
    {
        foreach (Sprite sprite in generatedSprites)
        {
            if (sprite != null)
                Destroy(sprite);
        }

        generatedSprites.Clear();
    }

    public void ClosePuzzle()
    {
        if (puzzleGamePanel != null)
            puzzleGamePanel.SetActive(false);

        if (puzzleInteraction != null)
            puzzleInteraction.UnlockPlayer();
    }

    [Header("Interaction")]
    public PuzzleInteraction puzzleInteraction;
}