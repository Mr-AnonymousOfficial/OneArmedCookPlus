using UnityEngine;

public class OneHandedInput : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Single‑axis vertical input (W/S or Up/Down arrows)
        float v = Input.GetAxis("Vertical"); // uses Unity default "Vertical" mapping
        Vector2 movement = new Vector2(0, v) * moveSpeed;
        rb.velocity = new Vector2(0, movement.y);
    }
}
