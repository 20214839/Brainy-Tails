using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ClickableImage : MonoBehaviour
{
    public AudioClip voiceClip;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(PlaySound);
    }

    void PlaySound()
    {
        AudioSource.PlayClipAtPoint(voiceClip, Camera.main.transform.position);
    }
}
