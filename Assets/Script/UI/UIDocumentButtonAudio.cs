
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UIDocumentButtonAudio : MonoBehaviour
{
    private UIDocument uiDocument;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();

        RegisterButtonAudio();
    }

    private void RegisterButtonAudio()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
            return;

        var buttons = uiDocument.rootVisualElement.Query<Button>().ToList();

        foreach (Button button in buttons)
        {
            button.RegisterCallback<MouseEnterEvent>(OnButtonHover);
            button.RegisterCallback<ClickEvent>(OnButtonPress);
        }
    }

    private void OnButtonHover(MouseEnterEvent evt)
    {
        UiAudio.Instance?.PlayHover();
    }

    private void OnButtonPress(ClickEvent evt)
    {
        UiAudio.Instance?.PlayPress();
    }
}

