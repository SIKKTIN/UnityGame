using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public sealed class ExplorationHudControls : MonoBehaviour
{
    [SerializeField] private RectTransform safeArea;
    [SerializeField] private RectTransform hotbar;
    [FormerlySerializedAs("touchSlots")]
    [SerializeField] private Button[] slotButtons;
    [SerializeField] private TouchJoystick joystick;
    [SerializeField] private Button actionButton;
    [SerializeField] private Text actionLabel;
    [SerializeField] private Image actionIcon;
    [SerializeField] private Sprite woodIcon;
    [SerializeField] private Button menuButton;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button returnButton;
    [SerializeField] private TopDownPlayer player;
    [SerializeField] private ExplorationHud hud;
    [SerializeField] private ExplorationInteractions interactions;
    [SerializeField] private FieldMedicinePouch medicinePouch;

    private ExplorationInteractable shownTarget;

    public bool IsMenuOpen => menuPanel.activeSelf;
    public Vector2 Movement => joystick.Value;

    public bool TryCloseMedicinePouch() => medicinePouch != null && medicinePouch.TryClose();

    private void Awake()
    {
        menuPanel.SetActive(false);

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i;
            slotButtons[i].onClick.AddListener(() => hud.SelectSlot(slot));
        }

        actionButton.gameObject.SetActive(false);
        actionButton.onClick.AddListener(() => interactions.TryInteract());
        menuButton.onClick.AddListener(OpenMenu);
        continueButton.onClick.AddListener(CloseMenu);
        returnButton.onClick.AddListener(player.ReturnToPreparation);
        ResizeHotbar();
    }

    private void LateUpdate() => ResizeHotbar();

    public void ShowInteraction(ExplorationInteractable target)
    {
        bool canPlay = interactions.CanInteract;
        if (!canPlay)
        {
            CloseMenu();
        }
        bool canUseHud = canPlay && !interactions.IsRepairPanelOpen && !IsMenuOpen;
        menuButton.interactable = canUseHud;
        actionButton.gameObject.SetActive(canUseHud && target != null);

        if (!canUseHud)
        {
            joystick.ResetInput();
        }
        if (target == null || ReferenceEquals(target, shownTarget))
        {
            return;
        }

        shownTarget = target;
        actionLabel.text = target.ActionLabel;
        actionIcon.sprite = target is GatherableTree ? woodIcon : target.ActionIcon;
        actionIcon.enabled = actionIcon.sprite != null;
        actionLabel.rectTransform.anchoredPosition = new Vector2(0, actionIcon.enabled ? -40f : 0f);
    }

    public void CloseMenu()
    {
        if (!IsMenuOpen)
        {
            return;
        }

        menuPanel.SetActive(false);
        var selected = EventSystem.current.currentSelectedGameObject;
        if (selected != null && selected.transform.IsChildOf(menuPanel.transform))
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void OpenMenu()
    {
        if (!interactions.CanInteract || interactions.IsRepairPanelOpen)
        {
            return;
        }

        joystick.ResetInput();
        menuPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }

    private void ResizeHotbar()
    {
        float slotsScale = Mathf.Clamp((safeArea.rect.width - 460f) / hotbar.rect.width, 1f, 1.625f);
        if (Mathf.Abs(hotbar.localScale.x - slotsScale) > 0.001f)
        {
            hotbar.localScale = Vector3.one * slotsScale;
        }
    }

}
