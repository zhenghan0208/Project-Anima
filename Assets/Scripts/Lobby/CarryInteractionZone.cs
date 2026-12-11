
using UnityEngine;

public class CarryInteractionZone : MonoBehaviour
{
    private CarryableObject carryableObject;

    void Awake()
    {
        carryableObject =
            GetComponentInParent<CarryableObject>();
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerInteract player =
            other.GetComponentInParent<PlayerInteract>();

        if (player != null && carryableObject != null)
        {
            if (!carryableObject.IsCarried)
            {
                player.SetInteractable(carryableObject);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        PlayerInteract player =
            other.GetComponentInParent<PlayerInteract>();

        if (player != null && carryableObject != null)
        {
            if (player.GetCurrentInteractable() == carryableObject)
            {
                player.ClearInteractable();
            }
        }
    }
}