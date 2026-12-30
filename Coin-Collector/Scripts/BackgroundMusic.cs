
using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic Instance;

    private AudioSource audioSource;
    private bool musicEnabled = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        // Always turn music ON when the game launches
        musicEnabled = true;

        PlayerPrefs.SetInt("MusicEnabled", 1);
        PlayerPrefs.Save();

        if (audioSource != null)
        {
            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.volume = 1f;

            audioSource.Play();

            Debug.Log("Background Music ON at game launch!");
        }
        else
        {
            Debug.LogError("AudioSource NOT FOUND!");
        }
    }

    // Turn music OFF
    public void StopMusic()
    {
        musicEnabled = false;

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        Debug.Log("Background music OFF!");
    }

    // Turn music ON
    public void StartMusic()
    {
        musicEnabled = true;

        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }

        Debug.Log("Background music ON!");
    }

    // Pause music temporarily
    public void PauseMusic()
    {
        if (musicEnabled && audioSource != null)
        {
            audioSource.Pause();
        }
    }

    // Resume music
    public void ResumeMusic()
    {
        if (musicEnabled && audioSource != null)
        {
            audioSource.UnPause();

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    // Restart music
    public void RestartMusic()
    {
        if (musicEnabled && audioSource != null)
        {
            audioSource.Stop();
            audioSource.time = 0f;
            audioSource.Play();

            Debug.Log("Background music restarted!");
        }
    }
}
