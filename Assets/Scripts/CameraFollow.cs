using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // assign your player here
    public Vector3 offset = new Vector3(0, 0, -10); // keep camera behind player
    public float smoothSpeed = 0.125f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}