
using UnityEngine;

public class PuzzleInteraction : MonoBehaviour
{
    [Header("Puzzle")]
    public PuzzleGameManager puzzleManager;

    [Header("Interaction UI")]
    public InteractUI interactUI;

    [Header("Player")]
    public ThirdPersonPlayerController playerController;
    public ThirdPersonAnimator playerAnimatorDriver;

    [Header("Camera")]
    public Behaviour cameraInputController;

    private bool playerInside;
    private bool isPuzzleOpen;

    void Update()
    {
        if (!playerInside || isPuzzleOpen)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            OpenPuzzle();
        }
    }

    void OpenPuzzle()
    {
        if (puzzleManager == null)
        {
            Debug.LogError("Puzzle Manager is not assigned!");
            return;
        }

        isPuzzleOpen = true;

        if (interactUI != null)
            interactUI.Hide();

        LockPlayer();

        puzzleManager.OpenPuzzle();
    }

    void LockPlayer()
    {
        if (playerController != null)
            playerController.enabled = false;

        if (playerAnimatorDriver != null)
            playerAnimatorDriver.enabled = false;

        if (cameraInputController != null)
            cameraInputController.enabled = false;
    }

    public void UnlockPlayer()
    {
        if (playerController != null)
            playerController.enabled = true;

        if (playerAnimatorDriver != null)
            playerAnimatorDriver.enabled = true;

        if (cameraInputController != null)
            cameraInputController.enabled = true;

        isPuzzleOpen = false;
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerInteract player = other.GetComponentInParent<PlayerInteract>();

        if (player == null)
            return;

        playerInside = true;

        if (!isPuzzleOpen && interactUI != null)
            interactUI.Show("Press E to Play Puzzle");
    }

    void OnTriggerExit(Collider other)
    {
        PlayerInteract player = other.GetComponentInParent<PlayerInteract>();

        if (player == null)
            return;

        playerInside = false;

        if (!isPuzzleOpen && interactUI != null)
            interactUI.Hide();
    }
}