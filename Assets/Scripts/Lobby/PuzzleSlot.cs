
using UnityEngine;
using UnityEngine.UI;

public class PuzzleSlot : MonoBehaviour
{
    public int slotIndex;

    public bool IsOccupied { get; private set; }

    public void Initialize(int index)
    {
        slotIndex = index;
        IsOccupied = false;
    }

    public void SetOccupied()
    {
        IsOccupied = true;
    }
}