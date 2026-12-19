using UnityEngine;
using UnityEngine.EventSystems;

// Tombol layar Kiri/Kanan yang ditahan (untuk HP)
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool isLeft = true;

    public static bool LeftHeld { get; private set; }
    public static bool RightHeld { get; private set; }

    public void OnPointerDown(PointerEventData eventData) { Set(true); }
    public void OnPointerUp(PointerEventData eventData) { Set(false); }
    public void OnPointerExit(PointerEventData eventData) { Set(false); }
    public void OnPointerCancel(PointerEventData eventData) { Set(false); }
    void OnDisable() { Set(false); }

    void Set(bool held)
    {
        if (isLeft) LeftHeld = held;
        else RightHeld = held;
    }
}