using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class NoiseManager : MonoBehaviour
{
    [Header("Detect Range Pool")]
    [SerializeField] private DetectRange detectRangePrefab;
    [SerializeField] private Transform detectRangeParent;
    [SerializeField] private int prewarm = 1;

    private ObjectPool<DetectRange> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<DetectRange>(
            detectRangePrefab,
            detectRangeParent,
            prewarm
        );
    }

    private void OnEnable()
    {
        BrainrotNoiseSystem.OnBrainrotPicked += OnNoise;
    }

    private void OnDisable()
    {
        BrainrotNoiseSystem.OnBrainrotPicked -= OnNoise;
    }

    /* ======================= EVENT ======================= */
    private void OnNoise(BrainrotPickNoise noise)
    {
        if (!noise.IsPlayer) return;

        var range = _pool.Get();
        range.Play(noise.Position, noise.Radius);

        ReturnAfterDelayAsync(range, 2f, this.GetCancellationTokenOnDestroy()).Forget();
    }

    /* ======================= POOL CALLBACK ======================= */
    private async UniTask ReturnAfterDelayAsync(
        DetectRange range,
        float delay,
        CancellationToken token)
    {
        await UniTask.Delay(
            TimeSpan.FromSeconds(delay),
            cancellationToken: token
        );

      _pool.Release(range);
    }

}
