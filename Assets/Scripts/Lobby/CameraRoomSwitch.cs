using UnityEngine;
using Unity.Cinemachine;

public class CameraRoomSwitch : MonoBehaviour
{
    [Header("Cinemachine Camera")]
    public CinemachineCamera targetCamera;

    [Header("Room Camera Bound")]
    public Collider roomBound;

    private CinemachineConfiner3D confiner;

    private void Awake()
    {
        if (targetCamera == null)
        {
            Debug.LogError("Target Camera is not assigned!");
            return;
        }

        confiner = targetCamera.GetComponent<CinemachineConfiner3D>();

        if (confiner == null)
        {
            Debug.LogError("Cinemachine Confiner 3D not found!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (confiner == null || roomBound == null)
            return;

        confiner.BoundingVolume = roomBound;

        Debug.Log("Camera Bound Changed: " + roomBound.name);
    }
}