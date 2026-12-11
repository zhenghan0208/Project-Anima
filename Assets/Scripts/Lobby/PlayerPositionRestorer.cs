
using UnityEngine;

public class PlayerPositionRestorer : MonoBehaviour
{
    void Awake()
    {
        PlayerReturnData.RestorePosition(transform);
    }

    void OnApplicationQuit()
    {
        PlayerReturnData.SavePosition(transform);
    }
}