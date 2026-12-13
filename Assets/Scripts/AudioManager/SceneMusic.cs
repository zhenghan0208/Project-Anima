
using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [Header("Scene Music")]
    public AudioClip music;

    void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("SceneMusic: AudioManager not found!");
            return;
        }

        if (music != null)
        {
            AudioManager.Instance.PlayMusic(music);
        }
    }
}