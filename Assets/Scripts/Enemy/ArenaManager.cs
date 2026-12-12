
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class ArenaManager : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;

    [Header("Enemy Prefabs")]
    public GameObject normalCockroachPrefab;
    public GameObject bigCockroachPrefab;
    public GameObject flyingCockroachPrefab;

    [Header("Stage 1 - Normal Cockroaches")]
    public int normalCountPerSide = 3;

    [Header("Stage 2 - Normal + Big Cockroaches")]
    public int stage2NormalCountPerSide = 2;
    public int bigCockroachCount = 2;

    [Header("Stage 3 - All Cockroaches")]
    public int stage3NormalCountPerSide = 2;
    public int stage3BigCockroachCount = 2;
    public int flyingCountPerSide = 3;

    [Header("UI")]
    public TMP_Text stageText;
    public TMP_Text enemyCountText;
    public GameObject victoryPanel;

    [Header("Stage Settings")]
    public float nextStageDelay = 2f;

    [Header("Victory Transition")]
    public string nextSceneName;
    public float displayTime = 5f;

    [Header("Spawn Settings")]
    public float spawnInterval = 0.5f;
    public float spawnRandomOffsetX = 1.2f;

    [Header("Phase BGM")]
    public AudioClip stage1BGM;
    public AudioClip stage2BGM;
    public AudioClip stage3BGM;
    public AudioClip victoryBGM;

    // ==============================
    // CAMERA SETTINGS
    // ==============================

    [Header("Sequence Camera")]
    public CinemachineCamera sequenceCamera;

    [Header("Intro Camera")]
    public Transform cameraStartPoint;
    public Transform cameraEndPoint;
    public float introMoveDuration = 3f;

    [Header("Spawn Camera")]
    public Transform leftCameraPoint;
    public Transform rightCameraPoint;

    [Header("Camera Settings")]
    public int sequenceCameraPriority = 100;
    public float cameraMoveDuration = 1f;
    public float cameraReturnBlendWait = 1f;

    private int originalCameraPriority;
    private bool sequenceCameraActive;

    private readonly HashSet<GameObject> activeEnemies =
        new HashSet<GameObject>();

    private int currentStage = 0;
    private bool stageStarted;
    private bool changingStage;
    private bool gameWon;

    void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        UpdateEnemyCountUI();

        StartCoroutine(ArenaIntroRoutine());
    }

    // ==============================
    // INTRO CAMERA
    // ==============================

    IEnumerator ArenaIntroRoutine()
    {
        if (sequenceCamera != null)
        {
            originalCameraPriority = sequenceCamera.Priority;

            ActivateSequenceCamera();

            if (cameraStartPoint != null)
            {
                sequenceCamera.transform.SetPositionAndRotation(
                    cameraStartPoint.position,
                    cameraStartPoint.rotation
                );
            }

            yield return null;

            if (cameraEndPoint != null)
            {
                yield return StartCoroutine(
                    MoveCameraTo(
                        cameraEndPoint,
                        introMoveDuration
                    )
                );
            }
            else
            {
                Debug.LogWarning(
                    "ArenaManager: Camera End Point is missing!"
                );
            }

            ReturnCameraToPlayer();
        }

        StartStage(1);
    }

    // ==============================
    // CAMERA MOVEMENT
    // ==============================

    void ActivateSequenceCamera()
    {
        if (sequenceCamera == null)
            return;

        if (!sequenceCameraActive)
        {
            if (Camera.main != null)
            {
                sequenceCamera.transform.SetPositionAndRotation(
                    Camera.main.transform.position,
                    Camera.main.transform.rotation
                );
            }

            sequenceCamera.Priority = sequenceCameraPriority;
            sequenceCameraActive = true;
        }
    }

    IEnumerator MoveCameraTo(Transform target, float duration)
    {
        if (sequenceCamera == null || target == null)
            yield break;

        Vector3 startPosition =
            sequenceCamera.transform.position;

        Quaternion startRotation =
            sequenceCamera.transform.rotation;

        Vector3 targetPosition = target.position;
        Quaternion targetRotation = target.rotation;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = duration > 0f
                ? Mathf.Clamp01(timer / duration)
                : 1f;

            t = Mathf.SmoothStep(0f, 1f, t);

            sequenceCamera.transform.position =
                Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    t
                );

            sequenceCamera.transform.rotation =
                Quaternion.Slerp(
                    startRotation,
                    targetRotation,
                    t
                );

            yield return null;
        }

        sequenceCamera.transform.SetPositionAndRotation(
            targetPosition,
            targetRotation
        );
    }

    void ReturnCameraToPlayer()
    {
        if (sequenceCamera == null)
            return;

        sequenceCamera.Priority = originalCameraPriority;
        sequenceCameraActive = false;
    }

    IEnumerator MoveCameraAndReturnToPlayer(Transform target)
    {
        if (sequenceCamera == null || target == null)
            yield break;

        ActivateSequenceCamera();

        yield return StartCoroutine(
            MoveCameraTo(target, cameraMoveDuration)
        );
    }

    IEnumerator ReturnCameraRoutine()
    {
        ReturnCameraToPlayer();

        yield return new WaitForSeconds(cameraReturnBlendWait);
    }

    // ==============================
    // STAGE SYSTEM
    // ==============================

    void StartStage(int stage)
    {
        currentStage = stage;
        PlayStageBGM(currentStage);

        stageStarted = false;
        changingStage = false;

        if (stageText != null)
            stageText.text = "Stage " + currentStage;

        StartCoroutine(StageSpawnSequence());
    }

    IEnumerator StageSpawnSequence()
    {
        ActivateSequenceCamera();

        yield return null;

        // LEFT SIDE
        if (leftCameraPoint != null)
        {
            yield return StartCoroutine(
                MoveCameraTo(leftCameraPoint, cameraMoveDuration)
            );
        }

        switch (currentStage)
        {
            case 1:
                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        normalCockroachPrefab,
                        normalCountPerSide,
                        leftSpawnPoint
                    )
                );
                break;

            case 2:
                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        normalCockroachPrefab,
                        stage2NormalCountPerSide,
                        leftSpawnPoint
                    )
                );

                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        bigCockroachPrefab,
                        Mathf.CeilToInt(bigCockroachCount / 2f),
                        leftSpawnPoint
                    )
                );
                break;

            case 3:
                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        normalCockroachPrefab,
                        stage3NormalCountPerSide,
                        leftSpawnPoint
                    )
                );

                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        bigCockroachPrefab,
                        Mathf.CeilToInt(stage3BigCockroachCount / 2f),
                        leftSpawnPoint
                    )
                );

                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        flyingCockroachPrefab,
                        flyingCountPerSide,
                        leftSpawnPoint
                    )
                );
                break;
        }

        // RIGHT SIDE
        if (rightCameraPoint != null)
        {
            yield return StartCoroutine(
                MoveCameraTo(rightCameraPoint, cameraMoveDuration)
            );
        }

        switch (currentStage)
        {
            case 1:
                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        normalCockroachPrefab,
                        normalCountPerSide,
                        rightSpawnPoint
                    )
                );
                break;

            case 2:
                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        normalCockroachPrefab,
                        stage2NormalCountPerSide,
                        rightSpawnPoint
                    )
                );

                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        bigCockroachPrefab,
                        bigCockroachCount / 2,
                        rightSpawnPoint
                    )
                );
                break;

            case 3:
                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        normalCockroachPrefab,
                        stage3NormalCountPerSide,
                        rightSpawnPoint
                    )
                );

                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        bigCockroachPrefab,
                        stage3BigCockroachCount / 2,
                        rightSpawnPoint
                    )
                );

                yield return StartCoroutine(
                    SpawnOnSideRoutine(
                        flyingCockroachPrefab,
                        flyingCountPerSide,
                        rightSpawnPoint
                    )
                );
                break;
        }

        // RETURN TO PLAYER
        yield return StartCoroutine(ReturnCameraRoutine());

        stageStarted = true;

        UpdateEnemyCountUI();

        CheckStageCleared();
    }

    IEnumerator SpawnOnSideRoutine(
        GameObject prefab,
        int count,
        Transform spawnPoint
    )
    {
        for (int i = 0; i < count; i++)
        {
            if (spawnPoint != null)
            {
                Vector3 position = spawnPoint.position;

                position.x += Random.Range(
                    -spawnRandomOffsetX,
                    spawnRandomOffsetX
                );

                SpawnEnemy(prefab, spawnPoint, position);
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // ==============================
    // ORIGINAL SPAWN FUNCTIONS
    // ==============================

    IEnumerator SpawnStage2Routine()
    {
        yield return StartCoroutine(
            SpawnFromBothSidesRoutine(
                normalCockroachPrefab,
                stage2NormalCountPerSide
            )
        );

        yield return StartCoroutine(
            SpawnMultipleRoutine(
                bigCockroachPrefab,
                bigCockroachCount
            )
        );
    }

    IEnumerator SpawnStage3Routine()
    {
        yield return StartCoroutine(
            SpawnFromBothSidesRoutine(
                normalCockroachPrefab,
                stage3NormalCountPerSide
            )
        );

        yield return StartCoroutine(
            SpawnMultipleRoutine(
                bigCockroachPrefab,
                stage3BigCockroachCount
            )
        );

        yield return StartCoroutine(
            SpawnFromBothSidesRoutine(
                flyingCockroachPrefab,
                flyingCountPerSide
            )
        );
    }

    IEnumerator SpawnFromBothSidesRoutine(
        GameObject prefab,
        int countPerSide
    )
    {
        int total = countPerSide * 2;

        for (int i = 0; i < total; i++)
        {
            Transform spawnPoint = (i % 2 == 0)
                ? leftSpawnPoint
                : rightSpawnPoint;

            if (spawnPoint != null)
            {
                Vector3 position = spawnPoint.position;

                position.x += Random.Range(
                    -spawnRandomOffsetX,
                    spawnRandomOffsetX
                );

                SpawnEnemy(prefab, spawnPoint, position);
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    IEnumerator SpawnMultipleRoutine(GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Transform point = (i % 2 == 0)
                ? leftSpawnPoint
                : rightSpawnPoint;

            SpawnEnemy(prefab, point);

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public GameObject SpawnEnemy(GameObject prefab, Transform spawnPoint)
    {
        if (prefab == null || spawnPoint == null)
        {
            Debug.LogWarning(
                "ArenaManager: Prefab or spawn point is missing."
            );
            return null;
        }

        GameObject enemy = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        RegisterEnemy(enemy);

        return enemy;
    }

    public GameObject SpawnEnemy(
        GameObject prefab,
        Transform spawnPoint,
        Vector3 position
    )
    {
        if (prefab == null || spawnPoint == null)
        {
            Debug.LogWarning(
                "ArenaManager: Prefab or spawn point is missing."
            );
            return null;
        }

        GameObject enemy = Instantiate(
            prefab,
            position,
            spawnPoint.rotation
        );

        RegisterEnemy(enemy);

        return enemy;
    }

    // ==============================
    // ENEMY REGISTRATION
    // ==============================

    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy == null)
            return;

        activeEnemies.Add(enemy);

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
            health.arenaManager = this;

        UpdateEnemyCountUI();
    }

    public void UnregisterEnemy(GameObject enemy)
    {
        if (enemy == null)
            return;

        activeEnemies.Remove(enemy);

        UpdateEnemyCountUI();

        CheckStageCleared();
    }

    void UpdateEnemyCountUI()
    {
        if (enemyCountText != null)
        {
            enemyCountText.text =
                "Enemies: " + activeEnemies.Count;
        }
    }

    // ==============================
    // STAGE CLEAR
    // ==============================

    void CheckStageCleared()
    {
        if (!stageStarted || changingStage || gameWon)
            return;

        if (activeEnemies.Count > 0)
            return;

        changingStage = true;

        StartCoroutine(NextStage());
    }

    IEnumerator NextStage()
    {
        yield return new WaitForSeconds(nextStageDelay);

        if (gameWon)
            yield break;

        if (currentStage >= 3)
        {
            WinGame();
        }
        else
        {
            StartStage(currentStage + 1);
        }
    }

    // ==============================
    // VICTORY
    // ==============================

    void WinGame()
    {
        stageStarted = false;
        gameWon = true;

        if (stageText != null)
            stageText.text = "Victory!";

        if (enemyCountText != null)
            enemyCountText.text = "Enemies: 0";

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        if (AudioManager.Instance != null && victoryBGM != null)
        {
            AudioManager.Instance.PlayMusic(victoryBGM);
        }

        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            player.StartCelebration();
        }

        StartCoroutine(VictoryTransitionRoutine());

        Debug.Log("Arena completed!");
    }

    IEnumerator VictoryTransitionRoutine()
    {
        yield return new WaitForSecondsRealtime(displayTime);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning(
                "ArenaManager: Next Scene Name is empty!"
            );
        }
    }

    // ==============================
    // BGM
    // ==============================

    void PlayStageBGM(int stage)
    {
        if (AudioManager.Instance == null)
            return;

        AudioClip clip = null;

        switch (stage)
        {
            case 1:
                clip = stage1BGM;
                break;

            case 2:
                clip = stage2BGM;
                break;

            case 3:
                clip = stage3BGM;
                break;
        }

        if (clip != null)
        {
            AudioManager.Instance.PlayMusic(clip);
        }
    }
}