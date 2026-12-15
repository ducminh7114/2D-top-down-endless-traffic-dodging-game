
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        MainMenu,
        Playing,
        GameOver
    }

    [Header("Game State")]
    public GameState currentState = GameState.MainMenu;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Difficulty")]
    public float scorePerSecond = 10f;
    public float baseTrafficSpeed = 8f;
    public float maximumTrafficSpeed = 16f;

    public float baseSpawnInterval = 0.5f;
    public float minimumSpawnInterval = 0.1f;

    [Range(0f, 1f)]
    public float baseUniqueCarChance = 0.05f;

    [Range(0f, 1f)]
    public float maximumUniqueCarChance = 0.30f;

    public float scoreForMaximumDifficulty = 1000f;

    [Header("References")]
    public TrafficSpawner trafficSpawner;
    public ScrollingBG scrollingBG;
    public DayNightManager dayNightManager;

    [Header("Coin System")]
    public int totalCoins { get; private set; }

    private const string HIGH_SCORE_KEY = "TrafficHighScore";
    private const string COINS_KEY = "TrafficCoins";

    private Label coinText;

    [Header("UI Document")]
    public UIDocument uiDocument;

    private Label scoreText;
    private Label highScoreText;

    [Header("Game Over UI")]
    public GameOverUI gameOverUI;

    [Header("Pause Menu")]
    public PauseMenuUI pauseMenuUI;

    private Button pauseButton;

    [Header("Game Over Hide UI:")]

    [Header("UI Documents To Hide")]
    public List<UIDocument> documentsToHide =
        new List<UIDocument>();

    private Dictionary<UIDocument, bool> documentStates =
    new Dictionary<UIDocument, bool>();

    [Header("Background Audio")]
    [SerializeField] private AudioSource BGAudio;
    [SerializeField] private AudioClip BGAudioClip;
    [SerializeField] private bool loopBackgroundMusic = true;
    [SerializeField, Range(0f, 1f)] private float bgMusicVolume = 1f;

    private float scoreTimer;

    public int currentScore { get; private set; }
    public int highScore { get; private set; }

    public float Difficulty01 { get; private set; }
    public float CurrentTrafficSpeed { get; private set; }
    public float CurrentSpawnInterval { get; private set; }
    public float UniqueCarChance { get; private set; }

    // Traffic slow settings
    private float trafficSlowFactor = 1f;
    private bool isTrafficSlowed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadPlayerData();

        SetupBGAudio();
    }

    private void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError(
                "GameManager: InGame UIDocument not assigned!"
            );

            return;
        }

        RefreshUIReferences();

        if (pauseButton != null)
            pauseButton.clicked += OpenPauseMenu;

        UpdateUI();
    }

    private void OnDisable()
    {
        if (pauseButton != null)
            pauseButton.clicked -= OpenPauseMenu;
    }

    private void Start()
    {
        if (currentState == GameState.MainMenu)
            return;

        StartGame();
    }

    private void LoadPlayerData()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        totalCoins = PlayerPrefs.GetInt(COINS_KEY, 0);
    }

    private void SavePlayerData()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.SetInt(COINS_KEY, totalCoins);

        PlayerPrefs.Save();
    }

    public void RefreshUIReferences()
    {
        if (uiDocument == null)
            return;

        VisualElement root =
            uiDocument.rootVisualElement;

        coinText = root.Q<Label>("CoinText");
        scoreText = root.Q<Label>("ScoreText");
        highScoreText = root.Q<Label>("HighScoreText");

        pauseButton = root.Q<Button>("PauseButton");

        Debug.Log("GameManager: HUD references refreshed.");
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        totalCoins += amount;

        SavePlayerData();
        UpdateUI();
    }


    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0)
            return false;

        if (totalCoins < amount)
            return false;

        totalCoins -= amount;

        SavePlayerData();
        UpdateUI();

        return true;
    }


    private void Update()
    {
        if (currentState != GameState.Playing)
            return;

        scoreTimer += Time.deltaTime;

        while (scoreTimer >= 1f)
        {
            scoreTimer -= 1f;

            currentScore += Mathf.RoundToInt(scorePerSecond);

            UpdateDifficulty();
            UpdateUI();
        }
    }

    public void StartGame()
    {
        currentScore = 0;
        scoreTimer = 0f;

        currentState = GameState.Playing;

        Time.timeScale = 1f;

        PlayBGAudio();

        isTrafficSlowed = false;
        trafficSlowFactor = 1f;

        if (scrollingBG != null)
            scrollingBG.SetSpeedMultiplier(1f);

        if (gameOverUI != null)
            gameOverUI.Hide();

        UpdateDifficulty();
        UpdateUI();
    }

    private void UpdateDifficulty()
    {
        Difficulty01 = Mathf.Clamp01(
            currentScore / Mathf.Max(1f, scoreForMaximumDifficulty)
        );

        CurrentTrafficSpeed = Mathf.Lerp(
            baseTrafficSpeed,
            maximumTrafficSpeed,
            Difficulty01
        );

        CurrentSpawnInterval = Mathf.Lerp(
            baseSpawnInterval,
            minimumSpawnInterval,
            Difficulty01
        );

        UniqueCarChance = Mathf.Lerp(
            baseUniqueCarChance,
            maximumUniqueCarChance,
            Difficulty01
        );

        if (trafficSpawner != null)
        {
            trafficSpawner.SetDifficulty(
                CurrentTrafficSpeed,
                CurrentSpawnInterval,
                UniqueCarChance
            );
        }

        if (scrollingBG != null)
        {
            scrollingBG.SetBackgroundSpeed(Difficulty01);

            // Maintain slow effect when difficulty changes
            scrollingBG.SetSpeedMultiplier(
                isTrafficSlowed ? trafficSlowFactor : 1f
            );
        }

        if (dayNightManager != null)
        {
            dayNightManager.CheckScore(currentScore);
        }
    }

    // =====================================
    // TRAFFIC SLOW POWER-UP
    // =====================================

    public void StartTrafficSlow(float slowFactor, float duration)
    {
        if (currentState != GameState.Playing)
            return;

        trafficSlowFactor = Mathf.Clamp(slowFactor, 0.1f, 1f);
        isTrafficSlowed = true;

        // Slow down background
        if (scrollingBG != null)
        {
            scrollingBG.SetSpeedMultiplier(trafficSlowFactor);
        }

        Debug.Log("Traffic and background slowed!");
    }

    public void StopTrafficSlow()
    {
        isTrafficSlowed = false;
        trafficSlowFactor = 1f;

        if (scrollingBG != null)
        {
            scrollingBG.SetSpeedMultiplier(1f);
        }

        Debug.Log("Traffic and background speed restored!");
    }

    public bool IsTrafficSlowed()
    {
        return isTrafficSlowed;
    }

    public float GetTrafficSlowFactor()
    {
        return trafficSlowFactor;
    }


    public void GameOver()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.GameOver;

        if (PowerUpManager.Instance != null)
            PowerUpManager.Instance.CancelTrafficSlow();

        StopTrafficSlow();

        if (currentScore > highScore)
        {
            highScore = currentScore;
            SavePlayerData();
        }

        StopBGAudio();

        HideOtherDocuments();

        UpdateUI();

        // Display the separate Game Over UI.
        if (gameOverUI != null)
        {
            gameOverUI.Show(
                currentScore,
                highScore
            );
        }
        else
        {
            Debug.LogWarning(
                "GameManager: GameOverUI is not assigned!"
            );
        }

        Time.timeScale = 0f;

        Debug.Log("Game Over successfully executed!");
    }

    private void UpdateUI()
    {
        // Recover references if the UI was rebuilt.
        if (uiDocument != null &&
            (coinText == null ||
             scoreText == null ||
             highScoreText == null))
        {
            RefreshUIReferences();
        }

        if (scoreText != null)
            scoreText.text = currentScore.ToString();

        if (highScoreText != null)
            highScoreText.text = highScore.ToString();

        if (coinText != null)
            coinText.text = totalCoins.ToString();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void OpenPauseMenu()
    {
        if (currentState != GameState.Playing)
            return;

        if (pauseMenuUI != null)
        {
            pauseMenuUI.OpenPauseMenu();
        }
        else
        {
            Debug.LogWarning("GameManager: PauseMenuUI is not assigned!");
        }
    }

    public void DeleteAllData()
    {
        // Delete existing game data
        PlayerPrefs.DeleteKey(HIGH_SCORE_KEY);
        PlayerPrefs.DeleteKey(COINS_KEY);

        highScore = 0;
        totalCoins = 0;
        currentScore = 0;

        // Reset all purchased skins and equip first car
        if (SkinManager.Instance != null)
        {
            SkinManager.Instance.ResetSkinData();
        }

        PlayerPrefs.Save();

        UpdateUI();

        if (currentState == GameState.GameOver &&
            gameOverUI != null)
        {
            gameOverUI.Show(currentScore, highScore);
        }

        Debug.LogWarning("ALL DATA HAS BEEN DELETED");
    }


    public void SetBackgroundSlow(float multiplier)
    {
        if (scrollingBG == null)
            return;

        scrollingBG.SetSpeedMultiplier(multiplier);
    }

    private void HideOtherDocuments()
    {
        documentStates.Clear();

        foreach (UIDocument document in documentsToHide)
        {
            if (document == null || document == uiDocument)
                continue;

            if (gameOverUI != null &&
                document == gameOverUI.GetComponent<UIDocument>())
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

    private void SetupBGAudio()
    {
        // Get AudioSource if not assigned in Inspector
        if (BGAudio == null)
            BGAudio = GetComponent<AudioSource>();

        if (BGAudio == null)
        {
            Debug.LogError(
                "GameManager: No AudioSource found or assigned!"
            );
            return;
        }

        if (BGAudioClip == null)
        {
            Debug.LogError(
                "GameManager: Background Audio Clip is not assigned!"
            );
            return;
        }

        BGAudio.clip = BGAudioClip;
        BGAudio.loop = loopBackgroundMusic;
        BGAudio.volume = bgMusicVolume;
        BGAudio.playOnAwake = false;
        BGAudio.ignoreListenerPause = true;

        PlayBGAudio();
    }

    private void PlayBGAudio()
    {
        if (BGAudio == null || BGAudio.clip == null)
            return;

        if (!BGAudio.isPlaying)
            BGAudio.Play();
    }

    private void StopBGAudio()
    {
        if (BGAudio != null && BGAudio.isPlaying)
            BGAudio.Stop();
    }
}
