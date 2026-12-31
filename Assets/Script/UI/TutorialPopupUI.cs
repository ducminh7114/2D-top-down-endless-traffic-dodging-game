using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class TutorialPopupUI : MonoBehaviour
{
    private const string SEEN_PREFIX = "TrafficTutorialSeen_";
    private const string RESET_COUNT_KEY = "TrafficTutorialResetCount";

    public static bool IsOpen { get; private set; }

    [Header("Identity")]
    [Tooltip("Leave empty to use the scene name.")]
    [SerializeField] private string tutorialId = "";

    [Header("Content (set per scene / mode)")]
    [SerializeField] private string title = "How To Play";
    [SerializeField] private Sprite picture;
    [SerializeField, TextArea(2, 4)]
    private string[] instructions = { "Drag to steer and avoid the traffic." };
    [SerializeField] private string backButtonText = "Back";

    [Header("Behaviour")]
    [SerializeField] private bool showOnFirstVisit = true;

    [Tooltip("Also pop up the moment data is deleted (GameManager.DeleteAllData).")]
    [SerializeField] private bool showRightAfterReset = false;

    [Tooltip("Game speed while the popup is open. 0 = frozen.")]
    [SerializeField, Range(0f, 1f)] private float timeScaleWhileOpen = 0f;

    [Header("Open Button (optional)")]
    [Tooltip("UIDocument that contains the help button, e.g. the HUD.")]
    [SerializeField] private UIDocument openButtonDocument;
    [SerializeField] private string openButtonName = "TutorialButton";

    private VisualElement popupRoot;
    private Button backButton;
    private Button openButton;
    private float previousTimeScale = 1f;
    private bool isShowing;

    private string SeenKey => SEEN_PREFIX + tutorialId;

    // "Seen" is only valid if it was saved after the latest data reset.
    private bool HasBeenSeen =>
        PlayerPrefs.GetInt(SeenKey, -1) == PlayerPrefs.GetInt(RESET_COUNT_KEY, 0);

    // Called by GameManager when data is deleted. Covers every scene.
    public static void ResetAllTutorials()
    {
        PlayerPrefs.SetInt(
            RESET_COUNT_KEY,
            PlayerPrefs.GetInt(RESET_COUNT_KEY, 0) + 1
        );
    }

    private void Awake()
    {
        if (string.IsNullOrEmpty(tutorialId))
            tutorialId = SceneManager.GetActiveScene().name;
    }

    private void OnEnable()
    {
        GameManager.OnAllDataDeleted += HandleDataDeleted;

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        root.StretchToParentSize();

        popupRoot = root.Q<VisualElement>("TutorialRoot");
        backButton = root.Q<Button>("BackButton");

        if (popupRoot == null || backButton == null)
        {
            Debug.LogError("TutorialPopupUI: assign TutorialPopup.uxml to this UIDocument.");
            return;
        }

        backButton.clicked += Close;
        popupRoot.style.display = DisplayStyle.None;
    }

    private IEnumerator Start()
    {
        BindOpenButton();

        // Wait one frame so GameManager.StartGame() has already set timeScale to 1.
        // Otherwise it would undo the pause.
        yield return null;

        if (showOnFirstVisit && !HasBeenSeen)
            Open();
    }

    private void OnDisable()
    {
        GameManager.OnAllDataDeleted -= HandleDataDeleted;

        if (backButton != null)
            backButton.clicked -= Close;

        if (isShowing)
        {
            Time.timeScale = previousTimeScale;
            isShowing = false;
            IsOpen = false;
        }
    }

    private void OnDestroy()
    {
        if (openButton != null)
            openButton.clicked -= Open;
    }

    private void BindOpenButton()
    {
        if (openButtonDocument == null)
            return;

        openButton = openButtonDocument.rootVisualElement?.Q<Button>(openButtonName);

        if (openButton != null)
            openButton.clicked += Open;
        else
            Debug.LogWarning($"TutorialPopupUI: button '{openButtonName}' not found.");
    }

    public void Open()
    {
        if (isShowing || popupRoot == null)
            return;

        FillContent();

        previousTimeScale = Time.timeScale;
        Time.timeScale = timeScaleWhileOpen;

        popupRoot.style.display = DisplayStyle.Flex;
        isShowing = true;
        IsOpen = true;
    }

    public void Close()
    {
        if (!isShowing)
            return;

        popupRoot.style.display = DisplayStyle.None;
        Time.timeScale = previousTimeScale;
        isShowing = false;
        IsOpen = false;

        PlayerPrefs.SetInt(SeenKey, PlayerPrefs.GetInt(RESET_COUNT_KEY, 0));
        PlayerPrefs.Save();
    }

    private void HandleDataDeleted()
    {
        if (showRightAfterReset)
            Open();
    }

    private void FillContent()
    {
        Label titleLabel = popupRoot.Q<Label>("TutorialTitle");
        if (titleLabel != null)
            titleLabel.text = title;

        VisualElement image = popupRoot.Q<VisualElement>("TutorialImage");
        if (image != null)
        {
            image.style.display = picture != null ? DisplayStyle.Flex : DisplayStyle.None;

            if (picture != null)
                image.style.backgroundImage = new StyleBackground(picture);
        }

        VisualElement list = popupRoot.Q<VisualElement>("InstructionList");
        if (list != null)
        {
            list.Clear();

            foreach (string line in instructions)
            {
                Label label = new Label(line);
                label.AddToClassList("tutorial-line");
                list.Add(label);
            }
        }

        backButton.text = backButtonText;
    }
}