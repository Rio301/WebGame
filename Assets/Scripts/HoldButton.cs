using UnityEngine;
using UnityEngine.EventSystems;

// Tombol layar Kiri/Kanan yang ditahan (untuk HP)
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool isLeft = true;
    public bool forMeteorBlocker;   // centang di tombol milik Player 2

    static readonly bool[,] held = new bool[2, 2];   // [pemain, arah]

    public static bool IsHeld(bool blocker, bool left) => held[blocker ? 1 : 0, left ? 0 : 1];

    public void OnPointerDown(PointerEventData eventData) { Set(true); }
    public void OnPointerUp(PointerEventData eventData) { Set(false); }
    public void OnPointerExit(PointerEventData eventData) { Set(false); }
    public void OnPointerCancel(PointerEventData eventData) { Set(false); }
    void OnDisable() { Set(false); }

    void Set(bool value)
    {
        held[forMeteorBlocker ? 1 : 0, isLeft ? 0 : 1] = value;
    }
}