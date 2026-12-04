using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public sealed class MainMenuController : MonoBehaviour
{
    private const string VolumeKey = "SimulationDemo.MasterVolume";
    private const string FullscreenKey = "SimulationDemo.Fullscreen";
    private const int DefaultVolume = 100;

    [FormerlySerializedAs("gameplayScene")]
    [SerializeField] private string preparationScene = "Assets/Scenes/OutpostPreparation.unity";
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Text volumeValue;
    [SerializeField] private Button fullscreenButton;
    [SerializeField] private Text fullscreenValue;
    [SerializeField] private Button backButton;
    [SerializeField] private Text startLabel;
    [SerializeField] private Text loadError;

    private bool fullscreen;
    private bool settingsChanged;

    private void Awake()
    {
        int volume = Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, DefaultVolume), 0, 100);
        volumeSlider.SetValueWithoutNotify(volume);
        ApplyVolume(volume);

        fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        ApplyFullscreen();

        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        volumeSlider.onValueChanged.AddListener(ChangeVolume);
        fullscreenButton.onClick.AddListener(ToggleFullscreen);
        backButton.onClick.AddListener(CloseSettings);
    }

    private void Start()
    {
        Select(startButton.gameObject);
    }

    private void Update()
    {
        if (settingsPanel.activeSelf && Input.GetButtonDown("Cancel"))
        {
            CloseSettings();
        }
    }

    private void OnDisable()
    {
        SaveSettings();
    }

    private void StartGame()
    {
        if (!Application.CanStreamedLevelBeLoaded(preparationScene))
        {
            loadError.gameObject.SetActive(true);
            return;
        }

        SaveSettings();
        ExpeditionSurvival.StartNewExpedition();
        startLabel.text = "载入中…";
        startButton.interactable = false;
        settingsButton.interactable = false;
        quitButton.interactable = false;
        SceneManager.LoadSceneAsync(preparationScene);
    }

    private void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        Select(volumeSlider.gameObject);
    }

    private void CloseSettings()
    {
        SaveSettings();
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
        Select(settingsButton.gameObject);
    }

    private void ChangeVolume(float value)
    {
        int volume = Mathf.RoundToInt(value);
        ApplyVolume(volume);
        PlayerPrefs.SetInt(VolumeKey, volume);
        settingsChanged = true;
    }

    private void ApplyVolume(int volume)
    {
        AudioListener.volume = volume / 100f;
        volumeValue.text = $"{volume}%";
    }

    private void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        ApplyFullscreen();
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        settingsChanged = true;
    }

    private void ApplyFullscreen()
    {
        if (Screen.fullScreen != fullscreen)
        {
            Screen.fullScreen = fullscreen;
        }

        fullscreenValue.text = fullscreen ? "开启" : "关闭";
    }

    private void SaveSettings()
    {
        if (!settingsChanged)
        {
            return;
        }

        PlayerPrefs.Save();
        settingsChanged = false;
    }

    private void QuitGame()
    {
        SaveSettings();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void Select(GameObject control)
    {
        EventSystem.current.SetSelectedGameObject(control);
    }
}
