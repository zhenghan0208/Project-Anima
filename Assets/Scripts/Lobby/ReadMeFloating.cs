
using UnityEngine;

public class ReadMeFloating : MonoBehaviour
{
    [Header("Floating")]
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    [Header("Face Camera")]
    public Transform cameraTransform;
    public Vector3 rotationOffset;

    private Vector3 startLocalPosition;

    void Start()
    {
        startLocalPosition = transform.localPosition;

        // Automatically find Main Camera
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        HandleFloating();
        FaceCamera();
    }

    void HandleFloating()
    {
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.localPosition = startLocalPosition +
            Vector3.up * offset;
    }

    void FaceCamera()
    {
        if (cameraTransform == null)
            return;

        // Face the same direction as the camera
        transform.rotation =
            cameraTransform.rotation *
            Quaternion.Euler(rotationOffset);
    }
}