
using UnityEngine;

public class PickUpItem : MonoBehaviour, IInteractable
{
    [Header("Pickup Settings")]
    public string interactText = "Press E to Pick Up";

    [Header("Unlock Objects")]
    public GameObject unlockObject;
    public GameObject unlockObject2;

    [Header("Destroy Object")]
    public GameObject destroyObject;
    public GameObject destroyObject2;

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

        // Unlock assigned GameObjects
        if (unlockObject != null)
        {
            unlockObject.SetActive(true);
        }

        if (unlockObject2 != null)
        {
            unlockObject2.SetActive(true);
        }

        // Destroy assigned GameObject
        if (destroyObject != null)
        {
            Destroy(destroyObject);
        }

        if (destroyObject2 != null)
        {
            Destroy(destroyObject2);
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