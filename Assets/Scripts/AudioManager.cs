using JetBrains.Annotations;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    public AudioClip fruitCollect;
    public AudioClip powerCollect;
    public AudioClip mainMusic;

    void Start()
    {
        // Start looping music
        if (mainMusic != null)
        {
            musicSource.clip = mainMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
