using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TopicPageManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject subjectPanel;
    public GameObject mathTopicsPanel;
    public GameObject englishTopicsPanel;
    public GameObject scienceAndNatureTopicsPanel;
    public GameObject happyLivingTopicsPanel;

    [Header("Avatar")]
    public Image avatarDisplay;
    public Sprite boyAvatar;
    public Sprite girlAvatar;

    [Header("Topic Headings")]
    public TMP_Text mathHeading;
    public TMP_Text englishHeading;
    public TMP_Text scienceHeading;
    public TMP_Text happyLivingHeading;

    [Header("Character Guide Group")]
    public GameObject characterGuideGroup;

    public GameObject learningPanel_Counting1;
    public GameObject learningPanel_Counting2;
    public GameObject learningPanel_Counting3;
    public GameObject learningPanel_Generic;
    public GameObject learningPanel_AlphabetAndPhonics;

    [Header("Loading Handler")]
    public LoadingPageGiraffe loadingPageScript;

    private void Start()
    {
        mathTopicsPanel.SetActive(false);
        englishTopicsPanel.SetActive(false);
        scienceAndNatureTopicsPanel.SetActive(false);
        happyLivingTopicsPanel.SetActive(false);

        if (PlayerPrefs.HasKey("gender"))
        {
            subjectPanel.SetActive(true);
            LoadAvatar();
        }
        else
        {
            subjectPanel.SetActive(false);
        }
    }

    public void OpenTopicPanel(string subjectName)
    {
        Debug.Log("Opening topic panel for: " + subjectName);

        subjectPanel.SetActive(false);
        mathTopicsPanel.SetActive(false);
        englishTopicsPanel.SetActive(false);
        scienceAndNatureTopicsPanel.SetActive(false);
        happyLivingTopicsPanel.SetActive(false);

        characterGuideGroup.SetActive(false);

        switch (subjectName)
        {
            case "Math":
                mathTopicsPanel.SetActive(true);
                break;
            case "English":
                englishTopicsPanel.SetActive(true);
                break;
            case "ScienceAndNature":
                scienceAndNatureTopicsPanel.SetActive(true);
                break;
            case "HappyLiving":
                happyLivingTopicsPanel.SetActive(true);
                break;
            default:
                Debug.LogWarning("Unknown subject: " + subjectName);
                break;
        }
    }

    public void BackToSubjectPanel()
    {
        subjectPanel.SetActive(true);
        mathTopicsPanel.SetActive(false);
        englishTopicsPanel.SetActive(false);
        scienceAndNatureTopicsPanel.SetActive(false);
        happyLivingTopicsPanel.SetActive(false);
        characterGuideGroup.SetActive(true);
    }

    public void OnTopicSelected(string topicName)
    {
        topicName = topicName.Trim(); // remove leading/trailing spaces
        Debug.Log("Topic selected: " + topicName);

        // First, turn off all panels
        if (learningPanel_Counting1 != null) learningPanel_Counting1.SetActive(false);
        if (learningPanel_Counting2 != null) learningPanel_Counting2.SetActive(false);
        if (learningPanel_Counting3 != null) learningPanel_Counting3.SetActive(false);
        if (learningPanel_Generic != null) learningPanel_Generic.SetActive(false);

        mathTopicsPanel.SetActive(false);
        englishTopicsPanel.SetActive(false);
        scienceAndNatureTopicsPanel.SetActive(false);
        happyLivingTopicsPanel.SetActive(false);
        characterGuideGroup.SetActive(false);

        // Handle topics
        switch (topicName)
        {
            case "Counting":
                Debug.Log("Loading Counting Panels");
                if (loadingPageScript != null)
                {
                    loadingPageScript.SetCurrentTopicPanel(mathTopicsPanel); // Or use a generic one
                    loadingPageScript.SetLearningPanel(learningPanel_Counting1); // This starts the chain
                    loadingPageScript.StartLoading();
                }
                break;

            case "Sizes and Comparison":
                Debug.Log("Loading Sizes and Comparison Panel");
                if (loadingPageScript != null)
                {
                    loadingPageScript.SetCurrentTopicPanel(mathTopicsPanel); // Or use a generic one
                    loadingPageScript.SetLearningPanel(learningPanel_Generic);
                    loadingPageScript.StartLoading();
                }
                break;

            case "Alphabet and Phonics":
                Debug.Log("Loading Alphabet and Phonics Panel");
                if (loadingPageScript != null)
                {
                    loadingPageScript.SetCurrentTopicPanel(englishTopicsPanel);
                    loadingPageScript.SetLearningPanel(learningPanel_AlphabetAndPhonics);
                    loadingPageScript.StartLoading();
                }
                break;

            default:
                Debug.LogWarning("Unknown topic: " + topicName);
                break;
        }
    }

    private void LoadAvatar()
    {
        string gender = PlayerPrefs.GetString("gender", "boy");

        if (gender == "boy" && boyAvatar != null)
            avatarDisplay.sprite = boyAvatar;
        else if (gender == "girl" && girlAvatar != null)
            avatarDisplay.sprite = girlAvatar;
    }
}
