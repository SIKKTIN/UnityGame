using UnityEngine;

public abstract class ExplorationInteractable : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float interactionReach = 2.2f;

    public abstract string ActionLabel { get; }
    public virtual Sprite ActionIcon => null;

    public float DistanceSquaredTo(Vector2 position) => (position - (Vector2)transform.position).sqrMagnitude;

    public virtual bool CanInteractAt(Vector2 position)
    {
        return isActiveAndEnabled && DistanceSquaredTo(position) <= interactionReach * interactionReach;
    }

    public abstract void Interact(ExplorationInteractions actor);
}
