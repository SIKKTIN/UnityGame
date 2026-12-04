using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public sealed class ExplorationHud : MonoBehaviour
{
    [Serializable]
    private sealed class Meter
    {
        public RectTransform fill;
        public Text value;
        public Text condition;

        private int shownValue = -1;

        public void Show(float amount, string suffix)
        {
            var size = new Vector2(amount / ExpeditionSurvival.Maximum, 1f);
            if (fill.anchorMax != size)
            {
                fill.anchorMax = size;
            }

            int rounded = Mathf.CeilToInt(amount);
            if (shownValue != rounded)
            {
                shownValue = rounded;
                value.text = $"{rounded}{suffix}";
            }
        }
    }

    [Serializable]
    private sealed class Slot
    {
        public Image outline;
        public Image surface;
        public GameObject selectedAccent;
        public GameObject itemName;
        public SupplyKind material;
        public GameObject materialIcon;
        public Text quantity;

        public void Show(bool selected, ExpeditionResources inventory)
        {
            int count = quantity != null ? inventory.Count(material) : 0;
            bool occupied = quantity != null ? count > 0 : itemName != null;
            outline.color = selected ? new Color32(230, 197, 129, 255)
                : occupied ? new Color32(104, 125, 114, 255) : new Color32(69, 90, 83, 255);
            surface.color = selected ? new Color32(51, 58, 44, 255)
                : occupied ? new Color32(32, 51, 46, 255) : new Color32(26, 42, 39, 255);
            selectedAccent.SetActive(selected);
            if (itemName != null)
            {
                itemName.SetActive(selected && occupied);
            }
            if (quantity != null)
            {
                materialIcon.SetActive(occupied);
                quantity.gameObject.SetActive(occupied);
                quantity.text = count.ToString();
            }
        }
    }

    [SerializeField] private TopDownPlayer player;
    [SerializeField] private ExplorationSurvivalController survivalController;
    [SerializeField] private ExplorationInteractions interactions;
    [FormerlySerializedAs("touchControls")]
    [SerializeField] private ExplorationHudControls hudControls;
    [SerializeField] private Meter breath;
    [SerializeField] private Meter armor;
    [SerializeField] private Meter health;
    [SerializeField] private Meter stamina;
    [SerializeField] private Text fieldEffect;
    [SerializeField] private Slot[] slots;
    [SerializeField] private Text outpostPrompt;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Text defeatReason;
    [SerializeField] private Button returnButton;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Text victoryDetails;
    [SerializeField] private Button victoryReturnButton;

    private int selectedSlot;
    private int shownGrace = -1;
    private bool wasAtOutpost;
    private bool wasEquipped;
    private bool wasBleedingSuppressed;
    private bool wasEmergencyActive;
    private bool wasFatigued;
    private int shownAilments;
    private int shownProtectionSeconds;
    private bool shownEmergencyProtection;
    private ExpeditionSurvival.Condition? shownRespiratorCondition;
    private ExpeditionSurvival.Condition? shownArmorCondition;
    private OutpostSite shownProtectingOutpost;
    private int shownInventoryRevision = -1;

    private void Awake()
    {
        returnButton.onClick.AddListener(player.ReturnToPreparation);
        defeatPanel.SetActive(false);
        victoryReturnButton.onClick.AddListener(player.ReturnToMainMenu);
        victoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (!interactions.CanInteract || interactions.IsRepairPanelOpen || player.IsExplorationMenuOpen)
        {
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                SelectSlot(i);
                break;
            }
        }
    }

    private void LateUpdate()
    {
        var survival = ExpeditionSurvival.Current;
        breath.Show(survival.Breath, "%");
        armor.Show(survival.ArmorEquipped || survival.IsEmergencyActive ? survival.ArmorDurability : 0f, "%");
        health.Show(survival.Health, " / 100");
        if (stamina?.fill != null)
        {
            stamina.Show(survival.Stamina, "%");
        }
        ShowFieldEffects(survival);
        var protectingOutpost = survivalController.GetProtectingOutpost();
        ShowConditions(survival, protectingOutpost != null);
        ShowContext(protectingOutpost);

        if (shownInventoryRevision != survival.Resources.InventoryRevision)
        {
            shownInventoryRevision = survival.Resources.InventoryRevision;
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].Show(i == selectedSlot, survival.Resources);
            }
        }

        if (survival.IsVictorious && !victoryPanel.activeSelf)
        {
            victoryDetails.text = $"{survivalController.OutpostCount} / {survivalController.OutpostCount} 个据点已启用";
            victoryPanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(victoryReturnButton.gameObject);
        }
        else if (survival.Defeat != ExpeditionSurvival.DefeatCause.None && !defeatPanel.activeSelf)
        {
            defeatReason.text = survival.Defeat == ExpeditionSurvival.DefeatCause.NoBreath ? "供氧耗尽" : "血量耗尽";
            defeatPanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
        }
    }

    public void SelectSlot(int slot)
    {
        if (slot < 0 || slot >= slots.Length || slot == selectedSlot || !interactions.CanInteract
            || interactions.IsRepairPanelOpen || player.IsExplorationMenuOpen)
        {
            return;
        }

        var inventory = ExpeditionSurvival.Current.Resources;
        slots[selectedSlot].Show(false, inventory);
        selectedSlot = slot;
        slots[selectedSlot].Show(true, inventory);
    }

    private void ShowConditions(ExpeditionSurvival survival, bool atOutpost)
    {
        var respiratorCondition = survival.RespiratorCondition;
        if (shownRespiratorCondition != respiratorCondition)
        {
            shownRespiratorCondition = respiratorCondition;
            breath.condition.text = "呼吸器" + ConditionName(respiratorCondition);
        }

        int grace = Mathf.CeilToInt(survival.ArmorGraceRemaining);
        var armorCondition = survival.ArmorCondition;
        if (shownArmorCondition == armorCondition && shownGrace == grace && wasAtOutpost == atOutpost
            && wasEquipped == survival.ArmorEquipped && wasBleedingSuppressed == survival.IsBleedingSuppressed
            && wasEmergencyActive == survival.IsEmergencyActive)
        {
            return;
        }

        shownArmorCondition = armorCondition;
        shownGrace = grace;
        wasAtOutpost = atOutpost;
        wasEquipped = survival.ArmorEquipped;
        wasBleedingSuppressed = survival.IsBleedingSuppressed;
        wasEmergencyActive = survival.IsEmergencyActive;

        if (survival.IsEmergencyActive)
        {
            armor.condition.text = "应急保护";
        }
        else if (!survival.ArmorEquipped)
        {
            armor.condition.text = atOutpost ? "未穿护甲" : $"未穿护甲 · {DamageStatus(survival)}";
        }
        else if (armorCondition != ExpeditionSurvival.Condition.Broken)
        {
            armor.condition.text = ConditionName(armorCondition);
        }
        else if (atOutpost)
        {
            armor.condition.text = grace > 0 ? $"破损 · {grace}秒（暂停）" : "破损 · 据点内安全";
        }
        else
        {
            armor.condition.text = grace > 0 ? $"破损 · {grace}秒后掉血" : $"破损 · {DamageStatus(survival)}";
        }
    }

    private static string DamageStatus(ExpeditionSurvival survival) => survival.IsBleedingSuppressed ? "止血中" : "正在掉血";

    private void ShowFieldEffects(ExpeditionSurvival survival)
    {
        if (stamina?.condition != null && wasFatigued != survival.IsFatigued)
        {
            wasFatigued = survival.IsFatigued;
            stamina.condition.text = wasFatigued ? "行动乏力" : "";
        }

        if (fieldEffect == null)
        {
            return;
        }

        int ailments = 0;
        if (survival.HasAilment(EnvironmentalAilment.Stun)) ailments |= 1;
        if (survival.HasAilment(EnvironmentalAilment.Headache)) ailments |= 2;
        if (survival.HasAilment(EnvironmentalAilment.Nausea)) ailments |= 4;

        bool emergency = survival.IsEmergencyActive;
        var protection = emergency ? MedicineKind.Emergency : MedicineKind.Painkiller;
        int seconds = Mathf.CeilToInt(survival.MedicinePouch.EffectRemaining(protection));
        if (ailments == shownAilments && seconds == shownProtectionSeconds && emergency == shownEmergencyProtection)
        {
            return;
        }

        shownAilments = ailments;
        shownProtectionSeconds = seconds;
        shownEmergencyProtection = emergency;
        fieldEffect.transform.parent.gameObject.SetActive(ailments != 0 || seconds > 0);
        if (seconds > 0)
        {
            fieldEffect.color = new Color32(227, 209, 154, 255);
            fieldEffect.text = emergency ? $"应急保护  {seconds}秒" : $"异常防护  {seconds}秒";
        }
        else if (ailments != 0)
        {
            fieldEffect.color = new Color32(244, 183, 144, 255);
            string stun = (ailments & 1) != 0 ? "眩晕   " : "";
            string headache = (ailments & 2) != 0 ? "头痛   " : "";
            string nausea = (ailments & 4) != 0 ? "恶心" : "";
            fieldEffect.text = (stun + headache + nausea).TrimEnd();
        }
    }

    private void ShowContext(OutpostSite protectingOutpost)
    {
        var target = interactions.GetNearbyTarget();
        hudControls.ShowInteraction(target);
        bool show = protectingOutpost != null && target == null && interactions.CanInteract
            && !interactions.IsRepairPanelOpen && !player.IsExplorationMenuOpen;
        outpostPrompt.transform.parent.gameObject.SetActive(show);
        if (!show || shownProtectingOutpost == protectingOutpost)
        {
            return;
        }

        shownProtectingOutpost = protectingOutpost;
        outpostPrompt.text = $"{protectingOutpost.SiteName}   护甲保护中";
    }

    private static string ConditionName(ExpeditionSurvival.Condition condition)
    {
        return condition switch
        {
            ExpeditionSurvival.Condition.Intact => "完整",
            ExpeditionSurvival.Condition.SlightlyDamaged => "轻微破损",
            _ => "破损"
        };
    }
}
