
using UnityEngine;

public class FinishScript : MonoBehaviour
{
    public GameManager gameManager;
    public AudioClip finishSound;

    private bool finishTriggered = false;

    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }

        if (gameManager == null)
        {
            Debug.LogError("GameManager NOT FOUND!");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        bool isPlayer =
            other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player");

        if (!isPlayer || finishTriggered)
            return;

        if (gameManager == null)
        {
            Debug.LogError("GameManager is NULL!");
            return;
        }

        finishTriggered = true;

        Debug.Log("PLAYER REACHED FINISH!");

        // Check coins and show win panel
        gameManager.CheckFinish();

        // Play finish sound only if all coins are collected
        if (finishSound != null)
        {
            AudioSource audioSource =
                other.GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource =
                    other.transform.root.GetComponent<AudioSource>();
            }

            if (audioSource != null)
            {
                audioSource.PlayOneShot(finishSound);
            }
        }

        Debug.Log("CheckFinish call completed!");
    }
}
