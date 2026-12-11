
using UnityEngine;

public class LobbyBGMZone : MonoBehaviour
{
    [Header("BGM Settings")]
    public AudioClip bgm;

    [Tooltip("Higher priority wins when zones overlap.")]
    public int priority = 0;

    [Header("Manager")]
    public LobbyBGMManager bgmManager;

    void Awake()
    {
        if (bgmManager == null)
        {
            bgmManager =
                FindFirstObjectByType<LobbyBGMManager>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        ThirdPersonPlayerController player =
            other.GetComponentInParent<ThirdPersonPlayerController>();

        if (player == null)
            return;

        if (bgmManager != null)
            bgmManager.EnterZone(this);
    }

    void OnTriggerExit(Collider other)
    {
        ThirdPersonPlayerController player =
            other.GetComponentInParent<ThirdPersonPlayerController>();

        if (player == null)
            return;

        if (bgmManager != null)
            bgmManager.ExitZone(this);
    }

    void OnDisable()
    {
        if (bgmManager != null)
            bgmManager.ExitZone(this);
    }
}