using UnityEngine;

public enum EnvironmentalAilment { Stun, Headache, Nausea }

[RequireComponent(typeof(BoxCollider2D))]
public sealed class EnvironmentalHazard : MonoBehaviour
{
    [SerializeField] private EnvironmentalAilment ailment;
    [SerializeField, Min(0.1f)] private float duration = 4f;
    [SerializeField, Min(0.1f)] private float exposureInterval = 9f;

    private BoxCollider2D area;
    private float untilNextExposure;

    private void Awake() => area = GetComponent<BoxCollider2D>();

    public void ExposeAt(Vector2 position, float seconds, ExpeditionSurvival survival)
    {
        untilNextExposure = Mathf.Max(0f, untilNextExposure - seconds);
        if (untilNextExposure == 0f && isActiveAndEnabled && area.OverlapPoint(position)
            && survival.TryApplyAilment(ailment, duration))
        {
            untilNextExposure = exposureInterval;
        }
    }
}
