
using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [Header("Explosion")]
    public GameObject explosionPrefab;
    public AudioClip explosionSound;
    [Range(0f, 1f)]
    public float explosionVolume = 1f;

    [Header("Health")]
    public int defaultHealthPoint;

    public Action onDead;
    public Action onHealthChanged;

    [HideInInspector] public int healthPoint;

    protected bool isDead = false;

    private void Start()
    {
        healthPoint = defaultHealthPoint;
        onHealthChanged?.Invoke();
    }

    public void TakeDamage(int value)
    {
        if (isDead || healthPoint <= 0 || value <= 0)
            return;

        healthPoint -= value;
        onHealthChanged?.Invoke();

        if (healthPoint <= 0)
            Die();
    }

    public void Heal(int value)
    {
        if (isDead || value <= 0)
            return;

        if (healthPoint >= defaultHealthPoint)
        {
            Debug.LogError("Player already at max health");
            return;
        }

        healthPoint = Mathf.Min(
            healthPoint + value,
            defaultHealthPoint
        );

        onHealthChanged?.Invoke();
    }

    protected virtual void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " is dying.");

        // Play explosion sound before destroying the object.
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(
                explosionSound,
                transform.position,
                explosionVolume
            );
        }

        // Create explosion effect.
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                explosionPrefab,
                transform.position,
                transform.rotation
            );

            Destroy(explosion, 1f);
        }

        // Destroy object.
        Destroy(gameObject);

        // Notify subscribers.
        onDead?.Invoke();
    }
}
