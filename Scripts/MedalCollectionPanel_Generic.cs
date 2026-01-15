using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MedalCollectionPanel_Generic : MonoBehaviour
{
    public Transform medalGridGroup; // Drag the Grid layout panel here
    public GameObject medalItemPrefab; // Your MedalItem prefab
    public string[] topicKeys = { "Counting", "Sizes and Comparison", "Alphabet and Phonics", "Plural Vs Singular" }; // Add more as needed

    void Start()
    {
        ShowEarnedMedals();
    }

    void ShowEarnedMedals()
    {
        foreach (Transform child in medalGridGroup)
        {
            Destroy(child.gameObject); // Clear old medals
        }

        foreach (string topic in topicKeys)
        {
            string key = "Medal_" + topic;
            if (PlayerPrefs.GetInt(key, 0) == 1)
            {
                GameObject medal = Instantiate(medalItemPrefab, medalGridGroup);
                TMP_Text text = medal.GetComponentInChildren<TMP_Text>();
                if (text != null)
                    text.text = topic + " Star";
            }
        }
    }
}
