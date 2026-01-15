using UnityEngine;

public class RewardPanelOpener : MonoBehaviour
{
    public GameObject medalCollectionPanel;

    public void ShowMedalCollectionPanel()
    {
        Debug.Log("Showing medal collection panel...");
        medalCollectionPanel.SetActive(true);
    }
}

