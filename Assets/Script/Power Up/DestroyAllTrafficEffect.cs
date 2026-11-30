using UnityEngine;

[CreateAssetMenu(
    fileName = "DestroyAllEffect",
    menuName = "Traffic Game/Power Ups/Effects/Destroy All"
)]
public class DestroyAllTrafficEffect : PowerUpEffect
{
    public override bool Activate(PowerUpContext context)
    {
        TrafficVehicle[] vehicles =
            FindObjectsByType<TrafficVehicle>(
                FindObjectsSortMode.None
            );

        foreach (TrafficVehicle vehicle in vehicles)
        {
            if (vehicle != null)
                Destroy(vehicle.gameObject);
        }

        Debug.Log(
            "Destroy All activated! Destroyed " +
            vehicles.Length + " vehicles."
        );

        return true;
    }
}
