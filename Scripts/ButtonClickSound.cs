using UnityEngine;

public class ButtonClickSound : MonoBehaviour
{
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.enabled = true; // Make sure it's not disabled
    }

    public void PlayClick()
    {
        if (audioSource != null && audioSource.enabled)
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioSource is missing or disabled.");
        }
    }
}
