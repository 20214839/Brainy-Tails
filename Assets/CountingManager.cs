using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountingManager : MonoBehaviour
{
    [Header("Learning Section")]
    public Button[] appleButtons;              // Apple1, Apple2, Apple3
    public TMP_Text[] numberTexts;             // NumberText1, NumberText2, NumberText3
    public AudioClip[] voiceClips;             // Voice1, Voice2, Voice3
    public AudioSource audioSource;            // Drag LearningPanel’s AudioSource
    public GameObject leafParticles;           // Re-enable falling leaves
    public GameObject nextButton;              // Shows after all apples clicked once
    public TMP_Text instructionText;           // Drag the counting instruction text

    [Header("Mini Task Section")]
    public GameObject miniTaskGroup;           // MiniTaskGroup parent
    public TMP_Text miniTaskInstructionText;   // Instruction: "How many apples do you see?"
    public Button[] optionButtons;             // 3 option buttons
    public int correctAnswer = 2;              // Correct answer for mini task (2 apples)
    public GameObject confettiParticle;        // Drag fireworks prefab here
    public GameObject boardImage;              // To hide learning apples when mini task starts
    public GameObject continueButton;          // Shows after correct answer

    [Header("Mini Task Sounds")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip celebrationSound; // Sound that plays with fireworks

    [Header("Navigation")]
    public GameObject currentPanel;       // This page's panel
    public GameObject nextPanel;          // Page 2 panel


    private bool[] appleClicked;
    private int applesClickedCount = 0;
    private bool nextShown = false;

    void Start()
    {
        appleClicked = new bool[appleButtons.Length];

        for (int i = 0; i < appleButtons.Length; i++)
        {
            int index = i;
            appleButtons[i].onClick.AddListener(() => OnAppleClicked(index));
        }

        foreach (var text in numberTexts)
            text.text = "";

        nextButton.SetActive(false);

        if (leafParticles != null)
            leafParticles.SetActive(true);

        if (miniTaskGroup != null)
            miniTaskGroup.SetActive(false);

        if (confettiParticle != null)
            confettiParticle.SetActive(false);

        if (continueButton != null)
            continueButton.SetActive(false);

        foreach (var btn in optionButtons)
            btn.onClick.AddListener(() => OnOptionClicked(btn));
    }

    void OnAppleClicked(int index)
    {
        // Always play voice and show number on click
        if (voiceClips.Length > index && voiceClips[index] != null)
            audioSource.PlayOneShot(voiceClips[index]);

        if (numberTexts.Length > index)
            numberTexts[index].text = (index + 1).ToString();

        // Track first-time clicks only
        if (!appleClicked[index])
        {
            appleClicked[index] = true;
            applesClickedCount++;

            if (applesClickedCount == appleButtons.Length && !nextShown)
            {
                nextButton.SetActive(true);
                nextShown = true;
            }
        }
    }

    // Called by Next Button after learning stage
    public void ShowMiniTask()
    {
        // Hide learning visuals
        foreach (var button in appleButtons)
            button.gameObject.SetActive(false);

        foreach (var text in numberTexts)
            text.gameObject.SetActive(false);

        nextButton.SetActive(false);

        // Hide the counting instruction text
        if (instructionText != null)
            instructionText.gameObject.SetActive(false);

        // Show mini task
        if (miniTaskGroup != null)
            miniTaskGroup.SetActive(true);

        if (confettiParticle != null)
            confettiParticle.SetActive(false);

        if (continueButton != null)
            continueButton.SetActive(false);
    }

    public void GoToNextPanel()
    {
        currentPanel.SetActive(false);
        nextPanel.SetActive(true);
    }



    void OnOptionClicked(Button clickedButton)
    {
        string selectedText = clickedButton.GetComponentInChildren<TMP_Text>().text;

        if (int.TryParse(selectedText, out int selectedNumber))
        {
            if (selectedNumber == correctAnswer)
            {
                // Confetti
                if (confettiParticle != null)
                {
                    confettiParticle.SetActive(true);
                    var ps = confettiParticle.GetComponent<ParticleSystem>();
                    if (ps != null) ps.Play();
                }

                // Immediate positive feedback
                if (correctSound != null)
                    audioSource.PlayOneShot(correctSound);

                // Celebration sound (e.g., cheer)
                if (celebrationSound != null)
                    audioSource.PlayOneShot(celebrationSound);

                // Show continue button
                if (continueButton != null)
                    continueButton.SetActive(true);
            }
            else
            {
                // Buzzer / Wrong answer feedback
                if (wrongSound != null)
                    audioSource.PlayOneShot(wrongSound);
            }
        }
    }
}