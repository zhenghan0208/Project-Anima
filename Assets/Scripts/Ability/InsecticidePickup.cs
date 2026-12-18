
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class InsecticidePickup : MonoBehaviour
{
    [Header("Manager")]
    public InsecticideManager manager;

    [Header("Tutorial Dialogue")]
    public DialogueController dialogueController;

    public string characterName = "Tutorial";

    [TextArea(2, 5)]
    public string[] dialogueLines;

    [Header("Settings")]
    public bool triggerOnce = true;
    public string dialogueID = "InsecticideTutorial";

    private bool hasTriggered;
    private bool isWaitingForDialogue;

    private string SaveKey =>
        "Dialogue_" + SceneManager.GetActiveScene().name + "_" + dialogueID;

    private void OnTriggerEnter(Collider other)
    {
        InsecticideAbility ability =
            other.GetComponentInParent<InsecticideAbility>();

        if (ability == null)
            return;

        if (!hasTriggered)
        {
            if (triggerOnce &&
                DialogueProgressManager.HasTriggered(SaveKey))
            {
                hasTriggered = true;
            }
            else if (dialogueController != null &&
                     !dialogueController.IsDialogueActive)
            {
                dialogueController.StartDialogue(
                    characterName,
                    dialogueLines
                );

                if (dialogueController.IsDialogueActive)
                {
                    hasTriggered = true;

                    if (triggerOnce)
                    {
                        DialogueProgressManager.MarkTriggered(SaveKey);
                    }

                    // Pause game
                    Time.timeScale = 0f;

                    isWaitingForDialogue = true;

                    StartCoroutine(WaitForDialogueEnd());
                }
            }
        }

        // Collect insecticide
        if (manager != null)
        {
            manager.TryCollect(ability);
        }
    }

    IEnumerator WaitForDialogueEnd()
    {
        while (dialogueController.IsDialogueActive)
        {
            yield return null;
        }

        // Resume game
        Time.timeScale = 1f;

        isWaitingForDialogue = false;
    }

    void OnDisable()
    {
        if (isWaitingForDialogue)
        {
            Time.timeScale = 1f;
            isWaitingForDialogue = false;
        }
    }
}