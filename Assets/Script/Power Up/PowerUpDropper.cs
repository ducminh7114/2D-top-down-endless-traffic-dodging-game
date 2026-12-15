using System.Collections.Generic;
using UnityEngine;

public class PowerUpDropper : MonoBehaviour
{
    [Header("Drop Settings")]
    [Range(0f, 1f)]
    public float dropChance = 0.05f;

    public PowerUpPickup pickupPrefab;

    [Header("Available Power Ups")]
    public List<PowerUpDefinition> possiblePowerUps =
        new List<PowerUpDefinition>();

    [Header("Pickup Position")]
    public Vector3 localSpawnOffset =
        new Vector3(0f, 0f, 0f);

    private void Start()
    {
        if (pickupPrefab == null ||
            possiblePowerUps.Count == 0)
        {
            return;
        }

        // Roll the drop chance.
        if (Random.value >= dropChance)
            return;

        List<PowerUpDefinition> validPowerUps =
            new List<PowerUpDefinition>();

        foreach (PowerUpDefinition definition in possiblePowerUps)
        {
            if (definition != null)
                validPowerUps.Add(definition);
        }

        if (validPowerUps.Count == 0)
            return;

        // Choose one random power-up.
        PowerUpDefinition selectedPowerUp =
            validPowerUps[
                Random.Range(0, validPowerUps.Count)
            ];

        // Make the pickup follow its vehicle.
        PowerUpPickup pickup = Instantiate(
            pickupPrefab,
            transform.position,
            Quaternion.identity,
            transform
        );

        pickup.transform.localPosition = localSpawnOffset;

        pickup.Initialize(selectedPowerUp);

        TrafficVehicle vehicle = GetComponent<TrafficVehicle>();

        if (vehicle != null)
        {
            vehicle.carriesPowerUp = true;
        }

        Debug.Log("Vehicle is now a power-up carrier.");
    }

}
