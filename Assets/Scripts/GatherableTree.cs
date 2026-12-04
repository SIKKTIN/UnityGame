using UnityEngine;

public sealed class GatherableTree : ExplorationInteractable
{
    [SerializeField] private int treeId;
    [SerializeField] private GameObject canopy;
    [SerializeField] private GameObject stump;

    public override string ActionLabel => "砍树";

    private void Awake()
    {
        SetCut(ExpeditionSurvival.Current.Resources.IsTreeCut(treeId));
    }

    public override bool CanInteractAt(Vector2 position) => canopy.activeSelf && base.CanInteractAt(position);

    public override void Interact(ExplorationInteractions actor)
    {
        if (CanInteractAt(actor.Position) && ExpeditionSurvival.Current.Resources.TryCutTree(treeId))
        {
            SetCut(true);
            actor.RefreshMinimap();
        }
    }

    private void SetCut(bool cut)
    {
        canopy.SetActive(!cut);
        stump.SetActive(cut);
    }
}
