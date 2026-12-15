using UnityEngine;

// Stores information about the power-up activation.
public class PowerUpContext
{
    public PowerUpManager Manager { get; }
    public Transform Player { get; }
    public Vector3 ActivationPosition { get; }

    public PowerUpContext(
        PowerUpManager manager,
        Transform player,
        Vector3 activationPosition)
    {
        Manager = manager;
        Player = player;
        ActivationPosition = activationPosition;
    }
}

// Base class for all power-up effects.
public abstract class PowerUpEffect : ScriptableObject
{
    public abstract bool Activate(PowerUpContext context);
}