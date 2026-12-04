using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class OutpostPreparationController : MonoBehaviour
{
    [Serializable]
    private sealed class Station
    {
        public Button button;
        public GameObject highlight;
        public GameObject details;
    }

    [SerializeField] private Station[] stations;
    [SerializeField] private Button backButton;
    [SerializeField] private Button departButton;
    [SerializeField] private Text sceneStatus;
    [SerializeField] private Button repairButton;
    [SerializeField] private Button toggleArmorButton;
    [SerializeField] private Text toggleArmorLabel;
    [SerializeField] private Text repairStatus;
    [SerializeField] private CanvasGroup medicineStationControls;

    [SerializeField] private string mainMenuScene = "Assets/Scenes/MainMenu.unity";
    [SerializeField] private string explorationScene = "Assets/Scenes/ExplorationPrototype.unity";

    private Station selectedStation;
    private bool loadingScene;

    private void Awake()
    {
        if (ExpeditionSurvival.Current.Defeat != ExpeditionSurvival.DefeatCause.None)
        {
            ExpeditionSurvival.StartNewExpedition();
        }
        ExpeditionSurvival.Current.ClearFieldEffects();

        foreach (Station station in stations)
        {
            station.highlight.SetActive(false);
            station.details.SetActive(false);
            station.button.onClick.AddListener(() => ShowStation(station));
        }

        backButton.onClick.AddListener(ReturnToMainMenu);
        departButton.onClick.AddListener(Depart);
        repairButton.onClick.AddListener(RepairEquipment);
        toggleArmorButton.onClick.AddListener(ToggleArmor);
        RefreshRepairStation();
        ShowStation(stations[0]);
    }

    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(selectedStation.button.gameObject);
    }

    private void Update()
    {
        if (Input.GetButtonDown("Cancel"))
        {
            ReturnToMainMenu();
        }
    }

    private void ShowStation(Station station)
    {
        if (selectedStation == station)
        {
            return;
        }

        if (selectedStation != null)
        {
            selectedStation.highlight.SetActive(false);
            selectedStation.details.SetActive(false);
        }

        selectedStation = station;
        station.highlight.SetActive(true);
        station.details.SetActive(true);
    }

    private void ReturnToMainMenu()
    {
        LoadScene(mainMenuScene);
    }

    private void Depart()
    {
        LoadScene(explorationScene);
    }

    private void RepairEquipment()
    {
        ExpeditionSurvival.Current.RepairEquipment();
        RefreshRepairStation();
        if (EventSystem.current.currentSelectedGameObject == repairButton.gameObject)
        {
            EventSystem.current.SetSelectedGameObject(toggleArmorButton.gameObject);
        }
    }

    private void ToggleArmor()
    {
        ExpeditionSurvival.Current.ToggleArmor();
        RefreshRepairStation();
    }

    private void RefreshRepairStation()
    {
        var survival = ExpeditionSurvival.Current;
        repairButton.interactable = survival.NeedsRepair;
        toggleArmorLabel.text = survival.ArmorEquipped ? "卸下护甲" : "穿上护甲";
        repairStatus.text = $"呼吸 {Mathf.CeilToInt(survival.Breath)}%    护甲 {Mathf.CeilToInt(survival.ArmorDurability)}%";
    }

    private void LoadScene(string path)
    {
        if (loadingScene)
        {
            return;
        }

        sceneStatus.gameObject.SetActive(true);
        if (!Application.CanStreamedLevelBeLoaded(path))
        {
            sceneStatus.text = "无法加载场景";
            return;
        }

        loadingScene = true;
        sceneStatus.text = "载入中…";
        backButton.interactable = false;
        departButton.interactable = false;
        repairButton.interactable = false;
        toggleArmorButton.interactable = false;
        if (medicineStationControls != null)
        {
            medicineStationControls.interactable = false;
        }
        foreach (Station station in stations)
        {
            station.button.interactable = false;
        }

        SceneManager.LoadSceneAsync(path);
    }
}
