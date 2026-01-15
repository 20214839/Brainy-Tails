using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountingManager_Page3 : MonoBehaviour
{
    [Header("Learning Section")]
    public Button[] objectButtons;              // Buttons for object7 to object10
    public TMP_Text[] numberTexts;              // Texts for 7 to 10
    public AudioClip[] voiceClips;              // Voices for 7 to 10
    public AudioSource audioSource;
    public GameObject nextButton;
    public GameObject leafParticles;
    public TMP_Text instructionText;
    public GameObject confettiParticle;

    [Header("Mini Task Section")]
    public GameObject miniTaskGroup;
    public TMP_Text miniTaskInstructionText;
    public Button[] optionButtons;
    public int correctAnswer = 10;
    public GameObject continueButton;
    public GameObject medalPanel; // Drag in your medal panel here
    public GameObject currentPanel;       // This page's panel

    [Header("Sounds")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip celebrationSound;

    private bool[] objectClicked;
    private int clickedCount = 0;
    private bool nextShown = false;

    void Start()
    {
        objectClicked = new bool[objectButtons.Length];

        for (int i = 0; i < objectButtons.Length; i++)
        {
            int index = i;
            objectButtons[i].onClick.AddListener(() => OnObjectClicked(index));
            numberTexts[i].text = "";

            // Disable wobble at start
            var wobble = objectButtons[i].GetComponent<WobbleAnimation>();
            if (wobble != null) wobble.enabled = false;
        }

        if (leafParticles != null) leafParticles.SetActive(true);
        if (confettiParticle != null) confettiParticle.SetActive(false);
        if (miniTaskGroup != null) miniTaskGroup.SetActive(false);
        if (continueButton != null) continueButton.SetActive(false);

        nextButton.SetActive(false);

        foreach (var btn in optionButtons)
        {
            btn.onClick.AddListener(() => OnOptionClicked(btn));
        }

        AnimateEntry(); // Start entry animation and enable wobble after
    }

    void OnObjectClicked(int index)
    {
        if (numberTexts.Length > index)
            numberTexts[index].text = (index + 7).ToString(); // 7 to 10

        if (voiceClips.Length > index && voiceClips[index] != null)
            audioSource.PlayOneShot(voiceClips[index]);

        if (!objectClicked[index])
        {
            objectClicked[index] = true;
            clickedCount++;

            if (clickedCount == objectButtons.Length && !nextShown)
            {
                nextButton.SetActive(true);
                nextShown = true;
            }
        }
    }

    public void ShowMiniTask()
    {
        foreach (var btn in objectButtons) btn.gameObject.SetActive(false);
        foreach (var txt in numberTexts) txt.gameObject.SetActive(false);
        if (instructionText != null) instructionText.gameObject.SetActive(false);
        if (confettiParticle != null) confettiParticle.SetActive(false);

        nextButton.SetActive(false);
        if (miniTaskGroup != null) miniTaskGroup.SetActive(true);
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

                // SHOW CONTINUE BUTTON
                if (continueButton != null)
                    continueButton.SetActive(true);

            }
            else
            {
                if (wrongSound != null)
                    audioSource.PlayOneShot(wrongSound);
            }
        }
    }


    public void ShowMedalScreen()
    {
        currentPanel.SetActive(false);
        medalPanel.SetActive(true);
    }

    void AnimateEntry()
    {
        for (int i = 0; i < objectButtons.Length; i++)
        {
            var obj = objectButtons[i].gameObject;
            var localObj = obj;
            var localWobble = localObj.GetComponent<WobbleAnimation>();

            // Set initial scale to 1 (not zero) to avoid scale flicker
            localObj.transform.localScale = Vector3.one;

            LeanTween.scale(localObj, Vector3.one * 1.05f, 0.5f)
                     .setEaseOutBack()
                     .setDelay(i * 0.2f)
                     .setOnComplete(() =>
                     {
                         if (localWobble != null)
                             localWobble.enabled = true;
                     });
        }
    }
}
