using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BoxHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    float currentHealth;
    bool firstHitShown;

    [Header("UI (World-Space)")]
    public Canvas worldSpaceCanvas;   // 상단에 띄울 World Space Canvas
    public Slider healthSlider;       // Canvas 안의 Slider
    public Vector3 healthBarOffset = new Vector3(0, 1.2f, 0);

    [Header("Target Indicator (첫 피격 후 비활성화)")]
    public GameObject targetIndicator;  // 조준점/하이라이트 등

    [Header("Death Effect (선택)")]
    public ParticleSystem deathEffectPrefab; // 있으면 재생
    public float shrinkDuration = 0.35f;     // 기본 축소 이펙트 시간

    Transform cam;

    void Awake()
    {
        currentHealth = maxHealth;

        if (worldSpaceCanvas != null)
        {
            worldSpaceCanvas.enabled = false; // 처음엔 숨김
        }
        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
        if (Camera.main != null) cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        // 체력바가 카메라를 바라보도록(빌보딩) + 상단 위치 보정
        if (worldSpaceCanvas != null && worldSpaceCanvas.enabled)
        {
            worldSpaceCanvas.transform.position = transform.position + healthBarOffset;
            if (cam != null)
            {
                worldSpaceCanvas.transform.rotation = Quaternion.LookRotation(
                    worldSpaceCanvas.transform.position - cam.position
                );
            }
        }
    }

    public void TakeDamage(float dmg)
    {
        if (currentHealth <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - dmg);

        // 첫 피격 시: 체력바 표시 + 타겟표식 숨김
        if (!firstHitShown)
        {
            firstHitShown = true;
            if (worldSpaceCanvas != null) worldSpaceCanvas.enabled = true;
            if (targetIndicator != null)  targetIndicator.SetActive(false);
        }

        if (healthSlider != null) healthSlider.value = currentHealth;

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // 선택 1: 파티클 프리팹이 있으면 재생
        if (deathEffectPrefab != null)
        {
            ParticleSystem ps = Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            ps.Play();
        }

        // 선택 2: 기본 축소/페이드 이펙트 (프리팹 없을 때)
        StartCoroutine(ShrinkAndDestroy());
    }

    IEnumerator ShrinkAndDestroy()
    {
        float t = 0f;
        Vector3 startScale = transform.localScale;

        // 가능하면 머티리얼 컬러 페이드 (없으면 그냥 축소만)
        Renderer rend = GetComponentInChildren<Renderer>();
        Color startColor = Color.white;
        bool canFade = false;
        if (rend != null && rend.material.HasProperty("_Color"))
        {
            startColor = rend.material.color;
            canFade = true;
        }

        while (t < shrinkDuration)
        {
            t += Time.deltaTime;
            float k = t / shrinkDuration;

            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, k);

            if (canFade)
            {
                Color c = startColor;
                c.a = Mathf.Lerp(1f, 0f, k);
                rend.material.color = c;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
