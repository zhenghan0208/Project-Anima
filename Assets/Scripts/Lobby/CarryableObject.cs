
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarryableObject : MonoBehaviour, IInteractable
{
    [Header("Carry Settings")]
    public Vector3 carryPosition = new Vector3(0f, 0f, 0.8f);
    public Vector3 carryRotation = Vector3.zero;

    [Header("Interaction Zone")]
    public Collider interactZone;

    private Rigidbody rb;
    private PlayerCarrySystem carrier;

    private Collider[] itemColliders;
    private Collider[] playerColliders;

    private bool isCarried;
    public bool IsCarried => isCarried;

    private Vector3 originalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        originalScale = transform.localScale;

        itemColliders = GetComponentsInChildren<Collider>(true);

        if (interactZone != null)
        {
            interactZone.enabled = true;
        }

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    public string GetInteractText()
    {
        return isCarried
            ? "Press E to Put Down"
            : "Press E to Pick Up";
    }

    public void Interact()
    {
        Debug.Log("CarryableObject: Interact Called!");

        if (isCarried)
        {
            Debug.Log("Trying to Drop Object");

            if (carrier != null)
            {
                carrier.DropObject(this);
            }
            else
            {
                Debug.LogError("Carrier is NULL!");
            }
        }
        else
        {
            Debug.Log("Trying to Pick Up Object");

            PlayerCarrySystem player =
                FindFirstObjectByType<PlayerCarrySystem>();

            if (player != null)
            {
                Debug.Log("PlayerCarrySystem Found!");

                player.PickUpObject(this);
            }
            else
            {
                Debug.LogError("PlayerCarrySystem NOT Found!");
            }
        }
    }

    public void PickUp(PlayerCarrySystem player, Transform carryPoint)
    {
        Debug.Log("PickUp Function Called!");

        if (player == null)
        {
            Debug.LogError("Player is NULL!");
            return;
        }

        if (carryPoint == null)
        {
            Debug.LogError("CarryPoint is NOT assigned!");
            return;
        }

        carrier = player;
        isCarried = true;

        if (interactZone != null)
        {
            interactZone.enabled = false;
        }

        playerColliders =
            player.GetComponentsInChildren<Collider>(true);

        foreach (Collider itemCol in itemColliders)
        {
            foreach (Collider playerCol in playerColliders)
            {
                if (itemCol != null && playerCol != null)
                {
                    Physics.IgnoreCollision(
                        itemCol,
                        playerCol,
                        true
                    );
                }
            }
        }

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        transform.SetParent(carryPoint, false);

        transform.localPosition = carryPosition;
        transform.localRotation = Quaternion.Euler(carryRotation);

        // 保持原始大小
        transform.localScale = originalScale;
    }

    public void Drop(Vector3 position, Quaternion rotation)
    {
        if (interactZone != null)
        {
            interactZone.enabled = true;
        }

        isCarried = false;

        transform.SetParent(null, true);

        transform.SetPositionAndRotation(position, rotation);
        transform.localScale = originalScale;

        // 恢复玩家和物件之间的碰撞
        if (playerColliders != null)
        {
            foreach (Collider itemCol in itemColliders)
            {
                foreach (Collider playerCol in playerColliders)
                {
                    if (itemCol != null && playerCol != null)
                    {
                        Physics.IgnoreCollision(
                            itemCol,
                            playerCol,
                            false
                        );
                    }
                }
            }
        }

        // 放下后固定，不能被玩家推走
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        carrier = null;
        playerColliders = null;
    }
}