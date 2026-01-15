using UnityEngine;
using TMPro;

public class SpeechBubbleManager : MonoBehaviour
{
    public TextMeshProUGUI speechText;

    public void ShowWelcome()
    {
        speechText.text = "Welcome to Brainy Tails";
    }

    public void ShowGenderPrompt()
    {
        speechText.text = "What's your gender?";
    }
}

