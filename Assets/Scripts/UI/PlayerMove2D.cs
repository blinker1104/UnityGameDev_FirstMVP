using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    Rigidbody2D rb;
    Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 키보드 입력 받기 (WASD)
        input.x = Input.GetAxisRaw("Horizontal"); // A,D 또는 ←, →
        input.y = Input.GetAxisRaw("Vertical");   // W,S 또는 ↑, ↓
        input = input.normalized;
    }

    void FixedUpdate()
    {
        // Rigidbody2D로 물리 이동
        rb.linearVelocity = input * moveSpeed;
    }
}
