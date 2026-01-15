using UnityEngine;
using UnityEngine.UI;

public class LoadingPageGiraffe : MonoBehaviour
{
    public GameObject giraffeAnimator; // GiraffeMover
    public GameObject loadingPanel;

    [HideInInspector]
    public GameObject learningPanel; // This will now be set dynamically

    public GameObject leafParticles; // Assign in Inspector
    public AudioSource backgroundMusic;  // Assign in Inspector
    public AudioClip scooterSoundClip; // Assign in Inspector

    private AudioSource scooterAudioSource;
    public float showLearningDelay = 4f; // Match your animation length
    private Animator animator;

    // Reference to the topic panel that needs to be deactivated
    private GameObject currentTopicPanel;

    void Awake()
    {
        loadingPanel.SetActive(false);
        if (learningPanel != null)
            learningPanel.SetActive(false);

        animator = giraffeAnimator.GetComponent<Animator>();
        // Leaf particles should stay active in Editor
    }

    // Call this before StartLoading to set which topic panel to hide
    public void SetCurrentTopicPanel(GameObject panel)
    {
        currentTopicPanel = panel;
    }

    // Allow other scripts to set the learning panel dynamically
    public void SetLearningPanel(GameObject panel)
    {
        learningPanel = panel;
    }

    public void StartLoading()
    {
        loadingPanel.SetActive(true);
        animator.Play("GiraffeMove");

        if (leafParticles != null)
            leafParticles.SetActive(false);

        if (backgroundMusic != null)
            backgroundMusic.Pause();

        if (scooterSoundClip != null)
        {
            scooterAudioSource = gameObject.AddComponent<AudioSource>();
            scooterAudioSource.clip = scooterSoundClip;
            scooterAudioSource.loop = false;
            scooterAudioSource.playOnAwake = false;
            scooterAudioSource.Play();
        }

        Invoke(nameof(ShowLearningPanel), showLearningDelay);
    }

    void ShowLearningPanel()
    {
        loadingPanel.SetActive(false);

        if (currentTopicPanel != null)
            currentTopicPanel.SetActive(false);

        if (learningPanel != null)
            learningPanel.SetActive(true);
    }
}
