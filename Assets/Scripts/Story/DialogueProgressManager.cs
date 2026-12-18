
using System.Collections.Generic;
using UnityEngine;

public static class DialogueProgressManager
{
    private const string RegistryKey = "TriggeredDialogueRegistry";

    public static bool HasTriggered(string id)
    {
        return PlayerPrefs.GetInt(id, 0) == 1;
    }

    public static void MarkTriggered(string id)
    {
        PlayerPrefs.SetInt(id, 1);

        string registry = PlayerPrefs.GetString(RegistryKey, "");

        List<string> ids = new List<string>(
            registry.Split(new char[] { ';' },
            System.StringSplitOptions.RemoveEmptyEntries)
        );

        if (!ids.Contains(id))
        {
            ids.Add(id);
            PlayerPrefs.SetString(RegistryKey, string.Join(";", ids));
        }

        PlayerPrefs.Save();
    }

    public static void ResetAll()
    {
        string registry = PlayerPrefs.GetString(RegistryKey, "");

        string[] ids = registry.Split(
            new char[] { ';' },
            System.StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string id in ids)
        {
            PlayerPrefs.DeleteKey(id);
        }

        PlayerPrefs.DeleteKey(RegistryKey);
        PlayerPrefs.Save();
    }
}