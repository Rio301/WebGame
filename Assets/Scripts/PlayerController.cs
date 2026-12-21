using UnityEngine;
using UnityEngine.InputSystem;

// Wadah penangkap: panah kiri/kanan, A/D, atau tombol layar
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public bool isMeteorBlocker;   // centang di Player 2
    public float minX = -8f;
    public float maxX = 8f;

    Rigidbody2D rb;
    float direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        float dir = 0f;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            // Player 1: A/D, Player 2: panah kiri/kanan
            bool left = isMeteorBlocker ? kb.leftArrowKey.isPressed : kb.aKey.isPressed;
            bool right = isMeteorBlocker ? kb.rightArrowKey.isPressed : kb.dKey.isPressed;

            if (left) dir -= 1f;
            if (right) dir += 1f;
        }

        if (HoldButton.IsHeld(isMeteorBlocker, true)) dir -= 1f;
        if (HoldButton.IsHeld(isMeteorBlocker, false)) dir += 1f;

        direction = Mathf.Clamp(dir, -1f, 1f);
    }

    void FixedUpdate()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsRunning) return;

        float minBound = Mathf.Min(minX, maxX);
        float maxBound = Mathf.Max(minX, maxX);

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x + direction * gm.playerSpeed * Time.fixedDeltaTime, minBound, maxBound);
        rb.MovePosition(pos);
    }
}