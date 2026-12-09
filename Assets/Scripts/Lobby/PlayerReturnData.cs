
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PlayerReturnData
{
    private const string HasPositionKey = "HasReturnPosition";
    private const string SceneKey = "ReturnScene";

    public static bool HasReturnPosition()
    {
        return PlayerPrefs.GetInt(HasPositionKey, 0) == 1;
    }

    public static string GetReturnScene()
    {
        return PlayerPrefs.GetString(SceneKey, "");
    }

    public static void SavePosition(Transform player)
    {
        if (player == null)
            return;

        string currentScene = SceneManager.GetActiveScene().name;

        PlayerPrefs.SetInt(HasPositionKey, 1);
        PlayerPrefs.SetString(SceneKey, currentScene);

        Vector3 position = player.position;
        Quaternion rotation = player.rotation;

        PlayerPrefs.SetFloat("ReturnPosX", position.x);
        PlayerPrefs.SetFloat("ReturnPosY", position.y);
        PlayerPrefs.SetFloat("ReturnPosZ", position.z);

        PlayerPrefs.SetFloat("ReturnRotX", rotation.x);
        PlayerPrefs.SetFloat("ReturnRotY", rotation.y);
        PlayerPrefs.SetFloat("ReturnRotZ", rotation.z);
        PlayerPrefs.SetFloat("ReturnRotW", rotation.w);

        PlayerPrefs.Save();

        Debug.Log("Player position saved in: " + currentScene);
    }

    public static bool RestorePosition(Transform player)
    {
        if (player == null || !HasReturnPosition())
            return false;

        string savedScene = GetReturnScene();
        string currentScene = SceneManager.GetActiveScene().name;

        if (savedScene != currentScene)
            return false;

        Vector3 position = new Vector3(
            PlayerPrefs.GetFloat("ReturnPosX"),
            PlayerPrefs.GetFloat("ReturnPosY"),
            PlayerPrefs.GetFloat("ReturnPosZ")
        );

        Quaternion rotation = new Quaternion(
            PlayerPrefs.GetFloat("ReturnRotX"),
            PlayerPrefs.GetFloat("ReturnRotY"),
            PlayerPrefs.GetFloat("ReturnRotZ"),
            PlayerPrefs.GetFloat("ReturnRotW")
        );

        CharacterController characterController =
            player.GetComponent<CharacterController>();

        if (characterController != null)
            characterController.enabled = false;

        player.SetPositionAndRotation(position, rotation);

        if (characterController != null)
            characterController.enabled = true;

        Debug.Log("Player position restored in: " + currentScene);

        return true;
    }

    public static void ClearPosition()
    {
        PlayerPrefs.DeleteKey(HasPositionKey);
        PlayerPrefs.DeleteKey(SceneKey);

        PlayerPrefs.DeleteKey("ReturnPosX");
        PlayerPrefs.DeleteKey("ReturnPosY");
        PlayerPrefs.DeleteKey("ReturnPosZ");

        PlayerPrefs.DeleteKey("ReturnRotX");
        PlayerPrefs.DeleteKey("ReturnRotY");
        PlayerPrefs.DeleteKey("ReturnRotZ");
        PlayerPrefs.DeleteKey("ReturnRotW");

        PlayerPrefs.Save();

        Debug.Log("Saved player return position cleared.");
    }
}