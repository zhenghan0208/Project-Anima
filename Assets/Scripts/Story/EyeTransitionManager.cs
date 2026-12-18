
using UnityEngine;

public static class EyeTransitionManager
{
    private const string EyeOpenedKey = "EyeOpened";

    public static bool HasOpened()
    {
        return PlayerPrefs.GetInt(EyeOpenedKey, 0) == 1;
    }

    public static void SetOpened()
    {
        PlayerPrefs.SetInt(EyeOpenedKey, 1);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        PlayerPrefs.SetInt(EyeOpenedKey, 0);
        PlayerPrefs.Save();
    }
}