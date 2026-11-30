using UnityEngine;

[CreateAssetMenu(
    fileName = "TimeSlowEffect",
    menuName = "Traffic Game/Power Ups/Effects/Time Slow"
)]
public class TimeSlowPowerUpEffect : PowerUpEffect
{
    [Header("Slow Settings")]
    [Range(0.05f, 1f)]
    public float slowFactor = 0.35f;

    [Min(0.1f)]
    public float duration = 5f;

    public override bool Activate(PowerUpContext context)
    {
        if (context.Manager == null)
            return false;

        context.Manager.StartTrafficSlow(
            slowFactor,
            duration
        );

        return true;
    }
}