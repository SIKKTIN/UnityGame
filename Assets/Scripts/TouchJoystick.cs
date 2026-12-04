using UnityEngine;
using UnityEngine.EventSystems;

public sealed class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform movementArea;
    [SerializeField] private RectTransform knob;
    [SerializeField, Min(1f)] private float travelRadius = 57f;
    [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.12f;

    private int? heldPointer;

    public Vector2 Value { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (heldPointer.HasValue || eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        heldPointer = eventData.pointerId;
        eventData.useDragThreshold = false;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (heldPointer != eventData.pointerId || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                movementArea, eventData.position, eventData.pressEventCamera, out var point))
        {
            return;
        }

        var direction = Vector2.ClampMagnitude((point - movementArea.rect.center) / travelRadius, 1f);
        knob.anchoredPosition = direction * travelRadius;
        float strength = Mathf.InverseLerp(deadZone, 1f, direction.magnitude);
        Value = direction.normalized * strength;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (heldPointer == eventData.pointerId)
        {
            ResetInput();
        }
    }

    public void ResetInput()
    {
        heldPointer = null;
        Value = Vector2.zero;
        knob.anchoredPosition = Vector2.zero;
    }

    private void OnDisable() => ResetInput();

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ResetInput();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            ResetInput();
        }
    }
}
