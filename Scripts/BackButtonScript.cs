using UnityEngine;

public class BackButtonScript : MonoBehaviour
{
    public GameObject comingSoonPanel;
    public GameObjectHolder previousPanelHolder;

    public void OnBackButtonClicked()
    {
        // Hide Coming Soon panel
        comingSoonPanel.SetActive(false);

        // Show the correct subject panel
        if (previousPanelHolder != null && previousPanelHolder.targetPanel != null)
        {
            previousPanelHolder.targetPanel.SetActive(true);
        }
    }
}
