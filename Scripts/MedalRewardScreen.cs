using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MedalRewardScreen : MonoBehaviour
{
    public GameObject medalObject;
    public TMP_Text messageText;
    public Button claimButton;
    public TMP_Text savedMessageText;
    public Button backToTopicsButton;
    public GameObject countingMedalPanel;
    public AudioSource medalMusicSource;
    public GameObject characterGuideGroup;
    public GameObject subjectSelectionPanel;
    public AudioSource backgroundMusic;

    [Header("Medal Topic Key")]
    public string currentTopicKey = "Counting"; // You set this from the Inspector per topic

    private CanvasGroup backButtonGroup;

    void Start()
    {
        Debug.Log("MedalRewardScreen started. Topic key: " + currentTopicKey);

        if (medalObject != null)
        {
            medalObject.transform.localScale = Vector3.zero;
            medalObject.SetActive(false);
        }

        if (messageText != null) messageText.gameObject.SetActive(false);
        if (claimButton != null) claimButton.gameObject.SetActive(false);
        if (savedMessageText != null) savedMessageText.gameObject.SetActive(false);

        backButtonGroup = backToTopicsButton.GetComponent<CanvasGroup>();
        if (backButtonGroup == null)
            backButtonGroup = backToTopicsButton.gameObject.AddComponent<CanvasGroup>();

        backButtonGroup.alpha = 0f;
        backToTopicsButton.interactable = false;
        backToTopicsButton.gameObject.SetActive(true);

        ShowMedal();
    }

    void ShowMedal()
    {
        Debug.Log("Showing medal visuals.");

        if (medalObject != null)
        {
            medalObject.SetActive(true);
            medalObject.transform.localScale = Vector3.zero;
            LeanTween.scale(medalObject, Vector3.one * 1.2f, 0.6f).setEaseOutBack();
        }

        if (medalMusicSource != null && medalMusicSource.clip != null)
            medalMusicSource.Play();

        if (messageText != null)
        {
            messageText.text = "Congratulations! You're now a " + currentTopicKey + " Star!";
            messageText.gameObject.SetActive(true);
        }

        if (claimButton != null)
            claimButton.gameObject.SetActive(true);
    }

    public void OnClaimPressed()
    {
        Debug.Log("Claim button pressed for topic: " + currentTopicKey);

        if (claimButton != null) claimButton.gameObject.SetActive(false);
        if (messageText != null) messageText.gameObject.SetActive(false);
        if (medalObject != null) medalObject.SetActive(false);

        if (savedMessageText != null)
        {
            savedMessageText.text = "Medal of Participation Saved!";
            savedMessageText.gameObject.SetActive(true);
        }

        // Save medal
        string key = "Medal_" + currentTopicKey;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        Debug.Log("Saved PlayerPrefs key: " + key + " = " + PlayerPrefs.GetInt(key));

        if (backButtonGroup != null)
        {
            backButtonGroup.alpha = 0.4f;
            backToTopicsButton.interactable = false;
        }

        StartCoroutine(EnableBackToTopicsAfterDelay());
    }

    IEnumerator EnableBackToTopicsAfterDelay()
    {
        yield return new WaitForSeconds(2f);

        if (backButtonGroup != null)
        {
            backButtonGroup.alpha = 1f;
            backToTopicsButton.interactable = true;
        }
    }

    public void BackToSubjectSelection()
    {
        Debug.Log("Returning to subject selection panel.");

        if (countingMedalPanel != null)
            countingMedalPanel.SetActive(false);

        if (subjectSelectionPanel != null)
            subjectSelectionPanel.SetActive(true);

        if (characterGuideGroup != null)
            characterGuideGroup.SetActive(true);

        if (savedMessageText != null)
            savedMessageText.gameObject.SetActive(false);

        if (!backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
    }
}
