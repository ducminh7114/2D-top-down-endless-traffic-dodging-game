using UnityEngine;

[CreateAssetMenu(
    fileName = "ShieldEffect",
    menuName = "Traffic Game/Power Ups/Effects/Shield"
)]
public class ShieldPowerUpEffect : PowerUpEffect
{
    [Header("Shield Settings")]
    public float duration = 8f;
    public bool oneHitOnly = false;

    public override bool Activate(PowerUpContext context)
    {
        if (context.Player == null)
            return false;

        PlayerShield shield =
            context.Player.GetComponent<PlayerShield>();

        if (shield == null)
        {
            Debug.LogError("Player is missing PlayerShield component!");
            return false;
        }

        shield.Activate(duration, oneHitOnly);

        Debug.Log("Shield Activated!");

        return true;
    }
}