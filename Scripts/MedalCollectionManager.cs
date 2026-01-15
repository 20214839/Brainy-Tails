using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MedalCollectionManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject noMedalsText;
    public GameObject medalGridGroup;
    public GameObject medalPrefab; // Prefab with Image and TMPText
    public Button backButton;

    private string[] allMedalKeys = {
        "Medal_Counting",
        "Medal_AdditionAndSubtraction",
        "Medal_SizesAndComparison",
        "Medal_Shapes",
        "Medal_AlphabetAndPhonics",
        "Medal_WordAndOpposite",
        "Medal_RhymingWords",
        "Medal_PluralVsSingular",
        "Medal_TheHumanBody",
        "Medal_WeatherAndSeasons",
        "Medal_FruitsAndVegetables",
        "Medal_AnimalsAndTheirSounds",
        "Medal_NamingEmotions",
        "Medal_SafetyRules",
        "Medal_MannersAndKindness",
        "Medal_HealthyHabits"
    };

    void OnEnable()
    {
        Debug.Log("MedalCollectionManager enabled.");
        RefreshMedals();
    }

    void RefreshMedals()
    {
        Debug.Log("Refreshing medals...");

        // Safety checks
        if (medalGridGroup == null)
        {
            Debug.LogError("medalGridGroup is not assigned!");
            return;
        }

        if (medalPrefab == null)
        {
            Debug.LogError("medalPrefab is not assigned!");
            return;
        }

        // Clear old medals
        foreach (Transform child in medalGridGroup.transform)
        {
            Destroy(child.gameObject);
        }

        bool hasAnyMedals = false;

        // Loop through all saved medal keys
        foreach (string key in allMedalKeys)
        {
            int value = PlayerPrefs.GetInt(key, 0);
            Debug.Log("Checking key: " + key + " = " + value);

            if (value == 1)
            {
                hasAnyMedals = true;

                // Create a new medal UI element
                GameObject medal = Instantiate(medalPrefab, medalGridGroup.transform);

                // Format the display name
                string displayName = FormatMedalName(key);

                // Set the text
                TMP_Text text = medal.GetComponentInChildren<TMP_Text>();
                if (text != null)
                    text.text = displayName;
                else
                    Debug.LogWarning("TMP_Text not found in medal prefab!");
            }
        }

        // Toggle no medals text
        if (noMedalsText != null)
            noMedalsText.SetActive(!hasAnyMedals);
        else
            Debug.LogWarning("noMedalsText is not assigned!");

        // Toggle medal grid
        if (medalGridGroup != null)
            medalGridGroup.SetActive(hasAnyMedals);
    }

    string FormatMedalName(string key)
    {
        string name = key.Replace("Medal_", "")
                         .Replace("And", "&")
                         .Replace("Vs", "vs");

        // Capitalize words optional
        string[] words = name.Split('_');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
        }
        return string.Join(" ", words);
    }

    public void OnBackPressed()
    {
        gameObject.SetActive(false);
        Debug.Log("Medal collection panel closed.");
    }
}

