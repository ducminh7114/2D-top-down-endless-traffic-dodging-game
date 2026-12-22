using System;
using UnityEngine;
using UnityEngine.UIElements;

public class ConfirmDeleteUI : MonoBehaviour
{
    public UIDocument uiDocument;

    private VisualElement root;
    private Button yesButton;
    private Button noButton;
    private Action onConfirmed;

    private void OnEnable()
    {
        Bind();

        if (root != null)
            root.style.display = DisplayStyle.None;
    }

    private void OnDisable()
    {
        Unbind();
    }

    private void Bind()
    {
        Unbind();

        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("ConfirmDeleteUI: UIDocument not assigned!");
            return;
        }

        root = uiDocument.rootVisualElement;

        if (root == null)
        {
            Debug.LogError("ConfirmDeleteUI: rootVisualElement is null. Check Source Asset and Panel Settings.");
            return;
        }

        yesButton = root.Q<Button>("YesButton");
        noButton = root.Q<Button>("NoButton");

        if (yesButton == null || noButton == null)
            Debug.LogWarning("ConfirmDeleteUI: 'YesButton' or 'NoButton' (type Button) not found in the Confirm Delete UXML.");

        if (yesButton != null) yesButton.clicked += OnYes;
        if (noButton != null) noButton.clicked += Close;
    }

    private void Unbind()
    {
        if (yesButton != null) yesButton.clicked -= OnYes;
        if (noButton != null) noButton.clicked -= Close;

        yesButton = null;
        noButton = null;
        root = null;
    }

    // Call this with the method to run when the player presses Yes.
    public void Open(Action onConfirmedCallback)
    {
        onConfirmed = onConfirmedCallback;

        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("ConfirmDeleteUI: UIDocument not assigned!");
            return;
        }

        // Works even if the object was left inactive in the scene.
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        uiDocument.enabled = true;
        Bind();

        if (root == null)
            return;

        root.style.display = DisplayStyle.Flex;

        Debug.Log("ConfirmDeleteUI: opened.");
    }

    private void OnYes()
    {
        onConfirmed?.Invoke();
        onConfirmed = null;
        Close();
    }

    public void Close()
    {
        if (root != null)
            root.style.display = DisplayStyle.None;
    }
}