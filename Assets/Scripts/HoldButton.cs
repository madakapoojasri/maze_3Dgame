using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// An on-screen button that counts as "pressed" while a finger (or mouse) is held on it.
/// Used for the FRONT / BACK / LEFT / RIGHT mobile buttons.
/// </summary>
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public MoveDirection direction;
    public Image targetImage;
    public Color normalColor = new Color(0f, 0f, 0f, 0.45f);
    public Color pressedColor = new Color(0.2f, 0.6f, 1f, 0.85f);

    public void OnPointerDown(PointerEventData eventData) { Press(true); }
    public void OnPointerUp(PointerEventData eventData) { Press(false); }
    public void OnPointerExit(PointerEventData eventData) { Press(false); }

    void OnDisable() { Press(false); }

    void Press(bool pressed)
    {
        InputState.Set(direction, pressed);
        if (targetImage != null)
            targetImage.color = pressed ? pressedColor : normalColor;
    }
}
