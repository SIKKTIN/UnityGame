using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class FieldMedicinePouch : MonoBehaviour
{
    [Serializable]
    private sealed class Row
    {
        public Button useButton;
        public Image frame;
        public Image useBadge;
        public Text name;
        public Text description;
        public Text useLabel;
        public CanvasGroup iconPlate;
        public Image icon;

        private MedicineKind? shownKind;
        private bool shownUsed;
        private bool shownAvailable;
        private bool shownPrimary;
        private int shownSeconds;

        public void Show(MedicineKind kind, bool used, bool available, bool primary, int seconds, Sprite sprite)
        {
            if (shownKind == kind && shownUsed == used && shownAvailable == available
                && shownPrimary == primary && shownSeconds == seconds)
            {
                return;
            }

            shownKind = kind;
            shownUsed = used;
            shownAvailable = available;
            shownPrimary = primary;
            shownSeconds = seconds;
            name.text = ExpeditionMedicinePouch.NameOf(kind);
            description.text = seconds > 0 ? $"生效 {seconds}秒" : ExpeditionMedicinePouch.DescriptionOf(kind);
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            iconPlate.alpha = available ? 1f : 0.55f;
            useButton.interactable = available;
            useBadge.gameObject.SetActive(kind != MedicineKind.None);
            useLabel.text = used ? "已用" : available ? "使用" : "等待";
            name.color = used || kind == MedicineKind.None ? MutedText : LightText;
            useLabel.color = primary ? DarkText : available ? LightText : MutedText;
            frame.color = primary ? Accent : Border;
            useBadge.color = primary ? Accent : available ? ReadySurface : InactiveSurface;
        }
    }

    private static readonly Color32 LightText = new Color32(230, 236, 219, 255);
    private static readonly Color32 MutedText = new Color32(164, 185, 173, 255);
    private static readonly Color32 DarkText = new Color32(29, 39, 32, 255);
    private static readonly Color32 Accent = new Color32(235, 197, 128, 255);
    private static readonly Color32 Border = new Color32(69, 90, 83, 255);
    private static readonly Color32 ReadySurface = new Color32(47, 75, 63, 255);
    private static readonly Color32 InactiveSurface = new Color32(33, 48, 43, 255);

    [SerializeField] private ExplorationInteractions interactions;
    [SerializeField] private ExplorationHudControls hudControls;
    [SerializeField] private RectTransform minimap;
    [SerializeField] private RectTransform joystick;
    [SerializeField] private Button toggleButton;
    [SerializeField] private RectTransform chevron;
    [SerializeField] private Text count;
    [SerializeField] private RectTransform rowsPanel;
    [SerializeField] private Row[] rows;
    [SerializeField] private Sprite hemostaticIcon;
    [SerializeField] private Sprite painkillerIcon;
    [SerializeField] private Sprite stimulantIcon;
    [SerializeField] private Sprite emergencyIcon;

    private RectTransform pouch;
    private int shownRemaining = -1;
    private bool CanUseHud => interactions.CanInteract && !interactions.IsRepairPanelOpen && !hudControls.IsMenuOpen;

    private void Awake()
    {
        pouch = (RectTransform)transform;
        toggleButton.onClick.AddListener(Toggle);
        for (int i = 0; i < rows.Length; i++)
        {
            int slot = i;
            rows[i].useButton.onClick.AddListener(() => Use(slot));
        }

        SetOpen(false);
        Refresh();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Toggle();
        }
    }

    private void LateUpdate()
    {
        toggleButton.interactable = CanUseHud;
        if (!CanUseHud)
        {
            TryClose();
        }

        Refresh();
        UpdateLayout();
    }

    public bool TryClose()
    {
        if (!rowsPanel.gameObject.activeSelf)
        {
            return false;
        }

        SetOpen(false);
        return true;
    }

    private void Toggle()
    {
        if (CanUseHud)
        {
            SetOpen(!rowsPanel.gameObject.activeSelf);
            Refresh();
        }
    }

    private void SetOpen(bool open)
    {
        rowsPanel.gameObject.SetActive(open);
        chevron.localRotation = Quaternion.Euler(0, 0, open ? 180f : 0f);
    }

    private void Use(int slot)
    {
        if (CanUseHud && rowsPanel.gameObject.activeSelf && ExpeditionSurvival.Current.TryUseMedicine(slot))
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        var medicine = ExpeditionSurvival.Current.MedicinePouch;
        if (shownRemaining != medicine.Remaining)
        {
            shownRemaining = medicine.Remaining;
            count.text = $"{shownRemaining} / {ExpeditionMedicinePouch.Capacity}";
        }
        if (!rowsPanel.gameObject.activeSelf)
        {
            return;
        }

        bool hasPrimary = false;
        for (int i = 0; i < rows.Length; i++)
        {
            MedicineKind kind = medicine.KindAt(i);
            bool available = medicine.CanUse(i);
            int seconds = Mathf.CeilToInt(medicine.EffectRemaining(kind));
            rows[i].Show(kind, medicine.WasUsed(i), available, available && !hasPrimary, seconds, IconFor(kind));
            hasPrimary |= available;
        }
    }

    private Sprite IconFor(MedicineKind kind) => kind switch
    {
        MedicineKind.Hemostatic => hemostaticIcon,
        MedicineKind.Painkiller => painkillerIcon,
        MedicineKind.Stimulant => stimulantIcon,
        MedicineKind.Emergency => emergencyIcon,
        _ => null
    };

    private void UpdateLayout()
    {
        const float gap = 12f;
        var mapBottom = minimap.TransformPoint(new Vector2(minimap.rect.xMin, minimap.rect.yMin));
        var safeArea = (RectTransform)pouch.parent;
        var mapCorner = safeArea.InverseTransformPoint(mapBottom);
        pouch.anchoredPosition = new Vector2(mapCorner.x - safeArea.rect.xMin, mapCorner.y - safeArea.rect.yMax - gap);

        var joystickTop = joystick.TransformPoint(new Vector2(joystick.rect.xMin, joystick.rect.yMax));
        float availableHeight = rowsPanel.anchoredPosition.y - pouch.InverseTransformPoint(joystickTop).y - gap;
        float scale = Mathf.Clamp01(availableHeight / rowsPanel.rect.height);
        rowsPanel.localScale = new Vector3(scale, scale, 1f);
    }
}
