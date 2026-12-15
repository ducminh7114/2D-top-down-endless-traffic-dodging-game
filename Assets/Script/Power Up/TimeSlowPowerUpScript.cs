using UnityEngine;

[CreateAssetMenu(
    fileName = "TimeSlowEffect",
    menuName = "Traffic Game/Power Ups/Effects/Time Slow"
)]
public class TimeSlowPowerUpEffect : PowerUpEffect
{
    [Header("Time Slow Settings")]
    [Range(0.1f, 1f)]
    public float slowFactor = 0.35f;

    public float duration = 5f;

    public override bool Activate(PowerUpContext context)
    {
        if (context.Manager == null)
            return false;

        context.Manager.StartTrafficSlow(
            slowFactor,
            duration
        );

        Debug.Log("Traffic slowed!");

        return true;
    }
}