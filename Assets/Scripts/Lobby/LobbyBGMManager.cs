
using System.Collections.Generic;
using UnityEngine;

public class LobbyBGMManager : MonoBehaviour
{
    [Header("Default BGM (Optional)")]
    public AudioClip defaultBGM;

    private readonly List<LobbyBGMZone> activeZones =
        new List<LobbyBGMZone>();

    private AudioClip currentClip;

    void Start()
    {
        if (defaultBGM != null)
            PlayBGM(defaultBGM);
    }

    public void EnterZone(LobbyBGMZone zone)
    {
        if (zone == null)
            return;

        // 避免重复登记
        activeZones.Remove(zone);
        activeZones.Add(zone);

        UpdateBGM();
    }

    public void ExitZone(LobbyBGMZone zone)
    {
        if (zone == null)
            return;

        activeZones.Remove(zone);

        UpdateBGM();
    }

    void UpdateBGM()
    {
        LobbyBGMZone selectedZone = null;

        // 优先选择 Priority 最高的区域。
        // Priority 相同时，选择最近进入的区域。
        foreach (LobbyBGMZone zone in activeZones)
        {
            if (zone == null)
                continue;

            if (selectedZone == null ||
                zone.priority >= selectedZone.priority)
            {
                selectedZone = zone;
            }
        }

        if (selectedZone != null)
        {
            PlayBGM(selectedZone.bgm);
        }
        else if (defaultBGM != null)
        {
            PlayBGM(defaultBGM);
        }
    }

    void PlayBGM(AudioClip clip)
    {
        if (clip == null || clip == currentClip)
            return;

        if (AudioManager.Instance == null)
            return;

        currentClip = clip;
        AudioManager.Instance.PlayMusic(clip);
    }
}