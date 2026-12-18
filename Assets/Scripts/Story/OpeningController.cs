
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class OpeningController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text narrationText;
    public TMP_Text continueText;

    [Header("Narration")]
    [TextArea(3, 6)]
    public string[] narrationLines;

    [Header("Next Scene")]
    public string nextSceneName = "Lobby";

    private int currentLine = 0;
    private bool isTransitioning;

    void Start()
    {
        Time.timeScale = 1f;

        if (narrationLines == null || narrationLines.Length == 0)
        {
            Debug.LogWarning("No narration lines assigned!");
            LoadNextScene();
            return;
        }

        ShowCurrentLine();
    }

    void Update()
    {
        if (isTransitioning)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    void ShowCurrentLine()
    {
        narrationText.text = narrationLines[currentLine];

        continueText.text =
            currentLine == narrationLines.Length - 1
            ? "Press SPACE to Begin"
            : "Press SPACE to Continue";
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine < narrationLines.Length)
        {
            ShowCurrentLine();
        }
        else
        {
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        isTransitioning = true;
        SceneManager.LoadScene(nextSceneName);
    }
}