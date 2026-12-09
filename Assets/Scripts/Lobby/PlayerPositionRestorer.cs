
using UnityEngine;

public class PlayerPositionRestorer : MonoBehaviour
{
    void Awake()
    {
        PlayerReturnData.RestorePosition(transform);
    }
}