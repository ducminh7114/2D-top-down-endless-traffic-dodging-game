
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenuUI : MonoBehaviour
{
    [Header("References")]
    public UIDocument uiDocument;
    public SettingsUI settingsUI;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    [Header("UI Documents To Hide")]
    public List<UIDocument> documentsToHide =
        new List<UIDocument>();

    [Header("Pause Settings")]
    public KeyCode pauseKey = KeyCode.Escape;
    public float resumeDelay = 3f;

    private VisualElement root;
    private VisualElement pausePanel;

    private Button continueButton;
    private Button settingsButton;
    private Button mainMenuButton;

    private Label countdownLabel;

    private Coroutine resumeCoroutine;

    private bool isPaused;
    private bool isResuming;

    private Dictionary<UIDocument, bool> documentStates =
        new Dictionary<UIDocument, bool>();

    private void Awake()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument != null)
        {
            root = uiDocument.rootVisualElement;

            pausePanel = root.Q<VisualElement>("PausePanel");

            if (pausePanel != null)
                pausePanel.style.display = DisplayStyle.None;
        }

        if (settingsUI != null)
            settingsUI.pauseMenu = this;
    }

    private void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
            return;

        root = uiDocument.rootVisualElement;

        pausePanel = root.Q<VisualElement>("PausePanel");

        continueButton = root.Q<Button>("ContinueButton");
        settingsButton = root.Q<Button>("SettingsButton");
        mainMenuButton = root.Q<Button>("MainMenuButton");

        countdownLabel = root.Q<Label>("CountdownLabel");

        if (continueButton != null)
            continueButton.clicked += ContinueGame;

        if (settingsButton != null)
            settingsButton.clicked += OpenSettings;

        if (mainMenuButton != null)
            mainMenuButton.clicked += ReturnToMainMenu;

        if (pausePanel != null)
            pausePanel.style.display = DisplayStyle.None;
    }

    private void OnDisable()
    {
        if (continueButton != null)
            continueButton.clicked -= ContinueGame;

        if (settingsButton != null)
            settingsButton.clicked -= OpenSettings;

        if (mainMenuButton != null)
            mainMenuButton.clicked -= ReturnToMainMenu;
    }

    private void Update()
    {
        if (Input.GetKeyDown(pauseKey))
        {
            if (isPaused || isResuming)
                return;

            if (GameManager.Instance != null &&
                GameManager.Instance.currentState ==
                GameManager.GameState.Playing)
            {
                OpenPauseMenu();
            }
        }
    }

    // ----------------------------------
    // PAUSE
    // ----------------------------------

    public void OpenPauseMenu()
    {
        if (isPaused || isResuming)
            return;

        if (GameManager.Instance == null ||
            GameManager.Instance.currentState !=
            GameManager.GameState.Playing)
            return;

        isPaused = true;

        Time.timeScale = 0f;

        HideOtherDocuments();

        if (pausePanel != null)
            pausePanel.style.display = DisplayStyle.Flex;

        if (countdownLabel != null)
            countdownLabel.style.display = DisplayStyle.None;

        Debug.Log("Game Paused");
    }

    private void HideOtherDocuments()
    {
        documentStates.Clear();

        foreach (UIDocument document in documentsToHide)
        {
            if (document == null || document == uiDocument)
                continue;

            if (settingsUI != null &&
                document == settingsUI.GetComponent<UIDocument>())
                continue;

            if (!documentStates.ContainsKey(document))
            {
                documentStates.Add(
                    document,
                    document.enabled
                );

                document.enabled = false;
            }
        }
    }

    private void RestoreOtherDocuments()
    {
        foreach (var pair in documentStates)
        {
            if (pair.Key != null)
                pair.Key.enabled = pair.Value;
        }

        documentStates.Clear();
    }

    // ----------------------------------
    // CONTINUE
    // ----------------------------------

    public void ContinueGame()
    {
        if (!isPaused || isResuming)
            return;

        if (resumeCoroutine != null)
            StopCoroutine(resumeCoroutine);

        resumeCoroutine = StartCoroutine(
            ResumeCountdown()
        );
    }

    private IEnumerator ResumeCountdown()
    {
        isResuming = true;

        if (pausePanel != null)
            pausePanel.style.display = DisplayStyle.None;

        if (countdownLabel != null)
            countdownLabel.style.display = DisplayStyle.Flex;

        float remainingTime = resumeDelay;

        while (remainingTime > 0f)
        {
            if (countdownLabel != null)
            {
                countdownLabel.text =
                    Mathf.CeilToInt(remainingTime).ToString();
            }

            yield return new WaitForSecondsRealtime(1f);
            remainingTime -= 1f;
        }

        if (countdownLabel != null)
            countdownLabel.style.display = DisplayStyle.None;

        // Restore the HUD and other documents.
        RestoreOtherDocuments();

        // Allow UI Toolkit to rebuild its visual trees.
        yield return null;

        // Reacquire HUD references and refresh their values.
        if (GameManager.Instance != null)
            GameManager.Instance.RefreshUIReferences();

        Time.timeScale = 1f;

        isPaused = false;
        isResuming = false;

        resumeCoroutine = null;

        Debug.Log("Game Resumed");
    }

    // ----------------------------------
    // SETTINGS
    // ----------------------------------

    private void OpenSettings()
    {
        if (settingsUI == null)
        {
            Debug.LogWarning(
                "PauseMenuUI: SettingsUI is not assigned."
            );

            return;
        }

        if (pausePanel != null)
            pausePanel.style.display = DisplayStyle.None;

        settingsUI.OpenFromPause(this);
    }

    public void ReturnFromSettings()
    {
        if (pausePanel != null)
            pausePanel.style.display = DisplayStyle.Flex;
    }

    // ----------------------------------
    // MAIN MENU
    // ----------------------------------

    public void ReturnToMainMenu()
    {
        if (resumeCoroutine != null)
        {
            StopCoroutine(resumeCoroutine);
            resumeCoroutine = null;
        }

        RestoreOtherDocuments();

        Time.timeScale = 1f;

        isPaused = false;
        isResuming = false;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        if (resumeCoroutine != null)
            StopCoroutine(resumeCoroutine);

        // Avoid leaving the game paused if this object is destroyed.
        if (isPaused || isResuming)
            Time.timeScale = 1f;
    }
}

