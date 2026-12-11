
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageClearUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;

    [Header("Level Unlock")]
    public int levelNumber = 1;

    [Header("Next Level")]
    public string nextSceneName;
    public float displayTime = 5f;

    [Header("Audio")]
    public AudioClip stageClearMusic;

    [Header("Skip Cheat Code")]
    public bool enableSkipCode = true;

    public KeyCode[] skipSequence =
    {
        KeyCode.S,
        KeyCode.K,
        KeyCode.I,
        KeyCode.P
    };

    private int currentSkipIndex;
    private bool isShowing;
    private bool isSkipping;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void Update()
    {
        if (!enableSkipCode || isSkipping || isShowing)
            return;

        if (Input.anyKeyDown)
        {
            if (Input.GetKeyDown(skipSequence[currentSkipIndex]))
            {
                currentSkipIndex++;

                if (currentSkipIndex >= skipSequence.Length)
                {
                    SkipLevel();
                }
            }
            else
            {
                currentSkipIndex = 0;

                if (Input.GetKeyDown(skipSequence[0]))
                {
                    currentSkipIndex = 1;
                }
            }
        }
    }

    public void ShowStageClear(AbilityType ability)
    {
        if (isShowing)
            return;

        isShowing = true;

        // 解锁下一关
        LevelUnlockManager.CompleteLevel(levelNumber);

        Debug.Log("Completed Level: " + levelNumber);
        Debug.Log("Highest Unlocked Level: " +
            LevelUnlockManager.GetHighestUnlockedLevel());

        // 显示 UI
        if (panel != null)
            panel.SetActive(true);

        // 播放音乐
        if (AudioManager.Instance != null &&
            stageClearMusic != null)
        {
            AudioManager.Instance.PlayMusic(stageClearMusic);
        }

        // 播放庆祝动画
        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            player.StartCelebration();
        }

        StartCoroutine(StageClearRoutine());
    }

    IEnumerator StageClearRoutine()
    {
        yield return new WaitForSecondsRealtime(displayTime);

        LoadNextScene();
    }

    void SkipLevel()
    {
        if (isSkipping || isShowing)
            return;

        isSkipping = true;

        Debug.Log("Skip Cheat Code Activated!");

        ShowStageClear(default);
    }

    void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning(
                "StageClearUI: Next Scene Name is empty!"
            );
        }
    }
}