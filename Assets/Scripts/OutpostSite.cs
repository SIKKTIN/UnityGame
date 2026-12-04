using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public sealed class OutpostSite : ExplorationInteractable
{
    [SerializeField] private string siteId;
    [SerializeField] private string siteName;
    [SerializeField] private bool startsOperational;
    [SerializeField] private OutpostRepairCost repairCost;
    [SerializeField] private SpriteRenderer rangePreview;
    [SerializeField] private SpriteRenderer beacon;

    private CircleCollider2D protectionArea;

    public string SiteName => siteName;
    public bool IsOperational => startsOperational || ExpeditionSurvival.Current.IsOutpostRepaired(siteId);
    public OutpostRepairCost RepairCost => repairCost;
    public override string ActionLabel => "查看材料";
    public event Action Repaired;

    private void Awake()
    {
        protectionArea = GetComponent<CircleCollider2D>();
        float diameter = protectionArea.radius * 2f;
        rangePreview.transform.localPosition = protectionArea.offset;
        rangePreview.transform.localScale = new Vector3(diameter, diameter, 1f);
        UpdateAppearance();
    }

    public bool ProtectsArmorAt(Vector2 position)
    {
        return IsOperational && protectionArea.OverlapPoint(position);
    }

    public override bool CanInteractAt(Vector2 position)
    {
        return !IsOperational && base.CanInteractAt(position);
    }

    public override void Interact(ExplorationInteractions actor) => actor.OpenRepairPanel(this);

    public bool TryRepairAt(Vector2 position)
    {
        if (!CanInteractAt(position) || !ExpeditionSurvival.Current.TryRepairOutpost(siteId, repairCost))
        {
            return false;
        }

        UpdateAppearance();
        Repaired?.Invoke();
        return true;
    }

    private void UpdateAppearance()
    {
        bool operational = IsOperational;
        rangePreview.enabled = operational;
        beacon.color = operational ? new Color32(197, 247, 185, 255) : new Color32(159, 122, 80, 255);
    }
}
