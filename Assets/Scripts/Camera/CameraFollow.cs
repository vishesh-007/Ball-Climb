using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target (Ball)")]
    public Transform target;

    [Header("Follow Settings")]
    public float smoothSpeed = 5f;
    public float verticalOffset = 2f;

    private float highestY;
    private bool hasStartedFollowing = false;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraFollow: No target assigned!");
            return;
        }

        highestY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float targetY = target.position.y;

        if (targetY > highestY)
        {
            highestY = targetY;
            hasStartedFollowing = true;
        }

        if (!hasStartedFollowing) return;

        float desiredY = highestY + verticalOffset;

        Vector3 desiredPos = new Vector3(
            transform.position.x,
            desiredY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );
    }
}
