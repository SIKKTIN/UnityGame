using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(RectTransform))]
public sealed class ScreenSafeArea : MonoBehaviour
{
    [SerializeField] private RectTransform contentToFit;
    [SerializeField, Min(0f)] private float contentMargin = 24f;

    private RectTransform area;
    private Rect appliedSafeArea;
    private Vector2Int appliedScreenSize;

    private void OnEnable()
    {
        area = (RectTransform)transform;
        appliedScreenSize = Vector2Int.zero;
        LateUpdate();
    }

    private void LateUpdate()
    {
        var screenSize = new Vector2Int(Screen.width, Screen.height);
        var safeArea = Screen.safeArea;
        if (appliedSafeArea != safeArea || appliedScreenSize != screenSize)
        {
            ApplyArea(safeArea, screenSize);
        }
        FitContent();
    }

    private void ApplyArea(Rect safeArea, Vector2Int screenSize)
    {
        if (screenSize.x <= 0 || screenSize.y <= 0)
        {
            return;
        }

        appliedSafeArea = safeArea;
        appliedScreenSize = screenSize;
        area.anchorMin = new Vector2(safeArea.xMin / screenSize.x, safeArea.yMin / screenSize.y);
        area.anchorMax = new Vector2(safeArea.xMax / screenSize.x, safeArea.yMax / screenSize.y);
    }

    private void FitContent()
    {
        if (contentToFit == null)
        {
            return;
        }

        Vector2 room = area.rect.size - Vector2.one * (contentMargin * 2f);
        Vector2 size = contentToFit.rect.size;
        if (room.x <= 0f || room.y <= 0f || size.x <= 0f || size.y <= 0f)
        {
            return;
        }

        float scale = Mathf.Min(1f, Mathf.Min(room.x / size.x, room.y / size.y));
        var desiredScale = Vector3.one * scale;
        if (contentToFit.localScale != desiredScale)
        {
            contentToFit.localScale = desiredScale;
        }
    }
}
