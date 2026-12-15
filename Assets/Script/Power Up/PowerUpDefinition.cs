using UnityEngine;

[CreateAssetMenu(fileName = "New PowerUp", menuName = "Traffic Game/Power Ups/PowerUpDefinition")]


public class PowerUpDefinition : ScriptableObject
{
    [Header("Information")]
    public string displayName;

    public Sprite pickupSprite;

    [Header("Effect")]
    public PowerUpEffect effect;

    [Tooltip("The duration of the power-up effect in seconds.")]
    public GameObject activationEffectPrefab;

    [Header("UI toolkit")]
    public string buttonName;
    public string countLabelName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
/*Each power-up will be a ScriptableObject asset. It stores its name, pickup appearance, effect, and UI element names.*/