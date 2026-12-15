
using UnityEngine;
using UnityEngine.UIElements;

public class HighScoreDisplay : MonoBehaviour
{
    private Label highScoreText;

    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("UIDocument not found!");
            return;
        }

        var root = uiDocument.rootVisualElement;

        highScoreText = root.Q<Label>("HighScoreText");

        if (highScoreText == null)
        {
            Debug.LogError("HighScoreText Label not found in UI!");
            return;
        }

        UpdateHighScore();
    }

    private void UpdateHighScore()
    {
        int highScore = PlayerPrefs.GetInt(
            "TrafficHighScore",
            0
        );

        if (highScoreText != null)
        {
            highScoreText.text = "HIGH SCORE: " + highScore;
        }
    }
}


