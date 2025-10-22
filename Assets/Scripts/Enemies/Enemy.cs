using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("HP Bar (SpriteRenderer 2개)")]
    public Transform hpBarBG;
    public Transform hpBarFill;
    public float hpBarWidth = 2.0f;
    public float hpBarHeight = 0.30f;
    public float hpBarYOffset = 1.2f;
    public string hpBarSortingLayer = "Default";
    public int bgOrderInLayer = 10;
    public int fillOrderInLayer = 11;

     
    [Tooltip("한 번이라도 보이면 이후로는 계속 보이게 할지")]
    public bool revealPermanentlyOnceSeen = true;

    // 👇 추가: 래치(영구 표시) 플래그
    bool _stickyVisible = false;


    [Header("HP Bar Visibility Conditions")]
    [Tooltip("피격 시 이 시간 동안 HP바 표시")]
    public float revealOnDamageSeconds = 1.5f;

    [Tooltip("플레이어가 이 반경 안에 들어오면 표시")]
    public float proximityRadius = 5.0f;

    [Tooltip("플레이어 탐지 레이어(예: Player)")]
    public LayerMask playerLayer;

    // 내부 상태
    SpriteRenderer _srBG, _srFill;
    float _visibleUntil = -999f;   // 이 시간까지는 강제 표시
    bool _forcedVisible = false;   // AutoShooter 하이라이트 등으로 유지
    Sprite _unitSprite;

    void Awake()
    {
        if (maxHealth <= 0) maxHealth = 100;
        currentHealth = maxHealth;

        EnsureHpBarObjects();
        CacheBarInitials();
        UpdateHpBar(true);

        // 시작 시엔 가려두자
        SetHpBarEnabled(false);
    }
     
    void Update()
    {
        bool visible = _forcedVisible;

        // 피격으로 인한 타이머
        if (Time.time < _visibleUntil) visible = true;

        // 근접 체크
        bool isPlayerNear = false;
        if (proximityRadius > 0f && playerLayer.value != 0)
        {
            isPlayerNear = Physics2D.OverlapCircle(transform.position, proximityRadius, playerLayer);
            if (isPlayerNear && revealPermanentlyOnceSeen)
            {
                _stickyVisible = true;          // 👈 한 번 근접하면 래치 ON
            }
        }

        // 피격 시에도 래치 ON 하고 싶다면 (원한다면 유지)
        // -> TakeDamage() 안에 _stickyVisible = true; 이미 넣을 예정

        // 👇 래치 반영
        if (_stickyVisible) visible = true;

        // 근접만으로 순간 표시도 원하면(래치 OFF 구성에서도):
        if (!visible && isPlayerNear) visible = true;

        SetHpBarEnabled(visible);
    }

    public void TakeDamage(int amount, Vector3 hitPoint)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHpBar(false);

        // 피격 시 잠시 표시
        RevealHpFor(revealOnDamageSeconds);

        // 👇 피격 한 번이라도 받았으면 영구 표시
        if (revealPermanentlyOnceSeen)
            _stickyVisible = true;

        if (currentHealth <= 0)
            Die();
    }

    // 필요 시 외부에서 강제로 래치 걸고 싶을 때 호출 용
    public void RevealPermanently()
    {
        _stickyVisible = true;
        SetHpBarEnabled(true);
    }

    public void RevealHpFor(float seconds)
    {
        if (seconds <= 0f) return;
        float until = Time.time + seconds;
        if (until > _visibleUntil) _visibleUntil = until;
    }


    public void SetForcedHpVisible(bool on)
    {
        _forcedVisible = on;
        if (on) SetHpBarEnabled(true); // 강제 표시 중이면 즉시 켜기
        // off로 바꿔도 _stickyVisible이 true면 계속 보임
    }


    void Die()
    {
        Destroy(gameObject);
    }

    // ===== HP바 생성/배치/업데이트 =====

    void EnsureHpBarObjects()
    {
        if (_unitSprite == null)
        {
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            _unitSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
        }

        // BG
        if (!hpBarBG)
        {
            var goBG = new GameObject("HPBarBG");
            goBG.transform.SetParent(transform, false);
            hpBarBG = goBG.transform;
        }
        _srBG = hpBarBG.GetComponent<SpriteRenderer>();
        if (!_srBG) _srBG = hpBarBG.gameObject.AddComponent<SpriteRenderer>();
        if (!_srBG.sprite) _srBG.sprite = _unitSprite;
        _srBG.color = new Color(0f, 0f, 0f, 0.85f);
        _srBG.sortingLayerName = hpBarSortingLayer;
        _srBG.sortingOrder = bgOrderInLayer;

        // Fill
        if (!hpBarFill)
        {
            var goFill = new GameObject("HPBarFill");
            goFill.transform.SetParent(transform, false);
            hpBarFill = goFill.transform;
        }
        _srFill = hpBarFill.GetComponent<SpriteRenderer>();
        if (!_srFill) _srFill = hpBarFill.gameObject.AddComponent<SpriteRenderer>();
        if (!_srFill.sprite) _srFill.sprite = _unitSprite;
        _srFill.color = new Color(0.2f, 0.95f, 0.2f, 1f);
        _srFill.sortingLayerName = hpBarSortingLayer;
        _srFill.sortingOrder = fillOrderInLayer;
    }

    void CacheBarInitials()
    {
        if (hpBarBG)
        {
            hpBarBG.localPosition = new Vector3(0f, hpBarYOffset, 0f);
            hpBarBG.localScale = new Vector3(hpBarWidth, hpBarHeight, 1f);
        }
        if (hpBarFill)
        {
            hpBarFill.localPosition = new Vector3(-hpBarWidth * 0.5f, hpBarYOffset, 0f);
            hpBarFill.localScale = new Vector3(hpBarWidth, hpBarHeight, 1f);
        }
    }

    void UpdateHpBar(bool forceReset)
    {
        if (forceReset) CacheBarInitials();

        float ratio = Mathf.Clamp01((float)currentHealth / maxHealth);
        if (hpBarFill)
        {
            float newW = hpBarWidth * ratio;
            hpBarFill.localScale = new Vector3(newW, hpBarHeight, 1f);
            hpBarFill.localPosition = new Vector3(-hpBarWidth * 0.5f + newW * 0.5f, hpBarYOffset, 0f);
        }
    }

    void SetHpBarEnabled(bool on)
    {
        if (_srBG) _srBG.enabled = on;
        if (_srFill) _srFill.enabled = on;
    }

    // 씬에서 반경 가시화 (디버그용)
    void OnDrawGizmosSelected()
    {
        if (proximityRadius > 0f)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, proximityRadius);
        }
    }
}
