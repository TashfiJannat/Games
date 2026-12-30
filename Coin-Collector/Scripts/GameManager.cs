
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int totalCoins = 54;

    public TMP_Text scoreText;
    public TMP_Text messageText;
    public TMP_Text winText;
    public TMP_Text finalScoreText;

    public GameObject winPanel;
    public GameObject gameOverPanel;

    [Header("Game Over Audio")]
    public AudioClip gameOverSound;
    private AudioSource playerAudio;

    [Header("Pause Menu")]
    public GameObject pausePanel;

    [Header("Level Progression")]
    public float levelCompleteDelay = 3f;

    private bool isChangingScene = false;

    private bool hasWon = false;
    private bool hasGameOver = false;
    private bool hasReachedFinish = false;

    void Start()
    {
        Time.timeScale = 1f;
        isChangingScene = false;

        score = 0;
        UpdateScore();

        // Find Player AudioSource
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerAudio = player.GetComponent<AudioSource>();
        }

        if (messageText != null)
            messageText.text = "";

        if (winPanel != null)
            winPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void AddScore()
    {
        score++;
        UpdateScore();

        if (score >= totalCoins && messageText != null)
        {
            messageText.text =
                "All coins collected! Reach the finish!";
        }
    }

    private void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "X " + score.ToString();
        }
    }

    public void ShowWin()
    {
        Debug.Log("SHOW WIN FUNCTION STARTED!");

        if (hasWon)
            return;

        // Show Win Panel
        if (winPanel != null)
            winPanel.SetActive(true);

        // If player has not collected all coins
        if (score < totalCoins)
        {
            if (winText != null)
                winText.text = "COLLECT ALL COINS FIRST!";

            if (finalScoreText != null)
            {
                finalScoreText.gameObject.SetActive(true);
                finalScoreText.text =
                    score + " / " + totalCoins + " Coins Collected";
            }

            return;
        }

        // All coins collected
        hasWon = true;

        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.PauseMusic();
        }

        int currentLevel =
          SceneManager.GetActiveScene().buildIndex;

        bool isFinalLevel =
            SceneManager.GetActiveScene().name == "Level3";

        if (winText != null)
        {
            if (isFinalLevel)
                winText.text = "GAME COMPLETED!";
            else
                winText.text = "LEVEL " + currentLevel + " COMPLETED!";
        }

        if (finalScoreText != null)
        {
            finalScoreText.gameObject.SetActive(true);
            finalScoreText.text =
                score + " / " + totalCoins + " Coins Collected";
        }

        Time.timeScale = 0f;

        // No automatic level loading.
        // Player must click the Next Level button.
    }
    public void NextLevel()
    {
        if (score < totalCoins || !hasWon)
            return;

        if (isChangingScene)
            return;

        isChangingScene = true;
        Time.timeScale = 1f;

        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.RestartMusic();
        }

        int nextLevel =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (SceneManager.GetActiveScene().name == "Level3")
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene(nextLevel);
        }
    }
    public void CheckFinish()
    {
        Debug.Log("CHECK FINISH FUNCTION STARTED!");

        if (hasReachedFinish)
            return;

        hasReachedFinish = true;

        // Hide Game Over panel if necessary
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Debug.Log("Current Score: " + score);
        Debug.Log("Total Coins: " + totalCoins);

        ShowWin();
    }


    public void ShowGameOver()
    {
        // Don't show Game Over after reaching finish
        if (hasReachedFinish || hasWon)
            return;

        if (hasGameOver)
            return;

        hasGameOver = true;

        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.PauseMusic();
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (playerAudio != null && gameOverSound != null)
        {
            playerAudio.PlayOneShot(gameOverSound);
        }

        Time.timeScale = 0f;
    }

    // Pause Game
    public void PauseGame()
    {
        Debug.Log("PAUSE BUTTON CLICKED!");

        if (pausePanel == null)
        {
            Debug.LogError("Pause Panel is NOT assigned!");
            return;
        }

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        Debug.Log("GAME PAUSED!");
    }

    // Resume Game
    public void ResumeGame()
    {
        Debug.Log("RESUME BUTTON CLICKED!");

        if (pausePanel == null)
        {
            Debug.LogError("Pause Panel is NOT assigned!");
            return;
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        Debug.Log("GAME RESUMED!");
    }

    // Restart Game
    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.RestartMusic();
        }

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Restart Game after button sound
    public void RestartGameWithSound()
    {
        if (isChangingScene) return;

        isChangingScene = true;
        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        float delay = 0.2f;

        if (AudioManager.Instance != null)
        {
            delay = AudioManager.Instance.ButtonSoundDuration() + 0.1f;
        }

        yield return new WaitForSecondsRealtime(delay);

        RestartGame();
    }

    public void StopBackgroundMusic()
    {
        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.StopMusic();
        }
    }

    public void StartBackgroundMusicAgain()
    {
        if (BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.StartMusic();
        }
    }

    // Return to Main Menu
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // Return to Main Menu after button sound
    public void GoToMainMenuWithSound()
    {
        if (isChangingScene) return;

        isChangingScene = true;
        StartCoroutine(GoToMainMenuDelay());
    }

    private IEnumerator GoToMainMenuDelay()
    {
        float delay = 0.2f;

        if (AudioManager.Instance != null)
        {
            delay = AudioManager.Instance.ButtonSoundDuration() + 0.1f;
        }

        yield return new WaitForSecondsRealtime(delay);

        GoToMainMenu();
    }
}
