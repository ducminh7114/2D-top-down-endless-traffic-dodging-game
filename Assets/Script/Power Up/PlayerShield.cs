using UnityEngine;
using System.Collections;

public class PlayerShield : MonoBehaviour
{
    [Header("Shield Visual")]
    public GameObject shieldVisual;

    [Header("Shield Settings")]
    public bool consumeOnHit = false;

    [Header("Shield Deactivation Effect")]
    public GameObject shieldDeactivateEffect;
    public float effectLifetime = 2f;

    private bool isActive;
    private Coroutine shieldCoroutine;

    public bool IsActive => isActive;

    private void Awake()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    public void Activate(float duration, bool oneHitOnly)
    {
        consumeOnHit = oneHitOnly;

        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }

        isActive = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        shieldCoroutine = StartCoroutine(ShieldDuration(duration));
    }

    public bool TryBlockHit()
    {
        if (!isActive)
            return false;

        if (consumeOnHit)
        {
            Deactivate();
        }

        return true;
    }

    private IEnumerator ShieldDuration(float duration)
    {
        yield return new WaitForSeconds(duration);

        Deactivate();
    }

    public void Deactivate()
    {
        if (!isActive)
            return;

        isActive = false;

        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
            shieldCoroutine = null;
        }

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        if (shieldDeactivateEffect != null)
        {
            GameObject effect = Instantiate(
                shieldDeactivateEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, effectLifetime);
        }
    }
}