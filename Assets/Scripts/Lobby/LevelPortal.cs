
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour, IInteractable
{
    [Header("Level Settings")]
    public int levelNumber = 1;

    [Header("Scene")]
    public string sceneName;

    [Header("UI")]
    public string interactText = "Press E to Interact";
    public string lockedText = "Level Locked!";

    private Transform currentPlayer;

    public void Interact()
    {
        // 检查关卡是否解锁
        if (!LevelUnlockManager.IsLevelUnlocked(levelNumber))
        {
            Debug.Log("Level " + levelNumber + " is Locked!");
            return;
        }

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("LevelPortal: Scene Name is empty!");
            return;
        }

        // 保留原本的传送位置记录功能
        string savedScene = PlayerReturnData.GetReturnScene();

        if (!PlayerReturnData.HasReturnPosition() ||
            sceneName != savedScene)
        {
            if (currentPlayer != null)
            {
                PlayerReturnData.SavePosition(currentPlayer);
            }
        }

        SceneManager.LoadScene(sceneName);
    }

    public string GetInteractText()
    {
        if (!LevelUnlockManager.IsLevelUnlocked(levelNumber))
            return lockedText;

        return interactText;
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerInteract interact =
            other.GetComponentInParent<PlayerInteract>();

        if (interact == null)
            return;

        currentPlayer = interact.transform;
        interact.SetInteractable(this);
    }

    void OnTriggerExit(Collider other)
    {
        PlayerInteract interact =
            other.GetComponentInParent<PlayerInteract>();

        if (interact == null)
            return;

        if (currentPlayer == interact.transform)
        {
            interact.ClearInteractable();
            currentPlayer = null;
        }
    }
}