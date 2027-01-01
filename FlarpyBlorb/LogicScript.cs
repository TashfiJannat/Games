
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;

    private bool isGameOver = false;

    void Start()
    {
        // Hide Game Over screen at the beginning.
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }

        playerScore = 0;

        if (scoreText != null)
        {
            scoreText.text = playerScore.ToString();
        }

        Time.timeScale = 1f;
    }

    public void addScore(int scoreToAdd)
    {
        if (isGameOver)
            return;

        playerScore += scoreToAdd;

        if (scoreText != null)
        {
            scoreText.text = playerScore.ToString();
        }
    }


    public void restartGame()
    {
        Debug.Log("PLAY AGAIN BUTTON CLICKED!");

        // Resume normal gameplay.
        Time.timeScale = 1f;

        // Reload the current scene.
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void gameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }
        else
        {
            Debug.LogError(
                "Game Over Screen is not assigned in the Inspector!"
            );
        }
    }
}
