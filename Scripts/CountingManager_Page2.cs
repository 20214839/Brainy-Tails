using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountingManager_Page2 : MonoBehaviour
{
    [Header("Learning Section")]
    public Button[] pencilButtons;              // pencil4, 5, 6
    public TMP_Text[] numberTexts;              // NumberText4, 5, 6
    public AudioClip[] voiceClips;              // Voice for 4, 5, 6
    public AudioSource audioSource;
    public GameObject nextButton;
    public GameObject leafParticles;
    public TMP_Text instructionText;
    public GameObject confettiParticle;

    [Header("Mini Task Section")]
    public GameObject miniTaskGroup;
    public TMP_Text miniTaskInstructionText;
    public Button[] optionButtons;
    public int correctAnswer = 6;
    public GameObject continueButton;

    [Header("Sounds")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip celebrationSound;

    [Header("Navigation")]
    public GameObject currentPanel;       // This page's panel
    public GameObject nextPanel;          // Page 3 panel

    private bool[] pencilClicked;         // Track which pencils were clicked
    private int pencilsClickedCount = 0;
    private bool nextShown = false;

    void Start()
    {
        pencilClicked = new bool[pencilButtons.Length];

        for (int i = 0; i < pencilButtons.Length; i++)
        {
            int index = i;
            pencilButtons[i].onClick.AddListener(() => OnPencilClicked(index));
            numberTexts[i].text = "";

            // Disable wobble initially
            var wobble = pencilButtons[i].GetComponent<WobbleAnimation>();
            if (wobble != null)
                wobble.enabled = false;
        }

        if (leafParticles != null) leafParticles.SetActive(true);
        if (confettiParticle != null) confettiParticle.SetActive(false);
        if (miniTaskGroup != null) miniTaskGroup.SetActive(false);
        if (continueButton != null) continueButton.SetActive(false);
        if (nextButton != null) nextButton.SetActive(false);

        // Setup option button listeners
        foreach (var btn in optionButtons)
        {
            btn.onClick.AddListener(() => OnOptionClicked(btn));
        }

        // Animate entry and enable wobble correctly
        for (int i = 0; i < pencilButtons.Length; i++)
        {
            GameObject currentObj = pencilButtons[i].gameObject;
            var localObj = currentObj; // Capture to avoid closure issue

            localObj.transform.localScale = Vector3.one; // Set to normal scale

            LeanTween.scale(localObj, Vector3.one * 1.05f, 0.5f)
                .setEaseOutBack()
                .setDelay(i * 0.2f)
                .setOnComplete(() =>
                {
                    var wobble = localObj.GetComponent<WobbleAnimation>();
                    if (wobble != null)
                        wobble.enabled = true;
                });
        }
    }

    void OnPencilClicked(int index)
    {
        // Show number
        if (numberTexts.Length > index)
            numberTexts[index].text = (index + 4).ToString(); // Index + 4 for pencils 4-6

        // Play sound
        if (voiceClips.Length > index && voiceClips[index] != null)
            audioSource.PlayOneShot(voiceClips[index]);

        // Track unique clicks
        if (!pencilClicked[index])
        {
            pencilClicked[index] = true;
            pencilsClickedCount++;

            if (pencilsClickedCount == pencilButtons.Length && !nextShown)
            {
                nextButton.SetActive(true);
                nextShown = true;
            }
        }
    }

    public void ShowMiniTask()
    {
        foreach (var btn in pencilButtons) btn.gameObject.SetActive(false);
        foreach (var txt in numberTexts) txt.gameObject.SetActive(false);
        if (instructionText != null) instructionText.gameObject.SetActive(false);
        if (nextButton != null) nextButton.SetActive(false);
        if (confettiParticle != null) confettiParticle.SetActive(false);
        if (miniTaskGroup != null) miniTaskGroup.SetActive(true);
    }

    public void GoToNextPanel()
    {
        if (currentPanel != null) currentPanel.SetActive(false);
        if (nextPanel != null) nextPanel.SetActive(true);
    }

    void OnOptionClicked(Button clickedButton)
    {
        string selectedText = clickedButton.GetComponentInChildren<TMP_Text>().text;

        if (int.TryParse(selectedText, out int selectedNumber))
        {
            if (selectedNumber == correctAnswer)
            {
                if (confettiParticle != null)
                {
                    confettiParticle.SetActive(true);
                    var ps = confettiParticle.GetComponent<ParticleSystem>();
                    if (ps != null) ps.Play();
                }

                if (correctSound != null) audioSource.PlayOneShot(correctSound);
                if (celebrationSound != null) audioSource.PlayOneShot(celebrationSound);

                if (continueButton != null) continueButton.SetActive(true);
            }
            else
            {
                if (wrongSound != null) audioSource.PlayOneShot(wrongSound);
            }
        }
    }
}
