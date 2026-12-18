
using UnityEngine;
using TMPro;

public class DialogueController : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialoguePanel;
    public TMP_Text characterNameText;
    public TMP_Text dialogueText;
    public TMP_Text continueText;

    [Header("Player - 2.5D Platformer")]
    public PlayerController platformerPlayer;
    public PlayerInput platformerInput;

    [Header("Player - 3D Lobby")]
    public ThirdPersonPlayerController lobbyPlayer;

    private string[] currentLines;
    private int currentLineIndex;
    private bool isDialogueActive;

    public bool IsDialogueActive => isDialogueActive;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (!isDialogueActive)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    public void StartDialogue(string characterName, string[] lines)
    {
        if (isDialogueActive || lines == null || lines.Length == 0)
            return;

        currentLines = lines;
        currentLineIndex = 0;
        isDialogueActive = true;

        dialoguePanel.SetActive(true);

        // Lock 2.5D Platformer Player
        if (platformerPlayer != null)
            platformerPlayer.SetRead(true);

        if (platformerInput != null)
        {
            platformerInput.SetInputLocked(true);
            platformerInput.ResetMovementAbilities();
        }

        // Lock 3D Lobby Player
        if (lobbyPlayer != null)
            lobbyPlayer.SetControlsLocked(true);

        characterNameText.text = characterName;

        ShowCurrentLine();
    }

    void ShowCurrentLine()
    {
        dialogueText.text = currentLines[currentLineIndex];

        continueText.text =
            currentLineIndex == currentLines.Length - 1
            ? "Press SPACE to Close"
            : "Press SPACE to Continue";
    }

    void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex < currentLines.Length)
        {
            ShowCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        isDialogueActive = false;

        dialoguePanel.SetActive(false);
        currentLines = null;

        // Unlock 2.5D Platformer Player
        if (platformerInput != null)
        {
            platformerInput.ResetMovementAbilities();
            platformerInput.SetInputLocked(false);
        }

        if (platformerPlayer != null)
            platformerPlayer.SetRead(false);

        // Unlock 3D Lobby Player
        if (lobbyPlayer != null)
            lobbyPlayer.SetControlsLocked(false);
    }
}