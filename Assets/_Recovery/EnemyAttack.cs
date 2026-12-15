
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Damage")]
    public Health health;
    public int damage = 1;
    public int enemyDamage = 1;

    private TrafficVehicle vehicle;

    private void Awake()
    {
        vehicle = GetComponent<TrafficVehicle>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth playerHealth =
            collision.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = collision.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        // Golden vehicles are harmless.
        bool isGoldenVehicle =
            vehicle != null && vehicle.isGolden;

        // Power-up carrier vehicles are harmless.
        bool isPowerUpCarrier =
            vehicle != null && vehicle.carriesPowerUp;

        if (isGoldenVehicle || isPowerUpCarrier)
        {
            Debug.Log("Special vehicle: no damage.");
            return;
        }

        PlayerShield shield =
            playerHealth.GetComponent<PlayerShield>();

        if (shield != null && shield.TryBlockHit())
        {
            Debug.Log("Shield blocked the damage!");
            health.TakeDamage(enemyDamage);
            return;
        }

        playerHealth.TakeDamage(damage);

        if (health != null)
        {
            health.TakeDamage(enemyDamage);
        }
    }
}
