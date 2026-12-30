using UnityEngine;

public class PlayerFallScript : MonoBehaviour
{
    public GameManager gameManager;

    public float fallLimit = -15f;

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            gameManager.ShowGameOver();

            enabled = false;
        }
    }
}