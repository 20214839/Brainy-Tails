using UnityEngine;
using TMPro;

public class PanelManager : MonoBehaviour
{
    public GameObject nameAgePanel;
    public GameObject genderPanel;
    public TextMeshProUGUI speechText;

    public void ShowGenderPanel()
    {
        nameAgePanel.SetActive(false);
        genderPanel.SetActive(true);
        speechText.text = "What's your gender?";
    }

    public void ShowNameAgePanel()
    {
        nameAgePanel.SetActive(true);
        genderPanel.SetActive(false);
        speechText.text = "Welcome to Brainy Tails!";
    }
}

