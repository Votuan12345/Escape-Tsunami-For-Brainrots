using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using Random = UnityEngine.Random;

public class WaveSpawner : MonoBehaviour
{
    [Header("Path")] [SerializeField] private Transform waveStart;
    [SerializeField] private Transform waveEnd;
    [SerializeField] private WaveEntity prefab;
    
    [Header("Waves")] [SerializeField] private WaveConfig[] waveConfigs;
    
    [Header("Parent")] [SerializeField] private Transform waveParent;

    [Header("Random spawnInterval")]
    [SerializeField] private float waveMinInterval = 5f;
    [SerializeField] private float waveMaxInterval = 20f;
    
    [Header("Wave Audio")] [SerializeField]
    private Transform player;

    [SerializeField] private float waveSoundDistance = 100f;
    [SerializeField] private float checkInterval = 0.15f;

    private readonly List<WaveEntity> activeWaves = new();
    private bool isWaveSoundPlaying;
    private float _timer;

    private ObjectPool<WaveEntity> pool;
    private CancellationTokenSource cts;

    private void Awake()
    {
        pool = new ObjectPool<WaveEntity>(prefab, waveParent, 3);
    }

    private void OnEnable()
    {
        cts = new CancellationTokenSource();
        SpawnLoop(cts.Token).Forget();
    }

    private void OnDisable()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;
    }

    private void Update()
    {
        if (isWaveSoundPlaying) return;

        if (_timer < checkInterval) _timer += Time.deltaTime;
        else
        {
            _timer = 0;
            CheckWaveNearPlayer();
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void CheckWaveNearPlayer()
    {
        if (isWaveSoundPlaying) return;
        if (!AudioManager.Instance.IsSoundOn)
            return;
        
        bool hasWaveNear = false;

        foreach (var wave in activeWaves)
        {
            if (!wave) continue;
            
            float distSqr = (wave.transform.position - player.position).sqrMagnitude;

            if (distSqr <= waveSoundDistance * waveSoundDistance)
            {
                hasWaveNear = true;
                break;
            }
        }

        if (hasWaveNear && !isWaveSoundPlaying)
        {
            PlayWaveSound().Forget();
        }
    }


    public void RegisterWave(WaveEntity wave)
    {
        if (!activeWaves.Contains(wave))
            activeWaves.Add(wave);
    }

    public void UnregisterWave(WaveEntity wave)
    {
        activeWaves.Remove(wave);
    }

    private async UniTaskVoid SpawnLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            int index = Random.Range(0, waveConfigs.Length);
            SpawnWave(index);
            
            var randomInterval = Random.Range(waveMinInterval, waveMaxInterval);
            await UniTask.Delay(TimeSpan.FromSeconds(randomInterval), cancellationToken: token);
        }
    }

    private void SpawnWave(int index)
    {
        //var pool = pools[index];
        var config = waveConfigs[index];

        var wave = pool.Get();
        RegisterWave(wave);

        var sprite = config.iconEmojis[Random.Range(0, config.iconEmojis.Count)];
        
        wave.Init(
            config.nameWave,
            waveStart,
            waveEnd,
            config.speed,
            sprite,
            waveConfigs[index].material,
            w =>
            {
                UnregisterWave(w);
                pool.Release(w);
            }
        );
    }

    private async UniTaskVoid PlayWaveSound()
    {
        isWaveSoundPlaying = true;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxWave, 0.8f);

        try
        {
            await UniTask.Delay(
                Mathf.RoundToInt(AudioManager.Instance.sfxWave.length * 1000),
                cancellationToken: cts.Token
            );
        }
        catch (OperationCanceledException) { }
        finally
        {
            isWaveSoundPlaying = false;
        }
    }
}