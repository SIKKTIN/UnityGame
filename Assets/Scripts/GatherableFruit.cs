using UnityEngine;

public sealed class GatherableFruit : ExplorationInteractable
{
    private ExpeditionResources.FruitDrop drop;

    public override string ActionLabel => "拾取" + ExpeditionResources.NameOf(drop.Kind);
    public override Sprite ActionIcon => GetComponent<SpriteRenderer>().sprite;

    public void Initialize(ExpeditionResources.FruitDrop fruit)
    {
        drop = fruit;
    }

    public override void Interact(ExplorationInteractions actor)
    {
        if (!CanInteractAt(actor.Position) || !ExpeditionSurvival.Current.Resources.TryCollectFruit(drop))
        {
            return;
        }

        actor.UnregisterPickup(this);
        gameObject.SetActive(false);
        actor.RefreshMinimap();
        Destroy(gameObject);
    }
}
