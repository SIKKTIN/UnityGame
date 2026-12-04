using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class OutpostRepairPanel : MonoBehaviour
{
    [Serializable]
    private sealed class MaterialRow
    {
        public SupplyKind kind;
        public GameObject root;
        public Text amount;
    }

    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform dialog;
    [SerializeField] private float materialRowSpacing = 68f;
    [SerializeField] private ExplorationInteractions interactions;
    [SerializeField] private Text siteName;
    [SerializeField] private Text status;
    [SerializeField] private MaterialRow[] rows;
    [SerializeField] private Button confirm;
    [SerializeField] private Button cancel;

    private OutpostSite site;

    public bool IsOpen => panel.activeSelf;

    private void Awake()
    {
        panel.SetActive(false);
        confirm.onClick.AddListener(() => TryConfirm());
        cancel.onClick.AddListener(Close);
    }

    private void LateUpdate()
    {
        if (IsOpen && !interactions.CanInteractWithWorld)
        {
            Close();
        }
    }

    public void Open(OutpostSite target)
    {
        if (IsOpen || !interactions.CanInteractWithWorld || !target.CanInteractAt(interactions.Position))
        {
            return;
        }

        site = target;
        siteName.text = site.SiteName;
        panel.SetActive(true);
        ShowMaterials();
        EventSystem.current.SetSelectedGameObject((confirm.interactable ? confirm : cancel).gameObject);
    }

    public void Close()
    {
        if (IsOpen)
        {
            panel.SetActive(false);
            site = null;
            var selection = EventSystem.current.currentSelectedGameObject;
            if (selection != null && selection.transform.IsChildOf(panel.transform))
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }

    public bool TryConfirm()
    {
        if (!IsOpen || !interactions.CanInteractWithWorld)
        {
            return false;
        }

        if (!site.TryRepairAt(interactions.Position))
        {
            ShowMaterials();
            return false;
        }

        Close();
        interactions.RefreshMinimap();
        return true;
    }

    private void ShowMaterials()
    {
        var inventory = ExpeditionSurvival.Current.Resources;
        var cost = site.RepairCost;
        int visibleRows = 0;
        foreach (var row in rows)
        {
            int required = cost.Required(row.kind);
            row.root.SetActive(required > 0);
            if (required > 0)
            {
                visibleRows++;
                int owned = inventory.Count(row.kind);
                row.amount.text = $"{owned} / {required}";
                row.amount.color = owned >= required ? new Color32(194, 227, 177, 255) : new Color32(239, 170, 127, 255);
            }
        }

        if (dialog != null)
        {
            dialog.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 314f + materialRowSpacing * Mathf.Max(1, visibleRows));
        }
        confirm.interactable = inventory.CanAfford(cost);
        status.text = confirm.interactable ? "材料齐全" : "材料不足";
        status.color = confirm.interactable ? new Color32(194, 227, 177, 255) : new Color32(239, 170, 127, 255);
    }
}
