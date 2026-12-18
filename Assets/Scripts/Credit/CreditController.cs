
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditController : MonoBehaviour
{
    [Header("UI")]
    public RectTransform creditText;
    public RectTransform creditImage;

    [Header("Scroll Settings")]
    public float scrollSpeed = 50f;
    public float endPosition = 1000f;

    [Header("End Settings")]
    public float endWaitTime = 3f;

    [Header("Next Scene")]
    public string nextSceneName = "MainMenu";

    private bool hasEnded = false;

    void Start()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (hasEnded)
            return;

        // Scroll Text upward
        creditText.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        // Scroll Image upward
        creditImage.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        // Check whether credits have reached the end
        if (creditText.anchoredPosition.y >= endPosition)
        {
            hasEnded = true;
            StartCoroutine(LoadNextScene());
        }
    }

    IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(endWaitTime);

        SceneManager.LoadScene(nextSceneName);
    }
}