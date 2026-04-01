using UnityEngine;

public class PlayerMouseMove : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // cek klik kanan (mouse button 1)
        if (Input.GetMouseButton(0))
        {
            // ambil posisi mouse di world
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;

            // arah ke mouse
            Vector2 direction = (mousePos - transform.position).normalized;

            // gerakin player
            rb.linearVelocity = direction * speed;
        }
        else
        {
            // kalau ga ditekan → berhenti
            rb.linearVelocity = Vector2.zero;
        }
    }
}