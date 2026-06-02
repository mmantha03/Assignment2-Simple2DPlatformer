using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(1.4f, 1.1f, -10f);
    public float minX = -8.5f;
    public float maxX = 12.5f;
    public float minY = -1.8f;
    public float maxY = 0.2f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desired = target.position + offset;
        desired.x = Mathf.Clamp(desired.x, minX, maxX);
        desired.y = Mathf.Clamp(desired.y, minY, maxY);
        desired.z = -10f;

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, 0.12f);
    }
}
