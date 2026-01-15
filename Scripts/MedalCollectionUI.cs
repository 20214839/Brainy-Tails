using UnityEngine;

public class MedalCollectionUI : MonoBehaviour
{
    public GameObject subjectSelectionPanel;
    public GameObject medalCollectionPanel;
    public GameObject characterGuideGroup; // Add this reference too

    public void OpenMedalCollection()
    {
        if (subjectSelectionPanel != null)
            subjectSelectionPanel.SetActive(false);

        if (characterGuideGroup != null)
            characterGuideGroup.SetActive(false); //  Hide character guide group

        if (medalCollectionPanel != null)
            medalCollectionPanel.SetActive(true);
    }

    public void BackToSubjectSelection()
    {
        if (medalCollectionPanel != null)
            medalCollectionPanel.SetActive(false);

        if (subjectSelectionPanel != null)
            subjectSelectionPanel.SetActive(true);

        if (characterGuideGroup != null)
            characterGuideGroup.SetActive(true); //  Re-show character guide group
    }
}


