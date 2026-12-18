
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;

public class ArrowMemoryManager : MonoBehaviour
{
    [Header("Arrow Spawners")]
    public ArrowSpawner arrowSpawner;
    public ArrowSpawner tvArrowSpawner;

    [Header("Screen UI")]
    public GameObject gamePanel;
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public TMP_Text inputText;

    [Header("TV World Space UI")]
    public GameObject tvGamePanel;
    public GameObject tvCorrectPanel;
    public GameObject tvWrongPanel;
    public TMP_Text tvInputText;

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

    [Header("Dance Positions")]
    public Transform danceCenter;
    public Transform danceLeft;
    public Transform danceRight;
    public Transform danceFront;
    public Transform danceBack;

    [Header("Dance Movement")]
    public float danceMoveDuration = 0.25f;
    public float danceReturnDuration = 0.25f;

    [Header("Camera Control")]
    public Behaviour cameraInputController;
    public CinemachineCamera normalCamera;
    public CinemachineCamera danceCamera;
    public int danceCameraPriority = 100;

    [Header("Skip Cheat Code")]
    public bool enableSkipCode = true;

    public KeyCode[] skipSequence =
    {
    KeyCode.X,
    KeyCode.K,
    KeyCode.I,
    KeyCode.P
};

    private int currentSkipIndex;

    private ArrowSpawner.ArrowDirection[] correctSequence;
    private ArrowSpawner.ArrowDirection[] playerSequence;

    private int inputCount;

    private bool isPlaying;
    private bool isAcceptingInput;

    private bool screenSequenceCompleted;
    private bool tvSequenceCompleted;

    private bool movementWasEnabled;
    private bool animatorDriverWasEnabled;
    private bool cameraInputWasEnabled;

    private int normalCameraOldPriority;
    private int danceCameraOldPriority;

    private Vector3 originalPlayerPosition;
    private Quaternion originalPlayerRotation;

    private float originalAnimatorSpeed;

    private CharacterController characterController;
    private bool characterControllerWasEnabled;

    private Transform playerTransform;

    private readonly Queue<Transform> danceQueue =
        new Queue<Transform>();

    private Coroutine danceCoroutine;

    public bool IsPlaying => isPlaying;

    void Start()
    {
        SetPanel(gamePanel, false);
        SetPanel(correctPanel, false);
        SetPanel(wrongPanel, false);

        SetPanel(tvGamePanel, false);
        SetPanel(tvCorrectPanel, false);
        SetPanel(tvWrongPanel, false);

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
        if (!isPlaying)
            return;

        // Check Skip Cheat Code first
        if (enableSkipCode && HandleSkipCode())
            return;

        if (!isAcceptingInput)
            return;

        HandlePlayerInput();
    }

    void SetPanel(GameObject panel, bool state)
    {
        if (panel != null)
            panel.SetActive(state);
    }

    void SetInputText(string message)
    {
        if (inputText != null)
            inputText.text = message;

        if (tvInputText != null)
            tvInputText.text = message;
    }

    // =========================================
    // START PUZZLE
    // =========================================

    public bool StartPuzzle()
    {
        if (isPlaying)
            return false;

        if (arrowSpawner == null ||
            tvArrowSpawner == null ||
            arrowSpawner == tvArrowSpawner)
        {
            Debug.LogError("Arrow Spawners are not assigned correctly!");
            return false;
        }

        if (playerMovementController == null ||
            danceCenter == null ||
            danceLeft == null ||
            danceRight == null ||
            danceFront == null ||
            danceBack == null ||
            danceCamera == null)
        {
            Debug.LogError("Dance Movement references are missing!");
            return false;
        }

        playerTransform = playerMovementController.transform;

        isPlaying = true;

        SaveOriginalPlayerState();

        LockPlayerAndCamera();

        MovePlayerToDanceCenter();

        SwitchToDanceCamera();

        if (!BeginRound())
        {
            arrowSpawner.StopSequence();
            tvArrowSpawner.StopSequence();

            isPlaying = false;

            RestorePlayerAndCamera();

            return false;
        }

        Debug.Log("Dance Puzzle Started!");

        return true;
    }

    void SaveOriginalPlayerState()
    {
        originalPlayerPosition = playerTransform.position;
        originalPlayerRotation = playerTransform.rotation;

        if (playerAnimator != null)
            originalAnimatorSpeed =
                playerAnimator.GetFloat(speedParameter);

        characterController =
            playerTransform.GetComponent<CharacterController>();

        if (characterController != null)
            characterControllerWasEnabled =
                characterController.enabled;
    }

