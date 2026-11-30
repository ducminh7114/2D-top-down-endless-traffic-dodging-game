using System.Collections;
using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [Header("Visual")]
    public GameObject shieldVisual;

    private bool shieldActive;
    private bool consumeOnHit;

    private Coroutine shieldCoroutine;

    public bool IsActive => shieldActive;

    private void Awake()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    public void Activate(float duration, bool oneHitOnly)
    {
        shieldActive = true;
        consumeOnHit = oneHitOnly;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        if (shieldCoroutine != null)
            StopCoroutine(shieldCoroutine);

        shieldCoroutine = StartCoroutine(
            ShieldTimer(duration)
        );
    }

    public bool TryBlockHit()
    {
        if (!shieldActive)
            return false;

        if (consumeOnHit)
            Deactivate();

        return true;
    }

    private IEnumerator ShieldTimer(float duration)
    {
        yield return new WaitForSeconds(duration);

        shieldActive = false;
        shieldCoroutine = null;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    public void Deactivate()
    {
        shieldActive = false;

        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
            shieldCoroutine = null;
        }

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }
}
