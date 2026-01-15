using UnityEngine;
using UnityEngine.UI;

public class AvatarManager : MonoBehaviour
{
    public GameObject boyAvatar;
    public GameObject girlAvatar;
    public bool showAvatar = true; // Toggle to control when avatar should appear

    void Start()
    {
        // Hide both avatars by default
        boyAvatar.SetActive(false);
        girlAvatar.SetActive(false);

        // Only run avatar display logic if showAvatar is true
        if (!showAvatar)
        {
            return;
        }

        // Get saved gender
        string gender = PlayerPrefs.GetString("Gender", "");

        // Show based on gender
        if (gender == "Boy")
        {
            boyAvatar.SetActive(true);
        }
        else if (gender == "Girl")
        {
            girlAvatar.SetActive(true);
        }
    }
}

