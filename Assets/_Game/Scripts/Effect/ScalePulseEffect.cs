using DG.Tweening;
using UnityEngine;

public class ScalePulseLoopEffect : MonoBehaviour
{
    [Header("Scale Settings")]
    [SerializeField] private float scaleUpMultiplier = 1.1f;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private Ease ease = Ease.InOutSine;

    private Vector3 _originalScale;
    private Tween _tween;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        Play();
    }

    private void OnDisable()
    {
        StopAndReset();
    }

    private void Play()
    {
        StopAndReset();

        Vector3 targetScale = _originalScale * scaleUpMultiplier;

        _tween = transform
            .DOScale(targetScale, duration)
            .SetEase(ease)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void StopAndReset()
    {
        if (_tween != null && _tween.IsActive())
            _tween.Kill();

        transform.localScale = _originalScale;
    }
}
