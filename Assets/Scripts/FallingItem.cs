using UnityEngine;

// Dipasang di prefab Star dan Meteor
[RequireComponent(typeof(Rigidbody2D))]
public class FallingItem : MonoBehaviour
{
    public bool isMeteor;                       // centang di prefab Meteor
    [HideInInspector] public float fallSpeed = 3f;
    public float destroyBelowY = -6f;

    Rigidbody2D rb;
    bool caught;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
    }

    void FixedUpdate()
    {
        if (caught) return;

        GameManager gm = GameManager.Instance;
        bool running = gm != null && gm.IsRunning;
        rb.linearVelocity = running ? new Vector2(0f, -fallSpeed) : Vector2.zero;
    }

    void Update()
    {
        if (transform.position.y < destroyBelowY)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (caught) return;
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            caught = true;
            GameManager.Instance.Catch(this);
        }
    }
}