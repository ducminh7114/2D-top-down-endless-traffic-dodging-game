using UnityEngine;

[CreateAssetMenu(
    fileName = "DestroyAllTrafficEffect",
    menuName = "Traffic Game/Power Ups/Effects/Destroy All"
)]
public class DestroyAllTrafficEffect : PowerUpEffect
{
    public override bool Activate(PowerUpContext context)
    {
        TrafficVehicle[] vehicles =
            Object.FindObjectsByType<TrafficVehicle>(
                FindObjectsInactive.Exclude
            );

        if (vehicles.Length == 0)
        {
            Debug.Log("No traffic vehicles found.");
            return false;
        }

        foreach (TrafficVehicle vehicle in vehicles)
        {
            if (vehicle != null)
            {
                Object.Destroy(vehicle.gameObject);
            }
        }

        Debug.Log($"Destroyed {vehicles.Length} traffic vehicles!");

        return true;
    }
}