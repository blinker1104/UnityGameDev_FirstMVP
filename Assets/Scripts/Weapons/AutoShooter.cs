using UnityEngine;
using System.Linq;

public class AutoShooter : MonoBehaviour
{
    [Header("References")]
    [Tooltip("총알이 나갈 기준 Transform. 비워두면 이 컴포넌트의 Transform을 사용")]
    public Transform firePoint;
    [Tooltip("Project(Assets) 창의 파란 프리팹을 넣으세요! (Hierarchy 오브젝트 X)")]
    public GameObject bulletPrefab;

    [Header("Targeting")]
    [Tooltip("타겟 탐지 반경")]
    public float range = 8f;
    [Tooltip("탐지할 레이어(예: Target)")]
    public LayerMask targetLayer = ~0;
    [Tooltip("발사 전에 총구를 타겟 방향으로 회전할지")]
    public bool rotateToTarget = true;

    [Header("Fire")]
    [Tooltip("초당 발사 수(예: 2면 1초에 2발)")]
    public float fireRate = 2f;

    [Header("Visuals")]
    [Tooltip("탄환 색상 풀(비워두면 프리팹 기본색 사용)")]
    public Color[] bulletColors;
    [Tooltip("탄환 SpriteRenderer의 Order in Layer(앞뒤 순서)")]
    public int bulletSortingOrder = 10;

    [Header("Target Highlighting")]
    [Tooltip("가장 가까운 타겟을 하이라이트할지")]
    public bool highlightNearestTarget = true;
    [Tooltip("하이라이트 색상")]
    public Color highlightColor = Color.yellow;
    [Tooltip("글로우 효과 강도 (0=색상만, 1=글로우)")]
    [Range(0f, 1f)]
    public float glowIntensity = 0.5f;

    [Header("Bullet Homing")]
    [Tooltip("총알이 타겟을 따라가는 강도 (0=직진, 높을수록 강한 호밍)")]
    [Range(0f, 20f)]
    public float bulletHomingStrength = 5f;

    float timer;
    Transform currentTarget;
    Color originalTargetColor;
    SpriteRenderer targetRenderer;

    void Awake()
    {
        if (firePoint == null) firePoint = transform;
    }

    void Update()
    {
        // 타겟 하이라이트 업데이트
        UpdateTargetHighlighting();

        timer += Time.deltaTime;
        if (timer < 1f / Mathf.Max(0.0001f, fireRate)) return;

        // 주변 타겟 탐지
        Transform target = FindNearestTarget();
        if (target == null) return; // 타겟 없으면 발사 X

        // 총구 회전
        if (rotateToTarget && firePoint != null)
        {
            Vector2 dir = (target.position - firePoint.position).normalized;
            float z = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            firePoint.rotation = Quaternion.Euler(0, 0, z);
        }

        Shoot();
        timer = 0f;
    }

    Transform FindNearestTarget()
    {
        if (firePoint == null) return null;

        var hits = Physics2D.OverlapCircleAll(firePoint.position, range, targetLayer);
        if (hits == null || hits.Length == 0) return null;

        var nearest = hits
            .OrderBy(h => (h.transform.position - firePoint.position).sqrMagnitude)
            .First();

        return nearest != null ? nearest.transform : null;
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        // z=0에서 스폰(앞/뒤 z연출의 영향 제거)
        Vector3 pos = firePoint.position;
        pos.z = 0f;

        var go = Instantiate(bulletPrefab, pos, firePoint.rotation);
        if (go == null) return;

        // 타겟 레이어 전달
        var b = go.GetComponent<Bullet>();
        if (b != null) 
        {
            b.targetLayer = targetLayer;
            // 현재 하이라이트된 타겟을 총알에 전달 (호밍용)
            b.target = currentTarget;
            // 호밍 강도 설정
            b.homingStrength = bulletHomingStrength;
        }

        // 시각 보정: 색/알파/정렬 순서
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            // 정렬 순서(앞에 보이게)
            sr.sortingOrder = bulletSortingOrder;

            // 색상 지정
            if (bulletColors != null && bulletColors.Length > 0)
            {
                var c = bulletColors[Random.Range(0, bulletColors.Length)];
                c.a = 1f;            // 알파 항상 1로 강제
                sr.color = c;
            }
            else
            {
                // 혹시 프리팹 기본색의 알파가 0이라면 보정
                var c = sr.color; c.a = 1f; sr.color = c;
            }
        }
    }

    void UpdateTargetHighlighting()
    {
        if (!highlightNearestTarget) return;

        // 현재 가장 가까운 타겟 찾기
        Transform nearestTarget = FindNearestTarget();

        // 이전 타겟이 있고 새로운 타겟과 다르면 원래 색상으로 복원
        if (currentTarget != null && currentTarget != nearestTarget)
        {
            RestoreTargetColor();
        }

        // 새로운 타겟이 있으면 하이라이트
        if (nearestTarget != null && nearestTarget != currentTarget)
        {
            HighlightTarget(nearestTarget);
        }

        currentTarget = nearestTarget;
    }

    void HighlightTarget(Transform target)
    {
        targetRenderer = target.GetComponent<SpriteRenderer>();
        if (targetRenderer == null) return;

        // 원래 색상 저장
        originalTargetColor = targetRenderer.color;

        // 하이라이트 색상 적용
        Color highlight = Color.Lerp(highlightColor, Color.white, glowIntensity);
        targetRenderer.color = highlight;

        // 글로우 효과 (Material이 있으면)
        if (glowIntensity > 0f)
        {
            // 간단한 글로우 효과: 색상을 밝게 하고 약간 확대
            targetRenderer.color = Color.Lerp(highlight, Color.white, glowIntensity * 0.5f);
        }
    }

    void RestoreTargetColor()
    {
        if (targetRenderer != null)
        {
            targetRenderer.color = originalTargetColor;
            targetRenderer = null;
        }
    }

    void OnDisable()
    {
        // 컴포넌트가 비활성화될 때 원래 색상 복원
        RestoreTargetColor();
    }

    void OnDrawGizmosSelected()
    {
        if (firePoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(firePoint.position, range);
    }
}
