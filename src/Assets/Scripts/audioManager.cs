using UnityEngine;

public class audioManager : MonoBehaviour
{
    [Header("- - - - - - Audio Source - - - - - -")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("- - - - - - Audio Clip - - - - - -")]
    public AudioClip buttonSound;

    public void playSFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
