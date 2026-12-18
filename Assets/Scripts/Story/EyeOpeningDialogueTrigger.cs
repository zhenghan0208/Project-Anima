
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EyeOpeningDialogueTrigger : MonoBehaviour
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
    public string dialogueID;

    [Header("Eye Opening")]
    public Volume volume;
    public float openingDuration = 2f;

    private Vignette vignette;
    private bool hasTriggered;
    private bool isOpening;

    private PlayerController platformerPlayer;
    private PlayerInput platformerInput;
    private ThirdPersonPlayerController lobbyPlayer;

    private string SaveKey =>
        "Dialogue_" + SceneManager.GetActiveScene().name + "_" + dialogueID;

    void Start()
    {
        if (volume != null &&
            volume.profile != null &&
            volume.profile.TryGet(out vignette))
        {
            vignette.intensity.value =
                EyeTransitionManager.HasOpened() ? 0f : 1f;
        }
        else
        {
            Debug.LogError("EyeOpeningDialogueTrigger: Vignette not found!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (EyeTransitionManager.HasOpened())
            return;

        if (hasTriggered || isOpening)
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

        platformerPlayer =
            other.GetComponentInParent<PlayerController>();

        if (platformerPlayer != null)
            platformerInput = platformerPlayer.GetComponent<PlayerInput>();

        lobbyPlayer =
            other.GetComponentInParent<ThirdPersonPlayerController>();

        if (platformerPlayer == null && lobbyPlayer == null)
            return;

        if (dialogueController == null)
            return;

        if (dialogueController.IsDialogueActive)
            return;

        // Start opening dialogue
        dialogueController.StartDialogue(characterName, dialogueLines);

        if (!dialogueController.IsDialogueActive)
            return;

        hasTriggered = true;

        if (triggerOnce)
            DialogueProgressManager.MarkTriggered(SaveKey);

        StartCoroutine(WaitForDialogueEnd());
    }

    IEnumerator WaitForDialogueEnd()
    {
        // Wait until opening dialogue finishes
        while (dialogueController.IsDialogueActive)
        {
            yield return null;
        }

        isOpening = true;

        // Lock player during eye opening
        if (platformerPlayer != null)
            platformerPlayer.SetFrozen(true);

        if (platformerInput != null)
            platformerInput.SetInputLocked(true);

        if (lobbyPlayer != null)
            lobbyPlayer.SetControlsLocked(true);

        // Play eye opening animation
        if (vignette != null)
        {
            float timer = 0f;

            while (timer < openingDuration)
            {
                timer += Time.unscaledDeltaTime;

                vignette.intensity.value =
                    Mathf.Lerp(1f, 0f, timer / openingDuration);

                yield return null;
            }

            vignette.intensity.value = 0f;
            EyeTransitionManager.SetOpened();
        }

        // Unlock player
        if (platformerInput != null)
        {
            platformerInput.ResetMovementAbilities();
            platformerInput.SetInputLocked(false);
        }

        if (platformerPlayer != null)
            platformerPlayer.SetFrozen(false);

        if (lobbyPlayer != null)
            lobbyPlayer.SetControlsLocked(false);

        isOpening = false;

        // Start tutorial dialogue
        if (tutorialDialogueLines != null &&
            tutorialDialogueLines.Length > 0)
        {
            dialogueController.StartDialogue(
                tutorialCharacterName,
                tutorialDialogueLines
            );
        }
    }
}