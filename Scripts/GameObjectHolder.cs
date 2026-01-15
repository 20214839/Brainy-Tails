using UnityEngine;

public class GameObjectHolder : MonoBehaviour
{
    public GameObject targetPanel;

    public void SetTargetPanel(GameObject panel)
    {
        targetPanel = panel;
    }

    public void ShowPreviousPanel()
    {
        if (targetPanel != null)
        {
            targetPanel.SetActive(true);
        }
    }
}
