
using UnityEngine;

public class ArrowMemoryTrigger : MonoBehaviour
{
    [Header("Puzzle Manager")]
    public ArrowMemoryManager puzzleManager;

    [Header("Interaction UI")]
    public InteractUI interactUI;

    private bool playerInside;

    void Update()
    {
        if (!playerInside || puzzleManager == null)
            return;

        if (puzzleManager.IsPlaying)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            bool started = puzzleManager.StartPuzzle();

            if (started && interactUI != null)
            {
                interactUI.Hide();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;

        if (puzzleManager != null &&
            !puzzleManager.IsPlaying &&
            interactUI != null)
        {
            interactUI.Show("Press E to Play Dance Machine");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;

        if (interactUI != null)
        {
            interactUI.Hide();
        }
    }
}