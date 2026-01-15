using UnityEngine;

public class GenderSelection : MonoBehaviour
{
    public void SelectGender(string gender)
    {
        PlayerPrefs.SetString("Gender", gender);
        PlayerPrefs.Save();
    }
}

