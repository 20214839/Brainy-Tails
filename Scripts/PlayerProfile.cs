using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerProfile : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField ageInput;
    public GameObject profilePage1;   // This page
    public GameObject genderPage2;    // Next page

    public void OnNextButtonClicked()
    {
        string playerName = nameInput.text;
        string playerAge = ageInput.text;

        if (string.IsNullOrEmpty(playerName) || string.IsNullOrEmpty(playerAge))
        {
            Debug.Log("Please fill in both fields.");
            return;
        }

        // Store the data (optional: use PlayerPrefs or static class later)
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetString("PlayerAge", playerAge);

        // Move to gender selection screen
        profilePage1.SetActive(false);
        genderPage2.SetActive(true);
    }
}
