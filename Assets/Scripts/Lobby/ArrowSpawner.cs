
using System;
using System.Collections;
using System.Collections.Generic;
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
    public float spawnInterval = 1.2f;
    public float fallSpeed = 300f;
    public float minSpawnSpacing = 120f;

    [Header("Arrow Settings")]
    public float bottomPadding = 50f;
    public float arrowScale = 0.3f;

    private bool isSpawning;
    private bool spawningComplete;

    private int activeArrowCount;

    private Coroutine spawnCoroutine;

    private Action onSequenceCompleted;

    private readonly List<FallingArrow> activeArrows =
        new List<FallingArrow>();

    public bool StartSequence(
        ArrowDirection[] sequence,
        Action completedCallback)
    {
        if (isSpawning)
            return false;

        if (sequence == null || sequence.Length == 0)
        {
            Debug.LogWarning("ArrowSpawner: Sequence is empty.");
            return false;
        }

        if (lanes == null || lanes.Length == 0)
        {
            Debug.LogError("ArrowSpawner: No lanes assigned.");
            return false;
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

                return false;
            }

            lane.lastArrow = null;
        }

        isSpawning = true;
        spawningComplete = false;
        activeArrowCount = 0;

        onSequenceCompleted = completedCallback;

        spawnCoroutine = StartCoroutine(
            SpawnRoutine(sequence)
        );

        return true;
    }

    IEnumerator SpawnRoutine(ArrowDirection[] sequence)
    {
        for (int i = 0; i < sequence.Length; i++)
        {
            ArrowLane selectedLane = GetLane(sequence[i]);

            if (selectedLane == null)
            {
                Debug.LogWarning(
                    "ArrowSpawner: Lane not found for " + sequence[i]
                );

                continue;
            }

            while (selectedLane.lastArrow != null &&
                   selectedLane.lastArrow.CurrentY >
                   selectedLane.spawnPoint.anchoredPosition.y
                   - minSpawnSpacing)
            {
                yield return null;
            }

            SpawnArrow(selectedLane);

            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
        spawningComplete = true;
        spawnCoroutine = null;

        CheckSequenceCompleted();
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

        if (arrowRect == null)
        {
            Debug.LogError(
                "ArrowSpawner: Prefab must have RectTransform."
            );

            Destroy(newArrow.gameObject);
            return;
        }

        arrowRect.anchoredPosition =
            lane.spawnPoint.anchoredPosition;

        arrowRect.localRotation = Quaternion.identity;
        arrowRect.localScale = Vector3.one * arrowScale;

        float bottomY =
            -lane.lane.rect.height / 2f - bottomPadding;

        activeArrowCount++;
        activeArrows.Add(newArrow);

        newArrow.Initialize(
            fallSpeed,
            bottomY,
            () =>
            {
                activeArrows.Remove(newArrow);
                OnArrowFinished();
            }
        );

        lane.lastArrow = newArrow;
    }

    void OnArrowFinished()
    {
        activeArrowCount--;

        CheckSequenceCompleted();
    }

    void CheckSequenceCompleted()
    {
        if (!spawningComplete || activeArrowCount > 0)
            return;

        Action callback = onSequenceCompleted;
        onSequenceCompleted = null;

        callback?.Invoke();

        Debug.Log("Arrow Memory Sequence Completed!");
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

    public void StopSequence()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        foreach (FallingArrow arrow in activeArrows)
        {
            if (arrow != null)
                Destroy(arrow.gameObject);
        }

        activeArrows.Clear();

        foreach (ArrowLane lane in lanes)
        {
            if (lane != null)
                lane.lastArrow = null;
        }

        isSpawning = false;
        spawningComplete = false;
        activeArrowCount = 0;

        onSequenceCompleted = null;

        Debug.Log("ArrowSpawner: Sequence stopped and arrows cleared.");
    }
}