    void LockPlayerAndCamera()
    {
        if (playerMovementController != null)
        {
            movementWasEnabled =
                playerMovementController.enabled;

            playerMovementController.enabled = false;
        }

        if (playerAnimatorDriver != null)
        {
            animatorDriverWasEnabled =
                playerAnimatorDriver.enabled;

            playerAnimatorDriver.enabled = false;
        }

        if (characterController != null)
            characterController.enabled = false;

        if (cameraInputController != null)
        {
            cameraInputWasEnabled =
                cameraInputController.enabled;

            cameraInputController.enabled = false;
        }
    }

    void MovePlayerToDanceCenter()
    {
        playerTransform.position = danceCenter.position;
        playerTransform.rotation = danceCenter.rotation;

        SetAnimationSpeed(0f);
    }

    // =========================================
    // CAMERA
    // =========================================

    void SwitchToDanceCamera()
    {
        if (normalCamera != null)
            normalCameraOldPriority = normalCamera.Priority;

        danceCameraOldPriority = danceCamera.Priority;

        danceCamera.Priority = danceCameraPriority;
    }

    void RestoreCamera()
    {
        if (danceCamera != null)
            danceCamera.Priority = danceCameraOldPriority;

        if (normalCamera != null)
            normalCamera.Priority = normalCameraOldPriority;
    }

    // =========================================
    // ARROW PUZZLE
    // =========================================

    bool BeginRound()
    {
        isAcceptingInput = false;
        inputCount = 0;
        currentSkipIndex = 0;

        screenSequenceCompleted = false;
        tvSequenceCompleted = false;

        SetPanel(correctPanel, false);
        SetPanel(wrongPanel, false);

        SetPanel(tvCorrectPanel, false);
        SetPanel(tvWrongPanel, false);

        SetPanel(gamePanel, true);
        SetPanel(tvGamePanel, true);

        correctSequence =
            new ArrowSpawner.ArrowDirection[arrowCount];

        playerSequence =
            new ArrowSpawner.ArrowDirection[arrowCount];

        GenerateSequence();

        SetInputText("Remember the Arrow Sequence!");

        bool screenStarted = arrowSpawner.StartSequence(
            correctSequence,
            OnScreenSequenceCompleted
        );

        if (!screenStarted)
            return false;

        bool tvStarted = tvArrowSpawner.StartSequence(
            correctSequence,
            OnTVSequenceCompleted
        );

        if (!tvStarted)
        {
            arrowSpawner.StopSequence();
            return false;
        }

        return true;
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

    void OnScreenSequenceCompleted()
    {
        screenSequenceCompleted = true;
        TryEnablePlayerInput();
    }

    void OnTVSequenceCompleted()
    {
        tvSequenceCompleted = true;
        TryEnablePlayerInput();
    }

    void TryEnablePlayerInput()
    {
        if (!screenSequenceCompleted ||
            !tvSequenceCompleted)
            return;

        isAcceptingInput = true;
        inputCount = 0;

        UpdateInputDisplay();

        Debug.Log("Enter your answer!");
    }

    // =========================================
    // PLAYER INPUT
    // =========================================

    void HandlePlayerInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            RecordInput(ArrowSpawner.ArrowDirection.Up);
            QueueDanceStep(danceFront);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            RecordInput(ArrowSpawner.ArrowDirection.Right);
            QueueDanceStep(danceRight);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            RecordInput(ArrowSpawner.ArrowDirection.Down);
            QueueDanceStep(danceBack);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            RecordInput(ArrowSpawner.ArrowDirection.Left);
            QueueDanceStep(danceLeft);
        }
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
        string display = "Your Answer: ";

        for (int i = 0; i < inputCount; i++)
        {
            display += GetArrowSymbol(playerSequence[i]) + " ";
        }

        display += "\n";
        display += inputCount + " / " + arrowCount;

