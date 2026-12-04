using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TopDownPlayer))]
public sealed class ExplorationInteractions : MonoBehaviour
{
    [SerializeField] private OutpostRepairPanel repairPanel;
    [SerializeField] private TopDownMinimap minimap;

    private readonly List<ExplorationInteractable> targets = new List<ExplorationInteractable>();
    private Rigidbody2D body;
    private TopDownPlayer player;

    public Vector2 Position => body.position;
    public bool CanInteract => !player.IsReturning && !ExpeditionSurvival.Current.IsFinished;
    public bool CanInteractWithWorld => CanInteract && !ExpeditionSurvival.Current.IsInteractionImpaired;
    public bool IsRepairPanelOpen => repairPanel.IsOpen;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        player = GetComponent<TopDownPlayer>();
        targets.AddRange(FindObjectsOfType<ExplorationInteractable>());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    public bool TryInteract()
    {
        if (!CanInteractWithWorld || repairPanel.IsOpen || player.IsExplorationMenuOpen)
        {
            return false;
        }

        var target = GetNearbyTarget();
        if (target == null)
        {
            return false;
        }

        target.Interact(this);
        return true;
    }

    public ExplorationInteractable GetNearbyTarget()
    {
        if (!CanInteractWithWorld)
        {
            return null;
        }

        ExplorationInteractable nearest = null;
        float best = float.PositiveInfinity;
        Vector2 position = Position;
        foreach (var target in targets)
        {
            if (target == null || !target.CanInteractAt(position))
            {
                continue;
            }

            float distance = target.DistanceSquaredTo(position);
            if (distance < best)
            {
                nearest = target;
                best = distance;
            }
        }
        return nearest;
    }

    public void RegisterPickup(GatherableFruit pickup) => targets.Add(pickup);
    public void UnregisterPickup(GatherableFruit pickup) => targets.Remove(pickup);
    public void OpenRepairPanel(OutpostSite site) => repairPanel.Open(site);
    public void CloseRepairPanel() => repairPanel.Close();
    public void RefreshMinimap() => minimap.RefreshOverview();
}
