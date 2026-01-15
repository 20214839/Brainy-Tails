using UnityEngine;
using UnityEngine.UI;

public class SubjectPanelController : MonoBehaviour
{
    public Image avatarImage;
    public Sprite boyAvatar;
    public Sprite girlAvatar;

    void Start()
    {
        string selectedGender = PlayerPrefs.GetString("Gender", "Boy");

        if (selectedGender == "Boy")
        {
            avatarImage.sprite = boyAvatar;
        }
        else
        {
            avatarImage.sprite = girlAvatar;
        }
    }
}

