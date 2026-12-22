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
    public string specialSceneName = "InGameSpecial";

    [Header("UI Documents")]
    public UIDocument uiDocument;
    public UIDocument GameModeUI;
    public UIDocument HighScoresUI;

    [Header("References")]
    public SettingsUI settingsUI;
    public ConfirmDeleteUI confirmDeleteUI;

    // Main menu elements.
    private Label highScoreText;
    private Button gameModeButton;
    private Button highScoresButton;
    private Button settingsButton;
    private Button deleteDataButton;
    private Button quitButton;

    // Game Mode document elements.
    private Button normalModeButton;
    private Button casualModeButton;
    private Button specialModeButton;
    private Button backButton;

    // High Scores document elements.
    private Label normalHighScoreText;
    private Label casualHighScoreText;
    private Label specialHighScoreText;
    private Button highScoresBackButton;

    private VisualElement root;
    private VisualElement gameModeRoot;
    private VisualElement highScoresRoot;

    private void OnEnable()
    {
        InitializeUI();
        GameManager.OnAllDataDeleted += HandleDataDeleted;
    }

    private void OnDisable()
    {
        GameManager.OnAllDataDeleted -= HandleDataDeleted;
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
        highScoresButton = root.Q<Button>("HighScoresButton");
        settingsButton = root.Q<Button>("SettingsButton");
        deleteDataButton = root.Q<Button>("DeleteDataButton");
        quitButton = root.Q<Button>("QuitButton");

        if (settingsUI != null)
            settingsUI.backDocument = uiDocument;

        if (gameModeButton != null)
            gameModeButton.clicked += OpenGameMode;

        if (highScoresButton != null)
            highScoresButton.clicked += OpenHighScores;
        else
            Debug.LogWarning("MainMenuUI: 'HighScoresButton' (type Button) not found in the main menu UXML.");

        if (settingsButton != null)
            settingsButton.clicked += OpenSettings;

        if (deleteDataButton != null)
            deleteDataButton.clicked += OpenConfirmDelete;
        else
            Debug.LogWarning("MainMenuUI: 'DeleteDataButton' (type Button) not found in the main menu UXML.");

        if (quitButton != null)
            quitButton.clicked += QuitGame;

        root.style.display = DisplayStyle.Flex;

        // Sub documents start hidden.
        if (GameModeUI != null && GameModeUI.rootVisualElement != null)
            GameModeUI.rootVisualElement.style.display = DisplayStyle.None;

        if (HighScoresUI != null && HighScoresUI.rootVisualElement != null)
            HighScoresUI.rootVisualElement.style.display = DisplayStyle.None;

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
        specialModeButton = gameModeRoot.Q<Button>("specialModeButton");
        backButton = gameModeRoot.Q<Button>("BackButton");

        if (normalModeButton != null)
            normalModeButton.clicked += StartNormalGame;
        else
            Debug.LogWarning("MainMenuUI: 'normalModeButton' not found in GameModeUI.");

        if (casualModeButton != null)
            casualModeButton.clicked += StartCasualGame;
        else
            Debug.LogWarning("MainMenuUI: 'casualModeButton' not found in GameModeUI.");

        if (specialModeButton != null)
            specialModeButton.clicked += StartSpecialGame;
        else
            Debug.LogWarning("MainMenuUI: 'specialModeButton' not found in GameModeUI.");

        if (backButton != null)
            backButton.clicked += CloseGameMode;
    }

    private void UnbindGameModeUI()
    {
        if (normalModeButton != null)
            normalModeButton.clicked -= StartNormalGame;

        if (casualModeButton != null)
            casualModeButton.clicked -= StartCasualGame;

        if (specialModeButton != null)
            specialModeButton.clicked -= StartSpecialGame;

        if (backButton != null)
            backButton.clicked -= CloseGameMode;

        normalModeButton = null;
        casualModeButton = null;
        specialModeButton = null;
        backButton = null;
        gameModeRoot = null;
    }

    // ----------------------------------
    // BIND HIGH SCORES UI
    // ----------------------------------

    private void BindHighScoresUI()
    {
        UnbindHighScoresUI();

        highScoresRoot = HighScoresUI.rootVisualElement;

        normalHighScoreText = highScoresRoot.Q<Label>("NormalHighScoreText");
        casualHighScoreText = highScoresRoot.Q<Label>("CasualHighScoreText");
        specialHighScoreText = highScoresRoot.Q<Label>("SpecialHighScoreText");
        highScoresBackButton = highScoresRoot.Q<Button>("BackButton");

        if (highScoresBackButton != null)
            highScoresBackButton.clicked += CloseHighScores;

        RefreshHighScoresUI();
    }

    private void UnbindHighScoresUI()
    {
        if (highScoresBackButton != null)
            highScoresBackButton.clicked -= CloseHighScores;

        normalHighScoreText = null;
        casualHighScoreText = null;
        specialHighScoreText = null;
        highScoresBackButton = null;
        highScoresRoot = null;
    }

    private void RefreshHighScoresUI()
    {
        if (normalHighScoreText != null)
            normalHighScoreText.text =
                GameManager.GetHighScore(normalSceneName).ToString();

        if (casualHighScoreText != null)
            casualHighScoreText.text =
                GameManager.GetHighScore(casualSceneName).ToString();

        if (specialHighScoreText != null)
            specialHighScoreText.text =
                GameManager.GetHighScore(specialSceneName).ToString();
    }

    // ----------------------------------
    // UNREGISTER EVENTS
    // ----------------------------------

    private void UnregisterEvents()
    {
        if (gameModeButton != null)
            gameModeButton.clicked -= OpenGameMode;

        if (highScoresButton != null)
            highScoresButton.clicked -= OpenHighScores;

        if (settingsButton != null)
            settingsButton.clicked -= OpenSettings;

        if (deleteDataButton != null)
            deleteDataButton.clicked -= OpenConfirmDelete;

        if (quitButton != null)
            quitButton.clicked -= QuitGame;

        UnbindGameModeUI();
        UnbindHighScoresUI();
    }

    // ----------------------------------
    // HIGH SCORE (main menu label shows the best of all modes)
    // ----------------------------------

    private void UpdateHighScore()
    {
        int best = Mathf.Max(
            GameManager.GetHighScore(normalSceneName),
            GameManager.GetHighScore(casualSceneName),
            GameManager.GetHighScore(specialSceneName)
        );

        if (highScoreText != null)
            highScoreText.text = "HIGH SCORE: " + best;
    }

    // ----------------------------------
    // DELETE ALL DATA (separate Confirm Delete document)
    // ----------------------------------

    public void OpenConfirmDelete()
    {
        Debug.Log("MainMenuUI: Delete Data clicked.");

        if (confirmDeleteUI == null)
        {
            Debug.LogError("MainMenuUI: Confirm Delete UI is not assigned in the Inspector!");
            return;
        }

        // ConfirmDeleteUI closes itself after Yes or No.
        confirmDeleteUI.Open(ConfirmDeleteAllData);
    }

    private void ConfirmDeleteAllData()
    {
        if (GameManager.Instance != null)
        {
            // Same delete as in-game. Fires GameManager.OnAllDataDeleted -> HandleDataDeleted().
            GameManager.Instance.DeleteAllData();
        }
        else
        {
            Debug.LogWarning("MainMenuUI: No GameManager in the scene, using static delete.");

            GameManager.DeleteSavedData(new[]
            {
                normalSceneName,
                casualSceneName,
                specialSceneName
            });

            HandleDataDeleted();
        }
    }

    private void HandleDataDeleted()
    {
        UpdateHighScore();
        RefreshHighScoresUI();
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

    public void StartSpecialGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(specialSceneName);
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

        if (root != null)
            root.style.display = DisplayStyle.None;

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
    // OPEN / CLOSE HIGH SCORES
    // ----------------------------------

    public void OpenHighScores()
    {
        if (HighScoresUI == null)
        {
            Debug.LogError("MainMenuUI: HighScoresUI reference is missing!");
            return;
        }

        if (root != null)
            root.style.display = DisplayStyle.None;

        HighScoresUI.enabled = true;
        BindHighScoresUI();

        HighScoresUI.rootVisualElement.style.display = DisplayStyle.Flex;
    }

    public void CloseHighScores()
    {
        if (HighScoresUI != null && HighScoresUI.rootVisualElement != null)
            HighScoresUI.rootVisualElement.style.display = DisplayStyle.None;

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

        if (root != null)
            root.style.display = DisplayStyle.None;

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