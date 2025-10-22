using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 2.5f;
    public int damage = 10;
    [HideInInspector] public LayerMask targetLayer;

    [Range(0f, 20f)] public float homingStrength = 0f;
    public Transform target;

    private Rigidbody2D rb;
    private float t;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // (선택) 회전은 코드가 제어하니 물리 회전 고정
        // rb.freezeRotation = true;
    }

    void OnEnable()
    {
        t = 0f;
        var p = transform.position; p.z = 0f; transform.position = p;

        // 초기 속도 (로컬 +X)
        rb.linearVelocity = (Vector2)transform.right * speed;
    }

    void FixedUpdate()
    {
        if (target && homingStrength > 0f)
        {
            Vector2 desiredDir = ((Vector2)target.position - rb.position).normalized;
            Vector2 desiredVel = desiredDir * speed;
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, desiredVel, homingStrength * Time.fixedDeltaTime);

            if (rb.linearVelocity.sqrMagnitude > 0.001f)
            {
                float ang = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, ang);
            }
        }
        else
        {
            // 직진 유지
            if (rb.linearVelocity.sqrMagnitude > 0.001f)
                rb.linearVelocity = rb.linearVelocity.normalized * speed;
            else
                rb.linearVelocity = (Vector2)transform.right * speed;
        }
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t > lifeTime) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1) 레이어 필터(비대상은 무시)
        if (((1 << other.gameObject.layer) & targetLayer.value) == 0) return;

        // 2) Enemy 컴포넌트 찾기 (Collider가 자식일 수도 있으니 Parent도 확인)
        Enemy enemy = other.GetComponent<Enemy>();
        if (!enemy) enemy = other.GetComponentInParent<Enemy>();
        if (!enemy) return;

        // 3) 데미지 적용
        enemy.TakeDamage(damage, transform.position);

        // 4) 총알 제거
        Destroy(gameObject);
    }
}
