using UnityEngine;

/// <summary>
/// Seguimiento suave de cámara 2D para vista desde arriba en SPACE DUNGEON.
/// Compatible con Unity 6 / URP 2D.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform target;

    [Header("Seguimiento")]
    [SerializeField] [Range(1f, 20f)] private float smoothSpeed = 8f;
    [SerializeField] private Vector2 offset = Vector2.zero;

    [Header("Límites del nivel")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX = -100f;
    [SerializeField] private float maxX = 100f;
    [SerializeField] private float minY = -100f;
    [SerializeField] private float maxY = 100f;

    private Vector3 velocity = Vector3.zero;
    private float zPosition = -10f;

    private void Awake()
    {
        zPosition = transform.position.z != 0f ? transform.position.z : -10f;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
            else return;
        }

        FollowTarget();
    }

    private void FollowTarget()
    {
        Vector3 desiredPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            zPosition
        );

        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            1f / smoothSpeed
        );
    }

    public void SnapToTarget()
    {
        if (target == null) return;

        float x = target.position.x + offset.x;
        float y = target.position.y + offset.y;
        if (useBounds)
        {
            x = Mathf.Clamp(x, minX, maxX);
            y = Mathf.Clamp(y, minY, maxY);
        }

        transform.position = new Vector3(x, y, zPosition);
        velocity = Vector3.zero;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        SnapToTarget();
    }

    public void SetBounds(float minXVal, float maxXVal, float minYVal, float maxYVal)
    {
        minX = minXVal;
        maxX = maxXVal;
        minY = minYVal;
        maxY = maxYVal;
        useBounds = true;
    }
}
