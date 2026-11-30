using UnityEngine;

[CreateAssetMenu(
    fileName = "ShieldEffect",
    menuName = "Traffic Game/Power Ups/Effects/Shield"
)]
public class ShieldPowerUpEffect : PowerUpEffect
{
    [Header("Shield Settings")]
    [Min(0.1f)]
    public float duration = 8f;

    [Tooltip("If enabled, shield disappears after blocking one hit.")]
    public bool oneHitOnly = false;

    public override bool Activate(PowerUpContext context)
    {
        if (context.Player == null)
            return false;

        PlayerShield shield =
            context.Player.GetComponent<PlayerShield>();

        if (shield == null)
        {
            Debug.LogError(
                "PlayerShield component is missing from Player!"
            );

            return false;
        }

        shield.Activate(duration, oneHitOnly);

        return true;
    }
}
