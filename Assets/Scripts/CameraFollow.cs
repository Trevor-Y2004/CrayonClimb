using UnityEngine;

// Makes the camera smoothly follow a target (usually the player)
public class CameraFollow : MonoBehaviour
{
    public Transform target;  
    // The object the camera will follow (drag your player here in Inspector)

    public Vector3 offset = new Vector3(0, 0, -10); 
    // Offset from the target (Z = -10 keeps camera in front in 2D)

    public float smoothSpeed = 0.125f;
    // How quickly the camera catches up (lower = smoother/slower, higher = snappier)

    void LateUpdate()
    {
        // If no target is assigned, do nothing (prevents errors)
        if (target == null) return;

        // Calculate where the camera *should* be
        Vector3 desiredPosition = target.position + offset;

        // Smoothly move from current position to desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Apply the new position to the camera
        transform.position = smoothedPosition;
    }
}