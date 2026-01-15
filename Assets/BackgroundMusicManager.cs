using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{
    private static BackgroundMusicManager instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject); // Avoid duplicate music players
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep across scene loads
        }
    }

    public void StopMusic()
    {
        GetComponent<AudioSource>().Stop();
    }

    public void PlayMusic(AudioClip clip)
    {
        AudioSource audio = GetComponent<AudioSource>();
        audio.clip = clip;
        audio.Play();
    }
}

