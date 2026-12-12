
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interact")]
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public InteractUI interactUI;

    private IInteractable currentInteractable;

    private PlayerCarrySystem carrySystem;

    void Awake()
    {
        carrySystem = GetComponent<PlayerCarrySystem>();
    }

    void Update()
    {
        if (!Input.GetKeyDown(interactKey))
            return;

        // 优先处理放下物件
        if (carrySystem != null && carrySystem.IsCarrying)
        {
            carrySystem.DropObject(carrySystem.carriedObject);
            return;
        }

        // 正常交互
        if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    public void SetInteractable(IInteractable interactable)
    {
        // 正在携带物件时，不允许其他物件覆盖交互目标
        if (carrySystem != null && carrySystem.IsCarrying)
            return;

        currentInteractable = interactable;

        if (interactUI != null && interactable != null)
        {
            interactUI.Show(interactable.GetInteractText());
        }
    }

    public void ClearInteractable()
    {
        // 正在携带物件时，保留放下功能
        if (carrySystem != null && carrySystem.IsCarrying)
        {
            if (interactUI != null)
                interactUI.Show("Press E to Put Down");

            return;
        }

        currentInteractable = null;

        if (interactUI != null)
        {
            interactUI.Hide();
        }
    }

    public void SetCarryingUI()
    {
        if (interactUI != null)
        {
            interactUI.Show("Press E to Put Down");
        }
    }

    public IInteractable GetCurrentInteractable()
    {
        return currentInteractable;
    }
}