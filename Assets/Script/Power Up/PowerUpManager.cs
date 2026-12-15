
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;

    [Header("References")]
    public UIDocument uiDocument;
    public Transform playerTransform;

    [Header("Available Power Ups")]
    public List<PowerUpDefinition> powerUps =
        new List<PowerUpDefinition>();

    private Dictionary<PowerUpDefinition, int> inventory =
        new Dictionary<PowerUpDefinition, int>();

    private Dictionary<PowerUpDefinition, Label> countLabels =
        new Dictionary<PowerUpDefinition, Label>();

    private Dictionary<Button, Action> buttonCallbacks =
        new Dictionary<Button, Action>();

    [Header("Traffic Slow")]
    public float TrafficTimeScale { get; private set; } = 1f;

    private Coroutine trafficSlowCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        foreach (PowerUpDefinition definition in powerUps)
        {
            if (definition != null &&
                !inventory.ContainsKey(definition))
            {
                inventory.Add(definition, 0);
            }
        }
    }

    private void Start()
    {
        FindPlayer();
    }

    private void OnEnable()
    {
        if (Instance != this)
            return;

        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogWarning(
                "PowerUpManager: UIDocument is not assigned."
            );

            return;
        }

        VisualElement root = uiDocument.rootVisualElement;

        foreach (PowerUpDefinition definition in powerUps)
        {
            if (definition == null)
                continue;

            if (!string.IsNullOrEmpty(definition.countLabelName))
            {
                Label label = root.Q<Label>(
                    definition.countLabelName
                );

                if (label != null)
                    countLabels[definition] = label;
            }

            if (!string.IsNullOrEmpty(definition.buttonName))
            {
                Button button = root.Q<Button>(
                    definition.buttonName
                );

                if (button != null &&
                    !buttonCallbacks.ContainsKey(button))
                {
                    PowerUpDefinition selectedDefinition =
                        definition;

                    Action callback = () =>
                    {
                        UsePowerUp(selectedDefinition);
                    };

                    button.clicked += callback;

                    buttonCallbacks.Add(button, callback);
                }
            }
        }

        UpdateInventoryUI();
    }

    private void OnDisable()
    {
        foreach (var pair in buttonCallbacks)
        {
            if (pair.Key != null)
                pair.Key.clicked -= pair.Value;
        }

        buttonCallbacks.Clear();
        countLabels.Clear();
    }

    private void OnDestroy()
    {
        CancelTrafficSlow();

        if (Instance == this)
            Instance = null;
    }

    private void FindPlayer()
    {
        if (playerTransform != null)
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            playerTransform = player.transform;
    }

    // ----------------------------------
    // INVENTORY
    // ----------------------------------

    public bool AddPowerUp(PowerUpDefinition definition)
    {
        if (definition == null)
            return false;

        if (!inventory.ContainsKey(definition))
            inventory.Add(definition, 0);

        inventory[definition]++;

        UpdateInventoryUI();

        Debug.Log(
            "Collected " + definition.displayName +
            ". Amount: " + inventory[definition]
        );

        return true;
    }

    public int GetPowerUpCount(PowerUpDefinition definition)
    {
        if (definition == null)
            return 0;

        if (!inventory.ContainsKey(definition))
            return 0;

        return inventory[definition];
    }

    // ----------------------------------
    // ACTIVATION
    // ----------------------------------

    public bool UsePowerUp(PowerUpDefinition definition)
    {
        if (definition == null || definition.effect == null)
            return false;

        if (GetPowerUpCount(definition) <= 0)
            return false;

        if (GameManager.Instance != null &&
            GameManager.Instance.currentState !=
            GameManager.GameState.Playing)
        {
            return false;
        }

        FindPlayer();

        if (playerTransform == null)
        {
            Debug.LogWarning("PowerUpManager: Player not found.");
            return false;
        }

        Vector3 activationPosition = playerTransform.position;

        PowerUpContext context = new PowerUpContext(
            this,
            playerTransform,
            activationPosition
        );

        bool activated = definition.effect.Activate(context);

        if (!activated)
            return false;

        inventory[definition]--;

        if (definition.activationEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                definition.activationEffectPrefab,
                activationPosition,
                Quaternion.identity
            );
            Destroy(effect, 0.5f);
        }

        UpdateInventoryUI();

        Debug.Log("Activated: " + definition.displayName);

        return true;
    }

    // ----------------------------------
    // TIME SLOW
    // ----------------------------------

    public void StartTrafficSlow(float slowFactor, float duration)
    {
        if (GameManager.Instance == null ||
            GameManager.Instance.currentState !=
            GameManager.GameState.Playing)
        {
            return;
        }

        if (trafficSlowCoroutine != null)
        {
            StopCoroutine(trafficSlowCoroutine);
            trafficSlowCoroutine = null;
        }

        trafficSlowCoroutine = StartCoroutine(
            TrafficSlowRoutine(slowFactor, duration)
        );
    }

    private IEnumerator TrafficSlowRoutine(
        float slowFactor,
        float duration)
    {
        TrafficTimeScale = Mathf.Clamp(
            slowFactor,
            0.05f,
            1f
        );

        // Apply slow effect to background as well.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetBackgroundSlow(
                TrafficTimeScale
            );
        }

        Debug.Log(
            "Traffic and background slowed to " +
            (TrafficTimeScale * 100f) + "%"
        );

        yield return new WaitForSeconds(
            Mathf.Max(0.1f, duration)
        );

        TrafficTimeScale = 1f;

        // Restore background speed.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetBackgroundSlow(1f);
        }

        trafficSlowCoroutine = null;

        Debug.Log("Traffic and background slow ended.");
    }

    public void CancelTrafficSlow()
    {
        if (trafficSlowCoroutine != null)
        {
            StopCoroutine(trafficSlowCoroutine);
            trafficSlowCoroutine = null;
        }

        TrafficTimeScale = 1f;

        // Always restore background speed.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetBackgroundSlow(1f);
        }
    }

    // ----------------------------------
    // UI
    // ----------------------------------

    private void UpdateInventoryUI()
    {
        foreach (var pair in countLabels)
        {
            if (pair.Value == null)
                continue;

            pair.Value.text = GetPowerUpCount(pair.Key).ToString();
        }
    }
}
