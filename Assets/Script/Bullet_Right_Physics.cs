// Bullet_Right_Physics.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet_Right_Physics : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // 혹시라도 회전 물리 영향 방지
        rb.freezeRotation = true;
    }

    void OnEnable()
    {
        // Z 한 번 고정
        var p = transform.position; p.z = 0f; transform.position = p;

        // **오른쪽(월드 +X)으로 직진**
        rb.linearVelocity = Vector2.right * speed;

        // 진짜로 속도가 들어갔는지 확인
        Debug.Log($"[Bullet_Right_Physics] vel={rb.linearVelocity}");
        Destroy(gameObject, lifeTime);
    }
}
