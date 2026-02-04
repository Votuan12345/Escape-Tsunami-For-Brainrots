using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

public class WaveSpawner : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private Transform waveStart;
    [SerializeField] private Transform waveEnd;

    [Header("Waves")]
    [SerializeField] private WaveConfig[] waveConfigs;

    [Header("Parent")]
    [SerializeField] private Transform waveParent;

    private List<ObjectPool<WaveEntity>> pools;
    private CancellationTokenSource cts;

    private void Awake()
    {
        pools = new List<ObjectPool<WaveEntity>>();

        foreach (var config in waveConfigs)
        {
            var pool = new ObjectPool<WaveEntity>(
                config.prefab,
                waveParent,
                prewarm: 3
            );

            pools.Add(pool);
        }
    }

    private void OnEnable()
    {
        cts = new CancellationTokenSource();
        SpawnLoop(cts.Token).Forget();
    }

    private void OnDisable()
    {
        cts.Cancel();
    }

    private async UniTaskVoid SpawnLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            int index = Random.Range(0, waveConfigs.Length);
            SpawnWave(index);

            await UniTask.Delay(
                Mathf.RoundToInt(waveConfigs[index].spawnInterval * 1000),
                cancellationToken: token);
        }
    }

    private void SpawnWave(int index)
    {
        var pool = pools[index];
        var config = waveConfigs[index];

        var wave = pool.Get();
        wave.Init(
            waveStart,
            waveEnd,
            config.speed,
            pool.Release
        );
    }
}