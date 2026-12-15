
using UnityEngine;
using System.Collections;

public class DebugActiveState : MonoBehaviour
{
    private bool wasActive;

    private void Awake()
    {
        wasActive = gameObject.activeSelf;
        Debug.Log($"[ACTIVE DEBUG] {name} Awake. Active: {wasActive}", this);
    }

    private void OnEnable()
    {
        Debug.Log($"[ACTIVE DEBUG] {name} ENABLED", this);
    }

    private void OnDisable()
    {
        Debug.LogWarning(
            $"[ACTIVE DEBUG] {name} DISABLED!\n" +
            $"Object: {gameObject.name}\n" +
            $"Stack Trace:\n{System.Environment.StackTrace}",
            this
        );
    }

    private void Update()
    {
        if (wasActive && !gameObject.activeSelf)
        {
            Debug.LogError(
                $"[ACTIVE DEBUG] {name} changed to inactive!",
                this
            );
        }

        wasActive = gameObject.activeSelf;
    }
}
