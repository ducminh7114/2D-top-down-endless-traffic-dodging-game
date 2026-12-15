
using UnityEngine;

public class EnemyHealth : Health
{
    [Header("Golden Enemy Explosion")]
    public GameObject goldenExplosionPrefab;

    protected override void Die()
    {
        // Check whether this enemy is golden.
        TrafficVehicle vehicle = GetComponent<TrafficVehicle>();

        if (vehicle != null && vehicle.isGolden)
        {
            // Replace normal explosion with golden explosion.
            if (goldenExplosionPrefab != null)
            {
                explosionPrefab = goldenExplosionPrefab;
            }
        }

        base.Die();
    }

    public void killEnemy()
    {
        Die();
    }
}

