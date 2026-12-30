
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuScript : MonoBehaviour
{
    public GameObject settingsPanel;

    private bool isChangingScene = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        // Restart background music when Main Menu opens
        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.RestartMusic();
        }
    }

    // Play Game
    public void PlayGame()
    {
        if (isChangingScene) return;

        isChangingScene = true;
        StartCoroutine(PlayGameAfterSound());
    }

    private IEnumerator PlayGameAfterSound()
    {
        yield return new WaitForSecondsRealtime(GetButtonSoundDelay());

        SceneManager.LoadScene("Level1");
    }

    // Open Settings
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    // Close Settings
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // Stop Background Music
    public void StopMusic()
    {
        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.StopMusic();
        }
    }

    // Start Background Music
    public void StartMusic()
    {
        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.StartMusic();
        }
    }

    // Exit Game
    public void ExitGame()
    {
        if (isChangingScene) return;

        isChangingScene = true;
        StartCoroutine(ExitAfterSound());
    }

    private IEnumerator ExitAfterSound()
    {
        yield return new WaitForSecondsRealtime(GetButtonSoundDelay());

        Application.Quit();
    }

    // Return to Main Menu
    public void GoToMainMenu()
    {
        if (isChangingScene) return;

        isChangingScene = true;
        StartCoroutine(MainMenuAfterSound());
    }

    private IEnumerator MainMenuAfterSound()
    {
        yield return new WaitForSecondsRealtime(GetButtonSoundDelay());

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // Get button sound duration
    private float GetButtonSoundDelay()
    {
        if (AudioManager.Instance != null)
        {
            return AudioManager.Instance.ButtonSoundDuration() + 0.1f;
        }

        return 0.2f;
    }
}
