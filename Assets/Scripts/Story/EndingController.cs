
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndingController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text narrationText;
    public TMP_Text continueText;

    [Header("Narration")]
    [TextArea(3, 6)]
    public string[] narrationLines;

    [Header("Next Scene")]
    public string nextSceneName = "Credit";

    private int currentLine = 0;

    void Start()
    {
        Time.timeScale = 1f;

        if (narrationLines == null || narrationLines.Length == 0)
        {
            Debug.LogWarning("No ending narration lines assigned!");
            LoadNextScene();
            return;
        }

        ShowCurrentLine();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    void ShowCurrentLine()
    {
        narrationText.text = narrationLines[currentLine];

        if (currentLine == narrationLines.Length - 1)
        {
            continueText.text = "Press SPACE to Finish";
        }
        else
        {
            continueText.text = "Press SPACE to Continue";
        }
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
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}