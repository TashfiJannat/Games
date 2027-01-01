
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength = 10f;
    public LogicScript logic;
    public bool birdIsAlive = true;

    void Start()
    {
        if (myRigidbody == null)
            myRigidbody = GetComponent<Rigidbody2D>();

        if (logic == null)
        {
            GameObject logicObject =
                GameObject.FindGameObjectWithTag("Logic");

            if (logicObject != null)
                logic = logicObject.GetComponent<LogicScript>();
        }
    }

    void Update()
    {
        if (!birdIsAlive || myRigidbody == null)
            return;

        bool flap = false;

        // Keyboard input in Unity Editor.
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            flap = true;
        }

        // Mouse input in Unity Editor.
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            flap = true;
        }

        // Touch input on Android.
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            flap = true;
        }

        if (flap)
        {
            myRigidbody.linearVelocity =
                Vector2.up * flapStrength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!birdIsAlive)
            return;

        birdIsAlive = false;

        if (logic != null)
            logic.gameOver();
    }
}
