using UnityEngine;
using DG.Tweening;

public class UIFloatLoop : MonoBehaviour
{
    [Header("Float Settings")]
    [SerializeField] private float moveDistance = 10f;
    [SerializeField] private float duration = 1f;     
    [SerializeField] private Ease easeType = Ease.InOutSine;

    private Tween floatTween;
    private Vector3 startPos;

    private void OnEnable()
    {
        startPos = transform.localPosition;

        floatTween = transform.DOLocalMoveY(startPos.y + moveDistance, duration)
            .SetEase(easeType)
            .SetUpdate(true)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDisable()
    {
        floatTween?.Kill();
        transform.localPosition = startPos;
    }
}
