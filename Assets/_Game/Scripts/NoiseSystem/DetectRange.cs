using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider))]
public class DetectRange : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Visual")]
    [SerializeField] private Color normalColor = new Color32(0x4E, 0xF6, 0x00, 125); // #4EF600
    [SerializeField] private Color alertColor = Color.red;

    [Header("Tween")]
    [SerializeField] private float expandDuration = 0.5f;
    [SerializeField] private float blinkInterval = 0.4f;

    private Tween _scaleTween;
    private Tween _blinkTween;

    private Vector3 _defaultScale;
    private bool _isAlert;

    private void Awake()
    {
        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();

        _defaultScale = Vector3.one;

        ResetState();
    }

    /* ======================= PUBLIC API ======================= */

    /// <summary>
    /// Show detect range at position (ignore Y) and expand to radius
    /// radius = 1 => scale = 2 (diameter)
    /// </summary>
    public void Play(Vector3 worldPosition, float radius)
    {
        // Set position (ignore Y, follow parent Y)
        transform.position = new Vector3(
            worldPosition.x,
            transform.parent ? transform.parent.position.y : transform.position.y,
            worldPosition.z
        );

        float targetScale = radius * 2f;

        _scaleTween = transform
            .DOScale(targetScale, expandDuration)
            .SetLink(gameObject)
            .SetEase(Ease.OutQuad);
    }

    private void OnDisable()
    {
        KillTweens();
        ResetState();
    }

    /* ======================= TRIGGER ======================= */

    private void OnTriggerEnter(Collider other)
    {
        if (_isAlert)
            return;

        if (other.CompareTag(GameConst.BossTag))
        {
            EnterAlertMode();
        }
    }

    /* ======================= INTERNAL ======================= */

    private void EnterAlertMode()
    {
        _isAlert = true;

        spriteRenderer.color = alertColor;

        _blinkTween = spriteRenderer
            .DOFade(0.2f, blinkInterval)
            .SetLink(gameObject)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    private void ResetState()
    {
        KillTweens();

        _isAlert = false;
        transform.localScale = _defaultScale;
        spriteRenderer.color = normalColor;
        spriteRenderer.enabled = true;
    }

    private void KillTweens()
    {
        _scaleTween?.Kill();
        _blinkTween?.Kill();
        _scaleTween = null;
        _blinkTween = null;
    }
}
