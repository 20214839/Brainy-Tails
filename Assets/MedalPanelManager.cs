using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MedalPanelManager : MonoBehaviour
{
    public AudioSource celebrationSound;
    public Button claimButton;
    public Button backToSubjectButton;

    public GameObject savedMessageText;
    public GameObject congratsText;
    public GameObject medalImage;

    public GameObject medalPanel;
    public GameObject subjectSelectionPanel;
    public GameObject characterGuideGroup;
    public AudioSource backgroundMusic;

    void Start()
    {
        // Hide the saved message at the start
        savedMessageText.SetActive(false);

        // Make back button uninteractable and faded
        SetButtonState(backToSubjectButton, false, 0.5f);

        // Show medal visuals when panel opens
        ShowMedal();
    }

    void ShowMedal()
    {
        Debug.Log("Showing medal visuals.");

        if (medalImage != null)
        {
            medalImage.SetActive(true);
            medalImage.transform.localScale = Vector3.zero;

            // Pop-in effect
            LeanTween.scale(medalImage, Vector3.one * 1.2f, 0.6f).setEaseOutBack();
        }

        // Play celebration sound immediately
        if (celebrationSound != null && celebrationSound.clip != null)
            celebrationSound.Play();
    }

    public void OnClaimButtonClicked()
    {
        //  Save the medal to PlayerPrefs
        PlayerPrefs.SetInt("Medal_SizesAndComparison", 1);
        PlayerPrefs.Save();

        PlayerPrefs.SetInt("Medal_AlphabetAndPhonics", 1);
        PlayerPrefs.Save();

        // Show "saved" message
        savedMessageText.SetActive(true);

        // Hide congratulations text, medal image, and claim button
        congratsText.SetActive(false);
        medalImage.SetActive(false);
        claimButton.gameObject.SetActive(false);

        // Start countdown to enable back button
        StartCoroutine(EnableBackButton());
    }

    IEnumerator EnableBackButton()
    {
        yield return new WaitForSeconds(3f);
        SetButtonState(backToSubjectButton, true, 1f); // Enable and brighten
    }

    void SetButtonState(Button btn, bool interactable, float alpha)
    {
        btn.interactable = interactable;
        Color color = btn.image.color;
        color.a = alpha;
        btn.image.color = color;
    }

    public void BackToSubjectSelection()
    {
        medalPanel.SetActive(false);
        subjectSelectionPanel.SetActive(true);
        characterGuideGroup.SetActive(true); // Show guide character and speech

        if (!backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
    }
}
