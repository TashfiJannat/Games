
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource audioSource;
    public AudioClip buttonClickSound;

    private void Awake()
    {
        Instance = this;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlayButtonSound()
    {
        Debug.Log("BUTTON SOUND FUNCTION CALLED!");

        if (audioSource != null && buttonClickSound != null)
        {
            audioSource.PlayOneShot(buttonClickSound);
            Debug.Log("BUTTON SOUND PLAYING!");
        }
        else
        {
            Debug.LogError("AudioSource or Button Sound is missing!");
        }
    }

    public float ButtonSoundDuration()
    {
        if (buttonClickSound != null)
        {
            return buttonClickSound.length;
        }

        return 0.2f;
    }
}