        SetInputText(display);
    }

    string GetArrowSymbol(
        ArrowSpawner.ArrowDirection direction)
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

    // =========================================
    // DANCE MOVEMENT
    // =========================================

    void QueueDanceStep(Transform target)
    {
        if (target == null)
            return;

        danceQueue.Enqueue(target);

        if (danceCoroutine == null)
            danceCoroutine = StartCoroutine(DanceRoutine());
    }

    IEnumerator DanceRoutine()
    {
        while (danceQueue.Count > 0)
        {
            Transform target = danceQueue.Dequeue();

            SetAnimationSpeed(1f);

            yield return MovePlayerSmoothly(
                target.position,
                danceCenter.rotation,
                danceMoveDuration
            );

            SetAnimationSpeed(1f);

            yield return MovePlayerSmoothly(
                danceCenter.position,
                danceCenter.rotation,
                danceReturnDuration
            );

            SetAnimationSpeed(0f);
        }

        danceCoroutine = null;
    }

    IEnumerator MovePlayerSmoothly(
        Vector3 targetPosition,
        Quaternion targetRotation,
        float duration)
    {
        Vector3 startPosition = playerTransform.position;
        Quaternion startRotation = playerTransform.rotation;

        float elapsed = 0f;

        if (duration <= 0f)
        {
            playerTransform.SetPositionAndRotation(
                targetPosition,
                targetRotation
            );

            yield break;
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            float smoothProgress =
                Mathf.SmoothStep(0f, 1f, progress);

            playerTransform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                smoothProgress
            );

            playerTransform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                smoothProgress
            );

            yield return null;
        }

        playerTransform.SetPositionAndRotation(
            targetPosition,
            targetRotation
        );
    }

    void SetAnimationSpeed(float speed)
    {
        if (playerAnimator != null)
            playerAnimator.SetFloat(speedParameter, speed);
    }

    void StopDanceMovement()
    {
        if (danceCoroutine != null)
        {
            StopCoroutine(danceCoroutine);
            danceCoroutine = null;
        }

        danceQueue.Clear();

        if (playerTransform != null && danceCenter != null)
        {
            playerTransform.position = danceCenter.position;
            playerTransform.rotation = danceCenter.rotation;
        }

        SetAnimationSpeed(0f);
    }

    // =========================================
    // ANSWER CHECK
    // =========================================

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
            SetPanel(correctPanel, true);
            SetPanel(tvCorrectPanel, true);

            Debug.Log("Correct Answer!");
        }
        else
        {
            SetPanel(wrongPanel, true);
            SetPanel(tvWrongPanel, true);

            Debug.Log("Wrong Answer!");
        }
    }

    // =========================================
    // RESTART
    // =========================================

    public void RestartPuzzle()
    {
        if (!isPlaying)
            return;

        arrowSpawner.StopSequence();
        tvArrowSpawner.StopSequence();

        StopDanceMovement();

        BeginRound();

        Debug.Log("Puzzle Restarted!");
    }

    // =========================================
    // CLOSE
    // =========================================

    public void ClosePuzzle()
    {
        if (!isPlaying)
            return;

        arrowSpawner.StopSequence();
        tvArrowSpawner.StopSequence();

        StopDanceMovement();

        SetPanel(gamePanel, false);
        SetPanel(correctPanel, false);
        SetPanel(wrongPanel, false);

        SetPanel(tvGamePanel, false);
        SetPanel(tvCorrectPanel, false);
        SetPanel(tvWrongPanel, false);

        RestorePlayerAndCamera();

        isPlaying = false;
        isAcceptingInput = false;

        Debug.Log("Puzzle Closed!");
    }

    // =========================================
    // RESTORE PLAYER AND CAMERA
    // =========================================

    void RestorePlayerAndCamera()
    {
        if (playerTransform != null)
        {
            playerTransform.SetPositionAndRotation(
                originalPlayerPosition,
                originalPlayerRotation
            );
        }

        if (characterController != null)
        {
            characterController.enabled =
                characterControllerWasEnabled;
        }

        SetAnimationSpeed(originalAnimatorSpeed);

        if (playerMovementController != null)
            playerMovementController.enabled = movementWasEnabled;

        if (playerAnimatorDriver != null)
            playerAnimatorDriver.enabled = animatorDriverWasEnabled;

        if (cameraInputController != null)
            cameraInputController.enabled = cameraInputWasEnabled;

        RestoreCamera();
    }

    // =========================================
    // Cheat Code Handling
    // =========================================

    bool HandleSkipCode()
    {
        if (skipSequence == null || skipSequence.Length == 0)
            return false;

        if (!Input.anyKeyDown)
            return false;

        if (Input.GetKeyDown(skipSequence[currentSkipIndex]))
        {
            currentSkipIndex++;

            if (currentSkipIndex >= skipSequence.Length)
            {
                currentSkipIndex = 0;
                SkipPuzzle();
            }

            return true;
        }
        else
        {
            currentSkipIndex = 0;

            if (Input.GetKeyDown(skipSequence[0]))
            {
                currentSkipIndex = 1;
                return true;
            }
        }

        return false;
    }

    void SkipPuzzle()
    {
        if (!isPlaying)
            return;

        Debug.Log("Skip Cheat Code Activated!");

        // Stop arrow sequences
        arrowSpawner.StopSequence();
        tvArrowSpawner.StopSequence();

        // Stop dance movement
        StopDanceMovement();

        // Stop accepting player input
        isAcceptingInput = false;

        // Hide wrong panels
        SetPanel(wrongPanel, false);
        SetPanel(tvWrongPanel, false);

        // Show correct panels
        SetPanel(correctPanel, true);
        SetPanel(tvCorrectPanel, true);

        SetInputText("Correct!");

        Debug.Log("Arrow Memory Puzzle Skipped!");
    }
}