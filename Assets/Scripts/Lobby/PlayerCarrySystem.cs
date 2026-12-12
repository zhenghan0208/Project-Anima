
using UnityEngine;

public class PlayerCarrySystem : MonoBehaviour
{
    [Header("Carry Position")]
    public Transform carryPoint;

    [Header("Drop Position")]
    public Transform dropPoint;

    [Header("Current Object")]
    public CarryableObject carriedObject;

    public bool IsCarrying => carriedObject != null;

    public bool PickUpObject(CarryableObject item)
    {
        Debug.Log("PlayerCarrySystem: PickUpObject Called!");

        if (item == null)
        {
            Debug.LogError("Item is NULL!");
            return false;
        }

        if (IsCarrying)
        {
            Debug.LogWarning("Player is already carrying an object!");
            return false;
        }

        if (carryPoint == null)
        {
            Debug.LogError("CarryPoint is NOT assigned!");
            return false;
        }

        Debug.Log("CarryPoint Found!");

        item.PickUp(this, carryPoint);

        carriedObject = item;

        PlayerInteract interact = GetComponent<PlayerInteract>();

        if (interact != null)
        {
            interact.SetInteractable(item);
            interact.SetCarryingUI();
        }

        Debug.Log("PlayerCarrySystem: Pickup Completed!");

        return true;
    }

    public void DropObject(CarryableObject item)
    {
        if (item == null || carriedObject != item)
            return;

        Vector3 position;
        Quaternion rotation;

        if (dropPoint != null)
        {
            position = dropPoint.position;
            rotation = dropPoint.rotation;
        }
        else
        {
            position = transform.position + transform.forward * 1.5f;
            rotation = item.transform.rotation;
        }

        item.Drop(position, rotation);

        carriedObject = null;

        PlayerInteract interact = GetComponent<PlayerInteract>();

        if (interact != null)
            interact.ClearInteractable();

        Debug.Log("PlayerCarrySystem: Object Dropped!");
    }
}