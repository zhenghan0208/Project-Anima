
using UnityEngine;

public class PickUpItem : MonoBehaviour, IInteractable
{
    [Header("Pickup Settings")]
    public string interactText = "Press E to Pick Up";

    [Header("Unlock Object")]
    public GameObject unlockObject;

    [Header("Settings")]
    public bool destroyAfterPickup = false;

    private bool isCollected;
    private PlayerInteract currentPlayer;

    public string GetInteractText()
    {
        return interactText;
    }

    // Player enters pickup zone
    void OnTriggerEnter(Collider other)
    {
        PlayerInteract player = other.GetComponentInParent<PlayerInteract>();

        if (player == null || isCollected)
            return;

        currentPlayer = player;

        player.SetInteractable(this);

        Debug.Log("Player entered pickup zone!");
    }

    // Player leaves pickup zone
    void OnTriggerExit(Collider other)
    {
        PlayerInteract player = other.GetComponentInParent<PlayerInteract>();

        if (player == null || player != currentPlayer)
            return;

        if (player.GetCurrentInteractable() == this)
        {
            player.ClearInteractable();
        }

        currentPlayer = null;

        Debug.Log("Player left pickup zone!");
    }

    public void Interact()
    {
        if (isCollected)
            return;

        isCollected = true;

        // Unlock assigned GameObject
        if (unlockObject != null)
        {
            unlockObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "PickUpItem: Unlock Object is not assigned!"
            );
        }

        Debug.Log("Item Picked Up: " + gameObject.name);

        if (currentPlayer != null)
        {
            currentPlayer.ClearInteractable();
            currentPlayer = null;
        }

        if (destroyAfterPickup)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}