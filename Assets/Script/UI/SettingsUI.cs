
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class SettingsUI : MonoBehaviour
{
    [Header("References")]
    public UIDocument uiDocument;

    [Tooltip("Assign this when using Settings from the Main Menu.")]
    public UIDocument backDocument;

    [HideInInspector]
    public PauseMenuUI pauseMenu;

    [Header("Default Settings")]
    public float defaultFollowSpeed = 5f;
    public int defaultScoreInterval = 200;
    public float defaultTransitionDuration = 2f;
    [Range(0f, 1f)]
    public float defaultMasterVolume = 1f;

    private const string FOLLOW_SPEED_KEY = "Setting_FollowSpeed";
    private const string SCORE_INTERVAL_KEY = "Setting_ScoreInterval";
    private const string TRANSITION_KEY = "Setting_Transition";
    private const string VOLUME_KEY = "Setting_MasterVolume";

    private VisualElement root;

    private Slider followSpeedSlider;
    private Slider scoreIntervalSlider;
    private Slider transitionSlider;
    private Slider volumeSlider;

    private Button saveButton;
    private Button backButton;

    private bool initialized;

    private float followSpeed;
    private int scoreInterval;
    private float transitionDuration;
    private float masterVolume;

    private void Awake()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        LoadSettings();
    }

    private void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
            return;

        root = uiDocument.rootVisualElement;

        // Find UI elements.
        followSpeedSlider = root.Q<Slider>("FollowSpeedSlider");
        scoreIntervalSlider = root.Q<Slider>("ScoreIntervalSlider");
        transitionSlider = root.Q<Slider>("TransitionDurationSlider");
        volumeSlider = root.Q<Slider>("MasterVolumeSlider");

        saveButton = root.Q<Button>("SaveButton");
        backButton = root.Q<Button>("BackButton");

        ConfigureSliders();

        if (saveButton != null)
            saveButton.clicked += SaveSettings;

        if (backButton != null)
            backButton.clicked += Back;

        initialized = true;

        UpdateSliderValues();

        root.style.display = DisplayStyle.None;

        ApplySettings();
    }

    private void OnDisable()
    {
        if (saveButton != null)
            saveButton.clicked -= SaveSettings;

        if (backButton != null)
            backButton.clicked -= Back;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        ApplySettings();
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        ApplySettings();
    }

    // ----------------------------------
    // LOAD SETTINGS
    // ----------------------------------

    private void LoadSettings()
    {
        followSpeed = PlayerPrefs.GetFloat(
            FOLLOW_SPEED_KEY,
            defaultFollowSpeed
        );

        scoreInterval = PlayerPrefs.GetInt(
            SCORE_INTERVAL_KEY,
            defaultScoreInterval
        );

        transitionDuration = PlayerPrefs.GetFloat(
            TRANSITION_KEY,
            defaultTransitionDuration
        );

        masterVolume = PlayerPrefs.GetFloat(
            VOLUME_KEY,
            defaultMasterVolume
        );
    }

    // ----------------------------------
    // SLIDER CONFIGURATION
    // ----------------------------------

    private void ConfigureSliders()
    {
        if (followSpeedSlider != null)
        {
            followSpeedSlider.lowValue = 1f;
            followSpeedSlider.highValue = 15f;
        }

        if (scoreIntervalSlider != null)
        {
            scoreIntervalSlider.lowValue = 50f;
            scoreIntervalSlider.highValue = 1000f;
        }

        if (transitionSlider != null)
        {
            transitionSlider.lowValue = 0f;
            transitionSlider.highValue = 10f;
        }

        if (volumeSlider != null)
        {
            volumeSlider.lowValue = 0f;
            volumeSlider.highValue = 1f;
        }
    }

    private void UpdateSliderValues()
    {
        if (followSpeedSlider != null)
            followSpeedSlider.SetValueWithoutNotify(followSpeed);

        if (scoreIntervalSlider != null)
            scoreIntervalSlider.SetValueWithoutNotify(scoreInterval);

        if (transitionSlider != null)
            transitionSlider.SetValueWithoutNotify(transitionDuration);

        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(masterVolume);
    }

    // ----------------------------------
    // OPEN SETTINGS
    // ----------------------------------

    public void OpenSettings()
    {
        pauseMenu = null;

        LoadSettings();
        UpdateSliderValues();

        if (root != null)
            root.style.display = DisplayStyle.Flex;

        ApplySettings();
    }

    public void OpenFromPause(PauseMenuUI menu)
    {
        pauseMenu = menu;

        LoadSettings();
        UpdateSliderValues();

        if (root != null)
            root.style.display = DisplayStyle.Flex;

        ApplySettings();
    }

    // ----------------------------------
    // SAVE SETTINGS
    // ----------------------------------

    public void SaveSettings()
    {
        if (followSpeedSlider != null)
            followSpeed = followSpeedSlider.value;

        if (scoreIntervalSlider != null)
            scoreInterval = Mathf.RoundToInt(
                scoreIntervalSlider.value
            );

        if (transitionSlider != null)
            transitionDuration = transitionSlider.value;

        if (volumeSlider != null)
            masterVolume = volumeSlider.value;

        PlayerPrefs.SetFloat(
            FOLLOW_SPEED_KEY,
            followSpeed
        );

        PlayerPrefs.SetInt(
            SCORE_INTERVAL_KEY,
            scoreInterval
        );

        PlayerPrefs.SetFloat(
            TRANSITION_KEY,
            transitionDuration
        );

        PlayerPrefs.SetFloat(
            VOLUME_KEY,
            masterVolume
        );

        PlayerPrefs.Save();

        ApplySettings();

        Debug.Log("Settings saved successfully!");
    }

    // ----------------------------------
    // APPLY SETTINGS
    // ----------------------------------

    public void ApplySettings()
    {
        // Apply player movement settings.
        playerMovement player =
            FindFirstObjectByType<playerMovement>();

        if (player != null)
        {
            player.followSpeed = followSpeed;
        }

        // Apply day/night settings.
        DayNightManager dayNight =
            FindFirstObjectByType<DayNightManager>();

        if (dayNight != null)
        {
            dayNight.scoreInterval = scoreInterval;
            dayNight.transitionDuration = transitionDuration;
        }

        // Apply master volume.
        AudioListener.volume = masterVolume;
    }

    // ----------------------------------
    // BACK
    // ----------------------------------

    public void Back()
    {
        if (root != null)
            root.style.display = DisplayStyle.None;

        if (pauseMenu != null)
        {
            pauseMenu.ReturnFromSettings();
        }
        else if (backDocument != null)
        {
            backDocument.enabled = true;

            backDocument.rootVisualElement.style.display =
                DisplayStyle.Flex;
        }
    }

    // ----------------------------------
    // RESET
    // ----------------------------------

    public void ResetSettings()
    {
        followSpeed = defaultFollowSpeed;
        scoreInterval = defaultScoreInterval;
        transitionDuration = defaultTransitionDuration;
        masterVolume = defaultMasterVolume;

        UpdateSliderValues();
        ApplySettings();
    }
}

