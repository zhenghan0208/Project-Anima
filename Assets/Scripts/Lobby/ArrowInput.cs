
using UnityEngine;

public class ArrowInput : MonoBehaviour
{
    [Header("Hit Lines")]
    public RectTransform[] hitLines = new RectTransform[4];

    [Header("Hit Settings")]
    public float hitRange = 50f;

    private FallingArrow[] pressedArrows =
        new FallingArrow[4];

    void Update()
    {
        HandleInput(
            0,
            KeyCode.W,
            KeyCode.UpArrow
        );

        HandleInput(
            1,
            KeyCode.D,
            KeyCode.RightArrow
        );

        HandleInput(
            2,
            KeyCode.S,
            KeyCode.DownArrow
        );

        HandleInput(
            3,
            KeyCode.A,
            KeyCode.LeftArrow
        );
    }

    void HandleInput(
        int laneIndex,
        KeyCode mainKey,
        KeyCode arrowKey)
    {
        if (Input.GetKeyDown(mainKey) ||
            Input.GetKeyDown(arrowKey))
        {
            TryHit(laneIndex);
        }

        if (Input.GetKeyUp(mainKey) ||
            Input.GetKeyUp(arrowKey))
        {
            ReleaseArrow(laneIndex);
        }
    }

    void TryHit(int laneIndex)
    {
        if (pressedArrows[laneIndex] != null)
            return;

        if (hitLines[laneIndex] == null)
            return;

        RectTransform hitLine = hitLines[laneIndex];

        FallingArrow[] arrows =
            hitLine.parent.GetComponentsInChildren<FallingArrow>();

        FallingArrow closestArrow = null;
        float closestDistance = float.MaxValue;

        foreach (FallingArrow arrow in arrows)
        {
            if (arrow == null || arrow.IsHit)
                continue;

            float distance = Mathf.Abs(
                arrow.CurrentY - hitLine.anchoredPosition.y
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestArrow = arrow;
            }
        }

        if (closestArrow != null &&
            closestDistance <= hitRange)
        {
            closestArrow.Hit();

            pressedArrows[laneIndex] = closestArrow;

            Debug.Log("Hit! Lane: " + laneIndex);
        }
        else
        {
            Debug.Log("Miss! Lane: " + laneIndex);
        }
    }

    void ReleaseArrow(int laneIndex)
    {
        FallingArrow arrow = pressedArrows[laneIndex];

        if (arrow == null)
            return;

        arrow.Release();

        pressedArrows[laneIndex] = null;
    }
}