using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class TopDownCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 mapMin;
    [SerializeField] private Vector2 mapMax;
    [SerializeField, Min(0f)] private float followTime = 0.14f;

    private Camera view;
    private Vector2 followVelocity;

    private void Awake()
    {
        view = GetComponent<Camera>();
    }

    private void Start()
    {
        if (target != null)
        {
            SetPosition(ClampToMap(target.position));
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector2 goal = ClampToMap(target.position);
        Vector2 next = Vector2.SmoothDamp(transform.position, goal, ref followVelocity, followTime);
        SetPosition(ClampToMap(next));
    }

    private Vector2 ClampToMap(Vector2 center)
    {
        float halfHeight = view.orthographicSize;
        float halfWidth = halfHeight * view.aspect;
        return new Vector2(
            ClampAxis(center.x, mapMin.x, mapMax.x, halfWidth),
            ClampAxis(center.y, mapMin.y, mapMax.y, halfHeight));
    }

    private static float ClampAxis(float center, float min, float max, float halfView)
    {
        if (max - min <= halfView * 2f)
        {
            return (min + max) * 0.5f;
        }

        return Mathf.Clamp(center, min + halfView, max - halfView);
    }

    private void SetPosition(Vector2 center)
    {
        transform.position = new Vector3(center.x, center.y, transform.position.z);
    }
}
