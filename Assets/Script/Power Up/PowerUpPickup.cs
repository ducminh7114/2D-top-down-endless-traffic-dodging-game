using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PowerUpPickup : MonoBehaviour
{
    public PowerUpDefinition definition;

    private bool collected;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(PowerUpDefinition newDefinition)
    {
        definition = newDefinition;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null && definition != null)
            spriteRenderer.sprite = definition.pickupSprite;

        Debug.Log($"[Pickup] Initialized: {definition?.displayName}");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[Pickup] Collision detected with: {other.name}");

        if (collected)
        {
            Debug.Log("[Pickup] Already collected.");
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.Log("[Pickup] No PlayerHealth found.");
            return;
        }

        Debug.Log("[Pickup] PlayerHealth found!");

        if (definition == null)
        {
            Debug.LogError("[Pickup] Definition is NULL!");
            return;
        }

        Debug.Log($"[Pickup] Definition: {definition.displayName}");

        if (PowerUpManager.Instance == null)
        {
            Debug.LogError("[Pickup] PowerUpManager.Instance is NULL!");
            return;
        }

        Debug.Log("[Pickup] Calling AddPowerUp...");

        bool result = PowerUpManager.Instance.AddPowerUp(definition);

        Debug.Log($"[Pickup] AddPowerUp result: {result}");

        if (result)
        {
            collected = true;

            Debug.Log($"[Pickup] Successfully collected: {definition.displayName}");

            // Find the carrier vehicle before destroying anything.
            TrafficVehicle carrier = GetComponentInParent<TrafficVehicle>();

            if (carrier != null)
            {
                Debug.Log("[Pickup] Destroying entire power-up carrier vehicle.");
                Destroy(carrier.gameObject);
            }
            else
            {
                Debug.Log("[Pickup] No carrier vehicle found. Destroying pickup only.");
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogWarning("[Pickup] AddPowerUp returned FALSE!");
        }
    }
}