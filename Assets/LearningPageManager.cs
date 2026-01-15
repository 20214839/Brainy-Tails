using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LearningPageManager : MonoBehaviour
{
    [System.Serializable]
    public class LearningPage
    {
        public string instructionText;
        public string learningText;
        public Button[] buttons; // Interactive image-buttons
        public string miniTaskText;
        public Sprite[] optionImages;
        public int correctOptionIndex;
        public Vector2 optionButtonSize = new Vector2(200, 200); // default size
        public Vector2[] optionButtonPositions; // Leave null if not needed


    }

    public List<LearningPage> learningPages = new List<LearningPage>();
    public Transform buttonContainer;
    public GameObject buttonPrefab;

    public TMP_Text instructionText;
    public TMP_Text learningText;

    public TMP_Text miniTaskText;
    public Button[] optionButtons;
    public TMP_Text[] optionButtonTexts;

    public Button nextButton;
    public GameObject confettiEffect;

    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip celebrationSound; //  NEW: Celebration sound

    public GameObject leafParticles;
    public GameObject medalPanel;
    public GameObject thisPanel;


    private int currentPageIndex = 0;
    private bool[] buttonClicked;
    private bool isShowingMiniTask = false;

    void Start()
    {
        ShowPage(0);
    }

    void ShowPage(int index)
    {
        nextButton.gameObject.SetActive(false);
        confettiEffect.SetActive(false);
        ClearImageContainer();
        isShowingMiniTask = false;

        // Make sure instruction and learning text are visible again
        instructionText.gameObject.SetActive(true);
        learningText.gameObject.SetActive(true);

        var page = learningPages[index];
        instructionText.text = page.instructionText;
        learningText.text = page.learningText;
        miniTaskText.gameObject.SetActive(false); // Hide mini task at first

        //  Hide mini task option buttons
        foreach (var btn in optionButtons)
            btn.gameObject.SetActive(false);

        // Hide mini task option images (this was missing)
        foreach (var img in optionButtons)
            img.gameObject.SetActive(false);

        // Leaf particles
        if (leafParticles != null)
        {
            leafParticles.SetActive(true);
        }

        //  Setup learning buttons
        buttonClicked = new bool[page.buttons.Length];
        for (int i = 0; i < page.buttons.Length; i++)
        {
            Button srcBtn = page.buttons[i];
            GameObject newBtnObj = Instantiate(buttonPrefab, buttonContainer);
            Button newBtn = newBtnObj.GetComponent<Button>();
            newBtn.image.sprite = srcBtn.image.sprite;

            var srcClickable = srcBtn.GetComponent<ClickableImage>();
            if (srcClickable != null)
            {
                var newClickable = newBtn.gameObject.AddComponent<ClickableImage>();
                newClickable.voiceClip = srcClickable.voiceClip;
            }

            int capturedIndex = i;
            newBtn.onClick.AddListener(() => OnLearningButtonClicked(capturedIndex));
        }
    }


    void OnLearningButtonClicked(int index)
    {
        buttonClicked[index] = true;

        // Check if all buttons have been clicked at least once
        bool allClicked = true;
        foreach (bool clicked in buttonClicked)
        {
            if (!clicked)
            {
                allClicked = false;
                break;
            }
        }

        if (allClicked && !isShowingMiniTask)
        {
            nextButton.gameObject.SetActive(true);
        }
    }

    public void OnNextClicked()
    {
        if (!isShowingMiniTask)
        {
            // Hide learning visuals but NOT leaf particles
            learningText.gameObject.SetActive(false);
            instructionText.gameObject.SetActive(false);
            ClearImageContainer(); // This removes the learning buttons (Elephant, Mouse, etc.)

            // Show mini task UI
            ShowMiniTask();
        }
        else
        {

            // Stop victory sound if it's still playing
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }


            // Move to next page
            currentPageIndex++;
            if (currentPageIndex < learningPages.Count)
            {
                ShowPage(currentPageIndex);
            }
            else
            {
                thisPanel.SetActive(false);
                medalPanel.SetActive(true);
            }
        }
    }

    void ShowMiniTask()
    {
        isShowingMiniTask = true;
        nextButton.gameObject.SetActive(false);
        miniTaskText.gameObject.SetActive(true);

        var page = learningPages[currentPageIndex];
        miniTaskText.text = page.miniTaskText;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].gameObject.SetActive(true);
            optionButtons[i].image.sprite = page.optionImages[i];

            // SET CUSTOM SIZE HERE
            RectTransform rect = optionButtons[i].GetComponent<RectTransform>();
            rect.sizeDelta = page.optionButtonSize;

            // Optional: Override position if provided for this page
            if (page.optionButtonPositions != null && i < page.optionButtonPositions.Length)
            {
                rect.anchoredPosition = page.optionButtonPositions[i];
            }


            int capturedIndex = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => OnOptionSelected(capturedIndex));
        }
    }

    void OnOptionSelected(int selectedIndex)
    {
        var page = learningPages[currentPageIndex];
        if (selectedIndex == page.correctOptionIndex)
        {
            //  Play correct sound
            if (correctSound != null)
                audioSource.PlayOneShot(correctSound);

            //  Play celebration sound
            if (celebrationSound != null)
                audioSource.PlayOneShot(celebrationSound);

            //  Show confetti
            if (confettiEffect != null)
            {
                confettiEffect.SetActive(false); // Reset
                confettiEffect.SetActive(true);  // Re-trigger
                confettiEffect.GetComponent<ParticleSystem>().Play();
            }

            nextButton.gameObject.SetActive(true);
        }
        else
        {
            if (wrongSound != null)
                audioSource.PlayOneShot(wrongSound);
        }
    }

    void ClearImageContainer()
    {
        // Just hide existing buttons instead of destroying them
        foreach (Transform child in buttonContainer)
        {
            child.gameObject.SetActive(false);
        }
    }
}

