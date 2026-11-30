/*The pickup is separate from the traffic vehicle. A vehicle can spawn a pickup, but the pickup handles its own collision and collection.
*/
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PowerUpPickup : MonoBehaviour
{
    public PowerUpDefinition definition;

    private bool collected;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        Collider2D pickupCollider = GetComponent<Collider2D>();

        pickupCollider.isTrigger = true;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(PowerUpDefinition newDefinition)
    {
        definition = newDefinition;
        collected = false;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if(spriteRenderer != null && definition != null)
        {
            spriteRenderer.sprite = definition.pickupSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || definition == null) return;
        if (other.CompareTag("Player") && other.transform.root.CompareTag("Player"))
        {
            return;
        }

        if(PowerUpManager.Instance == null)
        {
            return;
        }

        if(PowerUpManager.Instance.AddPowerUp(definition))
        {
            collected = true;
            Destroy(gameObject);
        }
    }
}
