
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene")]
    public string lobbySceneName = "Lobby";

    [Header("UI")]
    public GameObject settingsPanel;

    void Start()
    {
        Time.timeScale = 1f;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // New Game
    public void Play()
    {
        PlayerReturnData.ClearPosition();

        LevelUnlockManager.ResetProgress();

        // Reset Camera Animation and Player Position Records
        LevelUnlockEnvironment.ResetCameraAnimationRecords();

        PlayerPrefs.Save();

        SceneManager.LoadScene(lobbySceneName);
    }

    // Continue Previous Game
    public void Continue()
    {
        string savedScene = PlayerReturnData.GetReturnScene();

        if (PlayerReturnData.HasReturnPosition() &&
            !string.IsNullOrEmpty(savedScene))
        {
            SceneManager.LoadScene(savedScene);
        }
        else
        {
            SceneManager.LoadScene(lobbySceneName);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Quit Game
    public void Quit()
    {
        SaveCurrentPlayerPosition();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void SaveCurrentPlayerPosition()
    {
        PlayerPositionRestorer player =
            FindFirstObjectByType<PlayerPositionRestorer>();

        if (player != null)
        {
            PlayerReturnData.SavePosition(player.transform);
        }
        else
        {
            Debug.LogWarning("PlayerPositionRestorer not found!");
        }
    }
}