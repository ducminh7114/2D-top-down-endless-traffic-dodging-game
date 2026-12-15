
using UnityEngine;

public class UiAudio : MonoBehaviour
{
    public static UiAudio Instance;

    [Header("UI Sounds")]
    public AudioClip hoverSound;
    public AudioClip pressSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float hoverVolume = 0.5f;

    [Range(0f, 1f)]
    public float pressVolume = 0.7f;

    public AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    public void PlayHover()
    {
        if (audioSource != null && hoverSound != null)
            audioSource.PlayOneShot(hoverSound, hoverVolume);
    }

    public void PlayPress()
    {
        if (audioSource != null && pressSound != null)
            audioSource.PlayOneShot(pressSound, pressVolume);
    }
}
