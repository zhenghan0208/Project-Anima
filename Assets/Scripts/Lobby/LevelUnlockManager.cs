
using UnityEngine;

public static class LevelUnlockManager
{
    private const string UnlockedLevelKey = "HighestUnlockedLevel";

    // 默认只有 Level 1 解锁
    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(UnlockedLevelKey, 1);
    }

    // 检查指定关卡是否已经解锁
    public static bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber <= GetHighestUnlockedLevel();
    }

    // 解锁指定关卡
    public static void UnlockLevel(int levelNumber)
    {
        int currentLevel = GetHighestUnlockedLevel();

        if (levelNumber > currentLevel)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, levelNumber);
            PlayerPrefs.Save();

            LevelUnlockEnvironment[] environments = Object.FindObjectsByType<LevelUnlockEnvironment>(FindObjectsSortMode.None);

            foreach (LevelUnlockEnvironment environment in environments)
            {
                environment.UpdateEnvironment();
            }

            Debug.Log("Level " + levelNumber + " Unlocked!");
        }
    }

    // 完成当前关卡，自动解锁下一关
    public static void CompleteLevel(int currentLevel)
    {
        UnlockLevel(currentLevel + 1);
    }

    // 新游戏：重置为只有 Level 1 解锁
    public static void ResetProgress()
    {
        PlayerPrefs.SetInt(UnlockedLevelKey, 1);
        PlayerPrefs.Save();
    }
}