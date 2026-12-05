
using System.Collections;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    public enum ArrowDirection
    {
        Up,
        Right,
        Down,
        Left
    }

    [System.Serializable]
    public class ArrowLane
    {
        public ArrowDirection direction;

        public RectTransform lane;
        public RectTransform spawnPoint;

        [Header("Arrow Prefab")]
        public FallingArrow arrowPrefab;

        [HideInInspector]
        public FallingArrow lastArrow;
    }

    [Header("Lanes")]
    public ArrowLane[] lanes = new ArrowLane[4];

    [Header("Spawn Settings")]
    public bool randomSequence = false;
    public float spawnInterval = 1.2f;
    public float fallSpeed = 300f;
    public float minSpawnSpacing = 120f;
    public int totalArrows = 20;

    [Header("Sequence")]
    public ArrowDirection[] sequence =
    {
        ArrowDirection.Up,
        ArrowDirection.Right,
        ArrowDirection.Down,
        ArrowDirection.Left,
        ArrowDirection.Up,
        ArrowDirection.Down,
        ArrowDirection.Right,
        ArrowDirection.Left
    };

    [Header("Destroy Settings")]
    public float bottomPadding = 50f;

    [Header("Game Manager")]
    public RhythmGameManager gameManager;

    private bool isSpawning;
    private Coroutine spawnCoroutine;

    void Start()
    {
        StartSequence();
    }

    public void StartSequence()
    {
        if (isSpawning)
            return;

        if (lanes == null || lanes.Length == 0)
        {
            Debug.LogWarning("ArrowSpawner: Lanes are missing.");
            return;
        }

        if (!randomSequence &&
            (sequence == null || sequence.Length == 0))
        {
            Debug.LogWarning("ArrowSpawner: Sequence is empty.");
            return;
        }

        foreach (ArrowLane lane in lanes)
        {
            if (lane == null ||
                lane.lane == null ||
                lane.spawnPoint == null ||
                lane.arrowPrefab == null)
            {
                Debug.LogWarning(
                    "ArrowSpawner: Please assign all Lane references and Prefabs."
                );
                return;
            }
        }

        isSpawning = true;
        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSequence()
    {
        isSpawning = false;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < totalArrows && isSpawning; i++)
        {
            ArrowDirection direction = randomSequence
                ? GetRandomDirection()
                : sequence[i % sequence.Length];

            ArrowLane selectedLane = GetLane(direction);

            if (selectedLane == null)
            {
                Debug.LogWarning(
                    "ArrowSpawner: Lane not found for " + direction
                );

                continue;
            }

            while (selectedLane.lastArrow != null &&
                   selectedLane.lastArrow.CurrentY >
                   selectedLane.spawnPoint.anchoredPosition.y
                   - minSpawnSpacing)
            {
                if (!isSpawning)
                    yield break;

                yield return null;
            }

            SpawnArrow(selectedLane);

            yield return new WaitForSeconds(spawnInterval);
        }

        if (gameManager != null)
            gameManager.FinishSpawning();

        isSpawning = false;
        spawnCoroutine = null;

        Debug.Log("Arrow sequence completed!");
    }

    void SpawnArrow(ArrowLane lane)
    {
        FallingArrow newArrow = Instantiate(
            lane.arrowPrefab,
            lane.lane,
            false
        );

        RectTransform arrowRect =
            newArrow.GetComponent<RectTransform>();

        arrowRect.anchoredPosition =
            lane.spawnPoint.anchoredPosition;

        arrowRect.localRotation = Quaternion.identity;
        arrowRect.localScale = Vector3.one * 0.2f;

        float bottomY =
            -lane.lane.rect.height / 2f - bottomPadding;

        newArrow.Initialize(
            fallSpeed,
            bottomY,
            gameManager
        );

        if (gameManager != null)
            gameManager.RegisterSpawn();

        lane.lastArrow = newArrow;
    }

    ArrowDirection GetRandomDirection()
    {
        return (ArrowDirection)Random.Range(0, 4);
    }

    ArrowLane GetLane(ArrowDirection direction)
    {
        foreach (ArrowLane lane in lanes)
        {
            if (lane != null && lane.direction == direction)
                return lane;
        }

        return null;
    }

    void OnDisable()
    {
        StopSequence();
    }
}