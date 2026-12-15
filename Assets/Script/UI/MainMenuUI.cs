
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Settings")]
    public string gameSceneName = "InGame";

    [Header("UI Document")]
    public UIDocument uiDocument;

    [Header("Settings Reference")]
    public SettingsUI settingsUI;

    private Label highScoreText;

    private Button startButton;
    private Button settingsButton;
    private Button quitButton;

    private VisualElement root;

    private bool initialized;

    private void OnEnable()
    {
        InitializeUI();
    }

    private void OnDisable()
    {
        UnregisterEvents();
    }

    // ----------------------------------
    // INITIALIZE UI
    // ----------------------------------

    private void InitializeUI()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("MainMenuUI: UIDocument not assigned!");
            return;
        }

        root = uiDocument.rootVisualElement;

        // Find UI elements.
        highScoreText = root.Q<Label>("HighScoreText");

        startButton = root.Q<Button>("StartButton");
        settingsButton = root.Q<Button>("SettingsButton");
        quitButton = root.Q<Button>("QuitButton");

        // Connect Settings UI.
        if (settingsUI != null)
        {
            settingsUI.backDocument = uiDocument;
        }

        // Register button events.
        if (startButton != null)
            startButton.clicked += StartGame;

        if (settingsButton != null)
            settingsButton.clicked += OpenSettings;

        if (quitButton != null)
            quitButton.clicked += QuitGame;

        // Initial UI setup.
        root.style.display = DisplayStyle.Flex;

        UpdateHighScore();

        initialized = true;
    }

    // ----------------------------------
    // UNREGISTER EVENTS
    // ----------------------------------

    private void UnregisterEvents()
    {
        if (startButton != null)
            startButton.clicked -= StartGame;

        if (settingsButton != null)
            settingsButton.clicked -= OpenSettings;

        if (quitButton != null)
            quitButton.clicked -= QuitGame;

        initialized = false;
    }

    // ----------------------------------
    // UPDATE HIGH SCORE
    // ----------------------------------

    private void UpdateHighScore()
    {
        int highScore = PlayerPrefs.GetInt(
            "TrafficHighScore",
            0
        );

        if (highScoreText != null)
        {
            highScoreText.text =
                "HIGH SCORE: " + highScore;
        }
    }

    // ----------------------------------
    // START GAME
    // ----------------------------------

    public void StartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(gameSceneName);
    }

    // ----------------------------------
    // OPEN SETTINGS
    // ----------------------------------

    public void OpenSettings()
    {
        if (settingsUI == null)
        {
            Debug.LogError(
                "MainMenuUI: SettingsUI reference is missing!"
            );
            return;
        }

        // Hide Main Menu.
        if (root != null)
            root.style.display = DisplayStyle.None;

        // Open separate Settings UI.
        settingsUI.OpenSettings();
    }

    // ----------------------------------
    // RETURN TO MAIN MENU
    // ----------------------------------

    public void ShowMainMenu()
    {
        if (root != null)
            root.style.display = DisplayStyle.Flex;

        UpdateHighScore();
    }

    // ----------------------------------
    // QUIT GAME
    // ----------------------------------

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

        Application.Quit();
    }
}
