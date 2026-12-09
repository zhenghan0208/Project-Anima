
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ArrowMemoryManager : MonoBehaviour
{
    [Header("Arrow Spawner")]
    public ArrowSpawner arrowSpawner;

    [Header("UI")]
    public GameObject gamePanel;
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public TMP_Text inputText;

    [Header("Result Buttons")]
    public Button restartButton;
    public Button closeButton;

    [Header("Puzzle Settings")]
    public int arrowCount = 8;

    [Header("Player Control")]
    public Behaviour playerMovementController;
    public Behaviour playerAnimatorDriver;
    public Animator playerAnimator;
    public string speedParameter = "Speed";

    [Header("Camera Control")]
    public Behaviour cameraInputController;

    private ArrowSpawner.ArrowDirection[] correctSequence;
    private ArrowSpawner.ArrowDirection[] playerSequence;

    private int inputCount;

    private bool isPlaying;
    private bool isAcceptingInput;

    private bool movementWasEnabled;
    private bool animatorDriverWasEnabled;
    private bool cameraInputWasEnabled;

    public bool IsPlaying => isPlaying;

    void Start()
    {
        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (correctPanel != null)
            correctPanel.SetActive(false);

        if (wrongPanel != null)
            wrongPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartPuzzle);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePuzzle);
    }

    void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartPuzzle);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePuzzle);
    }

    void Update()
    {
        if (!isPlaying || !isAcceptingInput)
            return;

        HandlePlayerInput();
    }

    public bool StartPuzzle()
    {
        if (isPlaying)
            return false;

        if (arrowSpawner == null)
        {
            Debug.LogError("ArrowMemoryManager: ArrowSpawner is missing!");
            return false;
        }

        isPlaying = true;

        LockPlayerAndCamera();
        BeginRound();

        return true;
    }

    void BeginRound()
    {
        isAcceptingInput = false;
        inputCount = 0;

        if (correctPanel != null)
            correctPanel.SetActive(false);

        if (wrongPanel != null)
            wrongPanel.SetActive(false);

        if (gamePanel != null)
            gamePanel.SetActive(true);

        correctSequence =
            new ArrowSpawner.ArrowDirection[arrowCount];

        playerSequence =
            new ArrowSpawner.ArrowDirection[arrowCount];

        GenerateSequence();

        if (inputText != null)
            inputText.text = "Remember the Arrow Sequence!";

        arrowSpawner.StartSequence(
            correctSequence,
            OnSequenceCompleted
        );
    }

    void GenerateSequence()
    {
        for (int i = 0; i < arrowCount; i++)
        {
            correctSequence[i] =
                (ArrowSpawner.ArrowDirection)Random.Range(0, 4);
        }

        Debug.Log("New Arrow Sequence:");

        foreach (var direction in correctSequence)
            Debug.Log(direction);
    }

    void OnSequenceCompleted()
    {
        isAcceptingInput = true;
        inputCount = 0;

        UpdateInputDisplay();

        Debug.Log("Enter the correct arrow sequence!");
    }

    void HandlePlayerInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
            RecordInput(ArrowSpawner.ArrowDirection.Up);

        else if (Input.GetKeyDown(KeyCode.D))
            RecordInput(ArrowSpawner.ArrowDirection.Right);

        else if (Input.GetKeyDown(KeyCode.S))
            RecordInput(ArrowSpawner.ArrowDirection.Down);

        else if (Input.GetKeyDown(KeyCode.A))
            RecordInput(ArrowSpawner.ArrowDirection.Left);
    }

    void RecordInput(ArrowSpawner.ArrowDirection direction)
    {
        if (inputCount >= arrowCount)
            return;

        playerSequence[inputCount] = direction;
        inputCount++;

        UpdateInputDisplay();

        if (inputCount >= arrowCount)
            CheckAnswer();
    }

    void UpdateInputDisplay()
    {
        if (inputText == null)
            return;

        string display = "Your Answer: ";

        for (int i = 0; i < inputCount; i++)
        {
            display += GetArrowSymbol(playerSequence[i]) + " ";
        }

        display += "\n";
        display += inputCount + " / " + arrowCount;

        inputText.text = display;
    }

    string GetArrowSymbol(ArrowSpawner.ArrowDirection direction)
    {
        switch (direction)
        {
            case ArrowSpawner.ArrowDirection.Up:
                return "↑";

            case ArrowSpawner.ArrowDirection.Right:
                return "→";

            case ArrowSpawner.ArrowDirection.Down:
                return "↓";

            case ArrowSpawner.ArrowDirection.Left:
                return "←";
        }

        return "";
    }

    void CheckAnswer()
    {
        isAcceptingInput = false;

        bool isCorrect = true;

        for (int i = 0; i < arrowCount; i++)
        {
            if (playerSequence[i] != correctSequence[i])
            {
                isCorrect = false;
                break;
            }
        }

        if (isCorrect)
        {
            if (correctPanel != null)
                correctPanel.SetActive(true);

            Debug.Log("Correct Answer!");
        }
        else
        {
            if (wrongPanel != null)
                wrongPanel.SetActive(true);

            Debug.Log("Wrong Answer!");
        }
    }

    // WRONG PANEL: Restart Button
    public void RestartPuzzle()
    {
        if (!isPlaying)
            return;

        arrowSpawner.StopSequence();

        BeginRound();

        Debug.Log("Puzzle Restarted!");
    }

    // CORRECT PANEL: Close Button
    public void ClosePuzzle()
    {
        if (!isPlaying)
            return;

        arrowSpawner.StopSequence();

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (correctPanel != null)
            correctPanel.SetActive(false);

        if (wrongPanel != null)
            wrongPanel.SetActive(false);

        UnlockPlayerAndCamera();

        isPlaying = false;
        isAcceptingInput = false;

        Debug.Log("Puzzle Closed!");
    }

    void LockPlayerAndCamera()
    {
        if (playerMovementController != null)
        {
            movementWasEnabled = playerMovementController.enabled;
            playerMovementController.enabled = false;
        }

        // 暂停 Animator Driver，避免它把 Speed 改回 0
        if (playerAnimatorDriver != null)
        {
            animatorDriverWasEnabled = playerAnimatorDriver.enabled;
            playerAnimatorDriver.enabled = false;
        }

        // Animator 本身保持开启，持续播放 Walk Animation
        if (playerAnimator != null)
            playerAnimator.SetFloat(speedParameter, 1f);

        if (cameraInputController != null)
        {
            cameraInputWasEnabled = cameraInputController.enabled;
            cameraInputController.enabled = false;
        }
    }

    void UnlockPlayerAndCamera()
    {
        ThirdPersonPlayerController player =
            playerMovementController as ThirdPersonPlayerController;

        if (playerAnimator != null)
            playerAnimator.SetFloat(speedParameter, 0f);

        if (playerMovementController != null)
            playerMovementController.enabled = movementWasEnabled;

        if (playerAnimatorDriver != null)
            playerAnimatorDriver.enabled = animatorDriverWasEnabled;

        if (cameraInputController != null)
            cameraInputController.enabled = cameraInputWasEnabled;
    }
}