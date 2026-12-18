
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue")]
    public DialogueController dialogueController;

    public string characterName = "Aurtin";

    [TextArea(2, 5)]
    public string[] dialogueLines;

    [Header("Tutorial Dialogue")]
    public string tutorialCharacterName = "Tutorial";

    [TextArea(2, 5)]
    public string[] tutorialDialogueLines;

    [Header("Settings")]
    public bool triggerOnce = true;

    [Tooltip("Unique ID for this dialogue. Do not reuse IDs.")]
    public string dialogueID;

    private bool hasTriggered;

    private string SaveKey =>
        "Dialogue_" + SceneManager.GetActiveScene().name + "_" + dialogueID;

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (triggerOnce)
        {
            if (string.IsNullOrWhiteSpace(dialogueID))
            {
                Debug.LogWarning("Dialogue ID is missing!", this);
                return;
            }

            if (DialogueProgressManager.HasTriggered(SaveKey))
                return;
        }

        bool isPlatformerPlayer =
            other.GetComponentInParent<PlayerController>() != null;

        bool isLobbyPlayer =
            other.GetComponentInParent<ThirdPersonPlayerController>() != null;

        if (!isPlatformerPlayer && !isLobbyPlayer)
            return;

        if (dialogueController == null)
            return;

        if (dialogueController.IsDialogueActive)
            return;

        dialogueController.StartDialogue(characterName, dialogueLines);

        if (!dialogueController.IsDialogueActive)
            return;

        hasTriggered = true;

        if (triggerOnce)
        {
            DialogueProgressManager.MarkTriggered(SaveKey);
        }

        // Pause game during dialogue
        Time.timeScale = 0f;

        StartCoroutine(WaitForDialogueEnd());
    }

    IEnumerator WaitForDialogueEnd()
    {
        // Wait until main dialogue finishes
        while (dialogueController.IsDialogueActive)
        {
            yield return null;
        }

        // Start tutorial dialogue
        if (tutorialDialogueLines != null &&
            tutorialDialogueLines.Length > 0)
        {
            dialogueController.StartDialogue(
                tutorialCharacterName,
                tutorialDialogueLines
            );

            // Wait until tutorial dialogue finishes
            while (dialogueController.IsDialogueActive)
            {
                yield return null;
            }
        }

        // Resume game after all dialogues finish
        Time.timeScale = 1f;
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }
}