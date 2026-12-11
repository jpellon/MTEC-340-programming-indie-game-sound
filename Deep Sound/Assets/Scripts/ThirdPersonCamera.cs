
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera")]
    public float distance = 5f;
    public float mouseSensitivity = 2f;

    private float yaw = 0f;
    private float pitch = 15f;

   void Start()
{
    yaw = target.eulerAngles.y;
}

    void LateUpdate()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameStarted)
            return;

        // Mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Camera rotation
        yaw += mouseX;
        pitch -= mouseY;

        pitch = Mathf.Clamp(pitch, -85f, 85f);

        // Calculate camera rotation
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Calculate camera position
        Vector3 position = target.position -
                           rotation * Vector3.forward * distance;

        // Apply position and rotation
        transform.position = position;
        transform.LookAt(target);
    }
}
