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
            FindObjectsByType<TrafficVehicle>(
                FindObjectsSortMode.None
            );

        foreach (TrafficVehicle vehicle in vehicles)
        {
            if (vehicle != null)
                Destroy(vehicle.gameObject);
        }

        Debug.Log("All traffic destroyed!");

        return true;
    }
}