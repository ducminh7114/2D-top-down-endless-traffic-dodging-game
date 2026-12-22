
using UnityEngine;
using UnityEngine.UIElements;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    public UIDocument uiDocument;

    private VisualElement root;
    private VisualElement gameOverPanel;

    private Label gameOverScoreText;
    private Label gameOverHighScoreText;

    private Button restartButton;
    private Button mainMenuButton;
    private Button deleteAllDataButton;

    private void Awake()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument != null)
        {
            uiDocument.rootVisualElement
                .style.display = DisplayStyle.Flex;
        }
    }

    private void OnEnable()
    {
        RefreshReferences();

        if (restartButton != null)
            restartButton.clicked += RestartGame;

        if (mainMenuButton != null)
            mainMenuButton.clicked += ReturnToMainMenu;

        if (deleteAllDataButton != null)
            deleteAllDataButton.clicked += DeleteAllData;

        Hide();
    }

    private void OnDisable()
    {
        if (restartButton != null)
            restartButton.clicked -= RestartGame;

        if (mainMenuButton != null)
            mainMenuButton.clicked -= ReturnToMainMenu;

        if (deleteAllDataButton != null)
            deleteAllDataButton.clicked -= DeleteAllData;
    }

    public void RefreshReferences()
    {
        if (uiDocument == null)
            return;

        root = uiDocument.rootVisualElement;

        gameOverPanel =
            root.Q<VisualElement>("gameOverPanel");

        gameOverScoreText =
            root.Q<Label>("GameOverScoreText");

        gameOverHighScoreText =
            root.Q<Label>("GameOverHighScoreText");

        restartButton =
            root.Q<Button>("RestartButton");

        mainMenuButton =
            root.Q<Button>("MainMenuButton");

        deleteAllDataButton =
            root.Q<Button>("DeleteAllDataButton");
    }

    public void Show(int score, int highScore)
    {
        RefreshReferences();

        if (gameOverPanel != null)
            gameOverPanel.style.display = DisplayStyle.Flex;

        if (gameOverScoreText != null)
            gameOverScoreText.text = score.ToString();

        if (gameOverHighScoreText != null)
            gameOverHighScoreText.text = highScore.ToString();
    }

    public void Hide()
    {
        if (gameOverPanel != null)
            gameOverPanel.style.display = DisplayStyle.None;
    }

    private void RestartGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartGame();
    }

    private void ReturnToMainMenu()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToMainMenu();
    }

    private void DeleteAllData()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RequestDeleteAllData();
    }
}

