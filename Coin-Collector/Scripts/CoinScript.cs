
using UnityEngine;

public class CoinScript : MonoBehaviour
{
    public GameManager gameManager;
    public AudioSource coinSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (coinSound != null && coinSound.clip != null)
            {
                coinSound.PlayOneShot(coinSound.clip);
            }

            gameManager.AddScore();

            Destroy(gameObject);
        }
    }
}
