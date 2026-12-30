
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType
    {
        Left,
        Right,
        Jump
    }

    public ButtonType buttonType;

    public PlayerMovementScript player;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) return;

        switch (buttonType)
        {
            case ButtonType.Left:
                player.MoveLeftDown();
                break;

            case ButtonType.Right:
                player.MoveRightDown();
                break;

            case ButtonType.Jump:
                player.MobileJumpDown();
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player == null) return;

        switch (buttonType)
        {
            case ButtonType.Left:
                player.MoveLeftUp();
                break;

            case ButtonType.Right:
                player.MoveRightUp();
                break;

            case ButtonType.Jump:
                player.MobileJumpUp();
                break;
        }
    }
}
