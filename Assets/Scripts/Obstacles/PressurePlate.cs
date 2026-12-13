
using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [Header("Platform")]
    public TriggeredPlatform triggeredPlatform;

    [Header("Pressure Plate")]
    public float pressDistance = 0.15f;
    public float pressSpeed = 5f;

    private Vector3 originalPosition;
    private Vector3 pressedPosition;

    private HashSet<Collider> objectsOnPlate =
        new HashSet<Collider>();

    private bool isPressed;

    void Start()
    {
        originalPosition = transform.localPosition;

        pressedPosition =
            originalPosition + Vector3.down * pressDistance;
    }

    void Update()
    {
        Vector3 targetPosition =
            isPressed ? pressedPosition : originalPosition;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            pressSpeed * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        // Player
        if (other.CompareTag("Player"))
        {
            AddObject(other);
            return;
        }

        // Ice Block
        IceBlock iceBlock =
            other.GetComponentInParent<IceBlock>();

        if (iceBlock != null)
        {
            AddObject(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        RemoveObject(other);
    }

    void AddObject(Collider other)
    {
        if (objectsOnPlate.Contains(other))
            return;

        objectsOnPlate.Add(other);

        if (!isPressed)
        {
            isPressed = true;
            Activate();
        }
    }

    void RemoveObject(Collider other)
    {
        if (!objectsOnPlate.Contains(other))
            return;

        objectsOnPlate.Remove(other);

        CheckRelease();
    }

    // Called by IceBlock before it is destroyed
    public void RemoveIceBlock(IceBlock iceBlock)
    {
        if (iceBlock == null)
            return;

        Collider[] colliders =
            iceBlock.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            objectsOnPlate.Remove(col);
        }

        CheckRelease();
    }

    void CheckRelease()
    {
        if (objectsOnPlate.Count == 0)
        {
            isPressed = false;
            Deactivate();
        }
    }

    void Activate()
    {
        if (triggeredPlatform != null)
            triggeredPlatform.Activate();
    }

    void Deactivate()
    {
        if (triggeredPlatform != null)
            triggeredPlatform.Deactivate();
    }
}