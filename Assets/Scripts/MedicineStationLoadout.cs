using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class MedicineStationLoadout : MonoBehaviour
{
    [Serializable]
    private sealed class Slot
    {
        public Button button;
        public Image frame;
        public Text medicine;
    }

    [Serializable]
    private sealed class Option
    {
        public MedicineKind kind;
        public Button button;
        public Text name;
        public Text description;
    }

    [SerializeField] private Slot[] slots;
    [SerializeField] private Option[] options;
    [SerializeField] private CanvasGroup controls;
    [SerializeField] private Button clearButton;
    [SerializeField] private Text count;

    private int selectedSlot;

    private void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            int slot = i;
            slots[i].button.onClick.AddListener(() => SelectSlot(slot));
        }
        foreach (var option in options)
        {
            option.name.text = ExpeditionMedicinePouch.NameOf(option.kind);
            string description = ExpeditionMedicinePouch.DescriptionOf(option.kind);
            int duration = ExpeditionMedicinePouch.DurationOf(option.kind);
            option.description.text = duration > 0 ? $"{description} · {duration}秒" : description;
            option.button.onClick.AddListener(() => FillSlot(option.kind));
        }
        clearButton.onClick.AddListener(() => FillSlot(MedicineKind.None));
    }

    private void OnEnable() => Refresh();

    private void SelectSlot(int slot)
    {
        selectedSlot = slot;
        Refresh();
    }

    private void FillSlot(MedicineKind kind)
    {
        if (isActiveAndEnabled && controls.interactable)
        {
            ExpeditionSurvival.Current.MedicinePouch.Fill(selectedSlot, kind);
            Refresh();
        }
    }

    private void Refresh()
    {
        var pouch = ExpeditionSurvival.Current.MedicinePouch;
        count.text = $"已装 {pouch.Remaining} / {ExpeditionMedicinePouch.Capacity}";
        for (int i = 0; i < slots.Length; i++)
        {
            string medicine = ExpeditionMedicinePouch.NameOf(pouch.KindAt(i));
            slots[i].medicine.text = pouch.WasUsed(i) ? $"{medicine} · 已用" : medicine;
            slots[i].frame.color = i == selectedSlot ? new Color32(235, 197, 128, 255) : new Color32(71, 92, 84, 255);
        }
        clearButton.interactable = pouch.KindAt(selectedSlot) != MedicineKind.None;
    }
}
