using UnityEngine;
using UnityEngine.UI;

public class GenderSelector : MonoBehaviour
{
    public Button boyButton;
    public Button girlButton;
    public Button startGameButton;
    public Animator giraffeAnimator;
    public SpeechBubbleManager speechBubbleManager; // Drag it in from Inspector
    public GameObject subjectSelectionPanel; // drag this in Inspector
    public SubjectButtonAnimator subjectAnimator; // Drag in from Inspector
    public GameObject genderPanel; // optional: hide it when done
    public GameObject characterGuideGroup;



    private string selectedGender = "";

    void Start()
    {
        // Add listeners to buttons
        boyButton.onClick.AddListener(() => SelectGender("Boy"));
        girlButton.onClick.AddListener(() => SelectGender("Girl"));
        startGameButton.onClick.AddListener(StartGame);

        // Optionally disable Start Game button until gender is selected
        startGameButton.interactable = false;
    }

    void SelectGender(string gender)
    {
        selectedGender = gender;
        Debug.Log("Selected Gender: " + gender);

        // Enable Start Game
        startGameButton.interactable = true;

        // Optional: visual feedback
        HighlightSelected(gender);
    }

    void HighlightSelected(string gender)
    {
        Color selectedColor = new Color(0.7f, 0.8f, 0.9f); // Soft gray-blue
        Color defaultColor = Color.white;

        boyButton.image.color = (gender == "Boy") ? selectedColor : defaultColor;
        girlButton.image.color = (gender == "Girl") ? selectedColor : defaultColor;
    }

    void StartGame()
    {
        Debug.Log("Starting game as: " + selectedGender);

        // Save gender if needed
        PlayerPrefs.SetString("SelectedGender", selectedGender);

        giraffeAnimator.enabled = false; // Stop the swaying animation

        speechBubbleManager.speechText.text = "What will you learn?";

        genderPanel.SetActive(false); // hide current panel
        subjectSelectionPanel.SetActive(true); // show subject screen

        //Enable the SubjectButtonAnimator script and play the animation
        subjectAnimator.enabled = true;
        subjectAnimator.PlayPopSequence();
    }
}









