using System.Collections;
using UnityEngine;

public class TopicButtonAnimator : MonoBehaviour
{
    public GameObject[] topicButtons;         // Drag all 4 topic buttons for each panel here
    public float delayBetweenButtons = 0.25f; // Time between each pop
    public Vector3 popScale = new Vector3(1.2f, 1.2f, 1f);
    public float animationTime = 0.4f;

    public AudioClip popSoundClip;            // Assign your pop sound AudioClip here
    private AudioSource audioSource;          // AudioSource component used to play the clip

    void Awake()
    {
        // Try to get AudioSource, add if not present
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void OnEnable()
    {
        ResetButtonScales();
        StartCoroutine(PopInSequence());
    }

    void ResetButtonScales()
    {
        foreach (GameObject button in topicButtons)
        {
            button.transform.localScale = Vector3.zero;
        }
    }

    IEnumerator PopInSequence()
    {
        foreach (GameObject button in topicButtons)
        {
            // Animate scale
            LeanTween.scale(button, popScale, animationTime).setEaseOutBack();
            LeanTween.scale(button, Vector3.one, animationTime).setDelay(animationTime);

            // Play pop sound clip
            if (popSoundClip != null)
            {
                audioSource.PlayOneShot(popSoundClip);
            }

            yield return new WaitForSeconds(delayBetweenButtons);
        }
    }
}

