
using UnityEngine;

public class PlayerHealth : Health
{
    protected override void Die()
    {
        if (isDead)
            return;

        Debug.Log("PlayerHealth.Die() override called!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
        else
        {
            Debug.LogError("GameManager.Instance is NULL!");
        }

        base.Die();
    }
}
