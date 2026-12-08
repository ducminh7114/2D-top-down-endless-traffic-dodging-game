
using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance;

    [Header("UI Sounds")]
    public AudioClip hoverSound;
    public AudioClip pressSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float hoverVolume = 0.5f;

    [Range(0f, 1f)]
    public float pressVolume = 0.7f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    public void PlayHover()
    {
        if (hoverSound != null)
            audioSource.PlayOneShot(hoverSound, hoverVolume);
    }

    public void PlayPress()
    {
        if (pressSound != null)
            audioSource.PlayOneShot(pressSound, pressVolume);
    }
}
