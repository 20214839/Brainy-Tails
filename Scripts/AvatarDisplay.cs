using UnityEngine;
using UnityEngine.UI;

public class AvatarDisplay : MonoBehaviour
{
    public Image avatarImage;
    public Sprite boyAvatar;
    public Sprite girlAvatar;

    void Start()
    {
        string savedGender = PlayerPrefs.GetString("Gender");

        if (savedGender == "Boy")
        {
            avatarImage.sprite = boyAvatar;
        }
        else if (savedGender == "Girl")
        {
            avatarImage.sprite = girlAvatar;
        }
        else
        {
            Debug.LogWarning("No gender saved in PlayerPrefs!");
        }
    }
}

