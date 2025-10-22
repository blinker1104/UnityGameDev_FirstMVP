using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FollowerOrbit : MonoBehaviour
{
    [Header("Target")]
    public Transform target;              // 플레이어

    [Header("Ellipse Orbit")]
    public float radiusX = 1.0f;          // 가로 반경
    public float radiusY = 0.6f;          // 세로 반경
    public float angularSpeed = 120f;     // 초당 회전 속도(도)

    [Header("Depth / Sorting")]
    public bool useSortingOrder = true;   // 정렬순서로 앞/뒤 표현
    public int orderBase = 0;             // 기준 정렬값(플레이어보다 앞/뒤 튜닝)
    public int orderFactor = 100;         // y → sortingOrder 스케일
    public bool alsoUseZDepth = false;    // z를 살짝 조정(필요 시)

    private float angle;
    private SpriteRenderer sr;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void LateUpdate()
    {
        if (!target) return;

        // 각도 증가
        angle += angularSpeed * Time.deltaTime;
        float rad = angle * Mathf.Deg2Rad;

        // 타원 좌표
        float x = Mathf.Cos(rad) * radiusX;
        float y = Mathf.Sin(rad) * radiusY;

        // 위치 적용 (타겟 기준 오프셋)
        Vector3 p = target.position + new Vector3(x, y, 0f);

        // 앞/뒤 연출 1: sorting order로 제어(권장, Orthographic에서 확실)
        if (useSortingOrder)
        {
            // y가 낮을수록(아래쪽) 앞으로 보이게 → sortingOrder 더 큼
            // 플레이어 SpriteRenderer의 sortingOrder 기준에 맞춰 orderBase 조정
            sr.sortingOrder = orderBase + (int)(-p.y * orderFactor);
        }

        // 앞/뒤 연출 2: z를 살짝 변화(선택)
        if (alsoUseZDepth)
        {
            // y<0(아래쪽)일 때 화면 앞으로, y>0(위쪽)일 때 뒤로
            float depth = Mathf.Lerp(-0.1f, 0.1f, (y + radiusY) / (2f * radiusY));
            p.z = depth;
        }

        transform.position = p;

        // 옵션: 중심을 바라보게(타원의 접선 방향 느낌 주고 싶으면 주석 해제)
        // transform.up = (transform.position - target.position).normalized;
    }
}
