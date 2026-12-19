using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Settings")]
    [FormerlySerializedAs("gameSceneName")]
    public string normalSceneName = "InGame";
    public string casualSceneName = "InGameCasual";

    [Header("UI Documents")]
    public UIDocument uiDocument;
    public UIDocument GameModeUI;

    [Header("Settings Reference")]
    public SettingsUI settingsUI;

    // Main menu elements.
    private Label highScoreText;
    private Button gameModeButton;
    private Button settingsButton;
    private Button quitButton;

    // Game Mode document elements.
    private Button normalModeButton;
    private Button casualModeButton;
    private Button backButton;

    private VisualElement root;
    private VisualElement gameModeRoot;

    private void OnEnable()
    {
        InitializeUI();
    }

    private void OnDisable()
    {
        UnregisterEvents();
    }

    // ----------------------------------
    // INITIALIZE MAIN MENU UI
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

        highScoreText = root.Q<Label>("HighScoreText");
        gameModeButton = root.Q<Button>("GameModeButton");
        settingsButton = root.Q<Button>("SettingsButton");
        quitButton = root.Q<Button>("QuitButton");

        // Connect Settings UI.
        if (settingsUI != null)
            settingsUI.backDocument = uiDocument;

        if (gameModeButton != null)
            gameModeButton.clicked += OpenGameMode;

        if (settingsButton != null)
            settingsButton.clicked += OpenSettings;

        if (quitButton != null)
            quitButton.clicked += QuitGame;

        root.style.display = DisplayStyle.Flex;

        // Game Mode document starts hidden.
        if (GameModeUI != null && GameModeUI.rootVisualElement != null)
            GameModeUI.rootVisualElement.style.display = DisplayStyle.None;

        UpdateHighScore();
    }

    // ----------------------------------
    // BIND GAME MODE UI
    // ----------------------------------

    private void BindGameModeUI()
    {
        UnbindGameModeUI();

        gameModeRoot = GameModeUI.rootVisualElement;

        normalModeButton = gameModeRoot.Q<Button>("normalModeButton");
        casualModeButton = gameModeRoot.Q<Button>("casualModeButton");
        backButton = gameModeRoot.Q<Button>("BackButton");

        if (normalModeButton != null)
            normalModeButton.clicked += StartNormalGame;
        else
            Debug.LogWarning("MainMenuUI: 'normalModeButton' not found in GameModeUI.");

        if (casualModeButton != null)
            casualModeButton.clicked += StartCasualGame;
        else
            Debug.LogWarning("MainMenuUI: 'casualModeButton' not found in GameModeUI.");

        if (backButton != null)
            backButton.clicked += CloseGameMode;
    }

    private void UnbindGameModeUI()
    {
        if (normalModeButton != null)
            normalModeButton.clicked -= StartNormalGame;

        if (casualModeButton != null)
            casualModeButton.clicked -= StartCasualGame;

        if (backButton != null)
            backButton.clicked -= CloseGameMode;

        normalModeButton = null;
        casualModeButton = null;
        backButton = null;
        gameModeRoot = null;
    }

    // ----------------------------------
    // UNREGISTER EVENTS
    // ----------------------------------

    private void UnregisterEvents()
    {
        if (gameModeButton != null)
            gameModeButton.clicked -= OpenGameMode;

        if (settingsButton != null)
            settingsButton.clicked -= OpenSettings;

        if (quitButton != null)
            quitButton.clicked -= QuitGame;

        UnbindGameModeUI();
    }

    // ----------------------------------
    // UPDATE HIGH SCORE
    // ----------------------------------

    private void UpdateHighScore()
    {
        int highScore = PlayerPrefs.GetInt("TrafficHighScore", 0);

        if (highScoreText != null)
            highScoreText.text = "HIGH SCORE: " + highScore;
    }

    // ----------------------------------
    // START GAME
    // ----------------------------------

    public void StartNormalGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(normalSceneName);
    }

    public void StartCasualGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(casualSceneName);
    }

    // ----------------------------------
    // OPEN / CLOSE GAME MODE
    // ----------------------------------

    public void OpenGameMode()
    {
        if (GameModeUI == null)
        {
            Debug.LogError("MainMenuUI: GameModeUI reference is missing!");
            return;
        }

        // Hide Main Menu.
        if (root != null)
            root.style.display = DisplayStyle.None;

        // Enabling the document (re)creates its root, so bind after enabling.
        GameModeUI.enabled = true;
        BindGameModeUI();

        GameModeUI.rootVisualElement.style.display = DisplayStyle.Flex;
    }

    public void CloseGameMode()
    {
        if (GameModeUI != null && GameModeUI.rootVisualElement != null)
            GameModeUI.rootVisualElement.style.display = DisplayStyle.None;

        ShowMainMenu();
    }

    // ----------------------------------
    // OPEN SETTINGS
    // ----------------------------------

    public void OpenSettings()
    {
        if (settingsUI == null)
        {
            Debug.LogError("MainMenuUI: SettingsUI reference is missing!");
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