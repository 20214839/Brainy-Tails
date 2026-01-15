using UnityEngine;

public class ComingSoonManager : MonoBehaviour
{
    public GameObject comingSoonPanel;

    public void ShowComingSoon()
    {
        comingSoonPanel.SetActive(true);
    }
}
