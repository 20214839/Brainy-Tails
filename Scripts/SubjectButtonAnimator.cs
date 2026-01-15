using UnityEngine;
using System.Collections;

public class SubjectButtonAnimator : MonoBehaviour
{
    public GameObject[] subjectButtons; // Assign your buttons here
    public float popDelay = 0.3f;
    public float popScale = 1.2f;
    public float popTime = 0.4f;

    public AudioClip popSound;  // Drag your sound clip here in Unity
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        // Do NOT call AnimateButtonsInSequence() here
    }

    //Call this from another script when ready
    public void PlayPopSequence()
    {
        StartCoroutine(AnimateButtonsInSequence());
    }

    //Must be IEnumerator for coroutine
    IEnumerator AnimateButtonsInSequence()
    {
        //Step 1: Set ALL buttons to scale zero BEFORE animation starts
        foreach (GameObject btn in subjectButtons)
        {
            btn.transform.localScale = Vector3.zero;
        }

        //Step 2: Animate them one by one
        for (int i = 0; i < subjectButtons.Length; i++)
        {
            GameObject btn = subjectButtons[i];

            float delay = i * popDelay;

            yield return new WaitForSeconds(delay);

            LeanTween.scale(btn, Vector3.one, popTime)
                .setEaseOutBack()
                .setOnStart(() =>
                {
                    audioSource.PlayOneShot(popSound);
                });
        }
    }
}
