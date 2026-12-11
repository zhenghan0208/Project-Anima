
using UnityEngine;

public class PlayerExitSave : MonoBehaviour
{
    void OnApplicationQuit()
    {
        PlayerReturnData.SavePosition(transform);
    }
}