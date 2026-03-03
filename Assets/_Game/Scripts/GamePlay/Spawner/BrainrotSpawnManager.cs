using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class BrainrotSpawnManager : MonoBehaviour
{
    [SerializeField] private BrainrotDatabaseSO database;
    [SerializeField] private Transform spawnRoot;
    [SerializeField] private List<BrainrotSpawnGroup> groups;
    [SerializeField] private float spawnTime = 120f;

    [Header("Performance Settings")] [SerializeField]
    private int maxSpawnPerFrame = 3;

    [SerializeField] private int maxDespawnPerFrame = 10;
    [SerializeField] private int poolPrewarmSize = 0;
    [SerializeField] private int poolMaxSize = 50;

    [Header("Prewarm Settings")] [SerializeField]
    private bool prewarmOnStart = true;

    [SerializeField] private int prewarmPoolsPerFrame = 20;

    private readonly Dictionary<string, ObjectPool<BrainrotController>> pools = new();
    private readonly HashSet<BrainrotController> brainrotActives = new();
    private readonly List<BrainrotController> despawnBuffer = new();
    private readonly List<BrainrotController> randomBuffer = new();

    private CancellationTokenSource cts;
    private bool spawnLoopStarted;
    private bool isPrewarming;
    public HashSet<BrainrotController> BrainrotActives => brainrotActives;

    private void Awake()
    {
        database.Init();
    }

    private void Start()
    {
        if (prewarmOnStart)
            PrewarmAllPools().Forget();
        else
            StartSpawnLoop();
    }

    private async UniTask PrewarmAllPools()
    {
        if (isPrewarming || spawnLoopStarted)
            return;

        isPrewarming = true;

        GameLogger.Log("Starting pool prewarm...");

        int poolsThisFrame = 0;
        int totalPools = 0;

        var allBrainrotData = database.GetAll();

        foreach (var data in allBrainrotData)
        {
            GetPool(data);
            totalPools++;
            poolsThisFrame++;

            if (poolsThisFrame >= prewarmPoolsPerFrame)
            {
                poolsThisFrame = 0;
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
        }

        GameLogger.Log($"Prewarm complete! Pools created: {totalPools}");

        isPrewarming = false;
        StartSpawnLoop();
    }

    private void StartSpawnLoop()
    {
        if (spawnLoopStarted)
            return;

        spawnLoopStarted = true;
        SpawnLoop().Forget();
    }

    private async UniTask SpawnLoop()
    {
        cts = new CancellationTokenSource();

        while (!cts.IsCancellationRequested)
        {
            await DespawnAll();
            await SpawnOnce();

            await UniTask.Delay(
                TimeSpan.FromSeconds(spawnTime),
                cancellationToken: cts.Token
            );
        }
    }

    // Spawn with frame budgeting to avoid lag spikes
    public async UniTask SpawnOnce()
    {
        int spawnedThisFrame = 0;

        foreach (var group in groups)
        {
            if (group.spawnPoints == null || group.spawnPoints.Count == 0)
                continue;

            if (group.currentSpawned >= group.maxSpawnCount)
                continue;

            foreach (var point in group.spawnPoints)
            {
                if (group.currentSpawned >= group.maxSpawnCount)
                    break;

                if (!RollSpawnPoint(group))
                    continue;

                SpawnAtPoint(group, point, group.rarityGroup);
                group.currentSpawned++;
                spawnedThisFrame++;

                // if (spawnedThisFrame >= maxSpawnPerFrame)
                // {
                //     await UniTask.Yield(PlayerLoopTiming.Update);
                //     spawnedThisFrame = 0;
                // }
                
                // Spawn 1 con / 1 frame
                await UniTask.Yield(PlayerLoopTiming.Update);
                spawnedThisFrame = 0; 
            }

            // reset spawn group count for next spawn cycle
            group.currentSpawned = 0;
        }
    }

    private bool RollSpawnPoint(BrainrotSpawnGroup group)
    {
        int roll = UnityEngine.Random.Range(0, 100);
        return roll < group.spawnChancePercent;
    }

    private void SpawnAtPoint(BrainrotSpawnGroup group, Transform point, BrainrotRarity rarity)
    {
        var variant = PickVariantInGroup(group);

        var dataList = database.GetBy(rarity, variant);
        if (dataList == null || dataList.Count == 0)
            return;

        var data = dataList[UnityEngine.Random.Range(0, dataList.Count)];
        Spawn(data, point.position, group);
    }

    private void Spawn(BrainrotDataSO data, Vector3 pos, BrainrotSpawnGroup group)
    {
        var pool = GetPool(data);
        var brainrot = pool.Get();

        brainrot.transform.position = pos;
        brainrot.Init(b => pool.Release(b));

        brainrotActives.Add(brainrot);
        brainrot.Events.OnRemovedFromSpawn += HandleBrainrotRemoved;
    }

    private void HandleBrainrotRemoved(BrainrotController brainrot)
    {
        brainrotActives.Remove(brainrot);
        brainrot.Events.OnRemovedFromSpawn -= HandleBrainrotRemoved;
    }

    private ObjectPool<BrainrotController> GetPool(BrainrotDataSO data)
    {
        if (pools.TryGetValue(data.Id, out var pool))
            return pool;

        pool = new ObjectPool<BrainrotController>(
            data.Prefab,
            spawnRoot,
            prewarm: poolPrewarmSize,
            maxSize: poolMaxSize,
            onRelease: b =>
            {
                b.transform.localScale = Vector3.one;
                if (b.transform.parent != spawnRoot)
                {
                    b.transform.SetParent(spawnRoot);
                }
            }
        );

        pools.Add(data.Id, pool);
        return pool;
    }

    #region Pick Logic

    private BrainrotVariant PickVariantInGroup(BrainrotSpawnGroup group)
    {
        if (group.variantWeights == null || group.variantWeights.Count == 0)
            return BrainrotVariant.Normal;

        int total = 0;
        foreach (var v in group.variantWeights)
            total += v.weight;

        int roll = UnityEngine.Random.Range(0, total);
        int acc = 0;

        foreach (var v in group.variantWeights)
        {
            acc += v.weight;
            if (roll < acc)
                return v.variant;
        }

        return group.variantWeights[0].variant;
    }

    // Despawn with frame budgeting to avoid lag spikes
    private async UniTask DespawnAll()
    {
        int despawnedThisFrame = 0;

        despawnBuffer.Clear();
        despawnBuffer.AddRange(brainrotActives);

        for (int i = despawnBuffer.Count - 1; i >= 0; i--)
        {
            var brainrot = despawnBuffer[i];
            if (brainrot == null) continue;

            brainrot.Invalidate(BrainrotInvalidateReason.ForcedBySpawner);
            despawnedThisFrame++;

            if (despawnedThisFrame >= maxDespawnPerFrame)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);
                despawnedThisFrame = 0;
            }
        }
    }

    #endregion

    public BrainrotController GetRandomActive()
    {
        if (brainrotActives.Count == 0)
            return null;

        // randomBuffer.Clear();
        // randomBuffer.AddRange(brainrotActives);
        //
        // return randomBuffer[UnityEngine.Random.Range(0, randomBuffer.Count)];

        BrainrotController result = null;
        int count = 0;

        foreach (var b in brainrotActives)
        {
            if (b.BrainrotDataSO.Rarity != BrainrotRarity.Common && b.BrainrotDataSO.Rarity != BrainrotRarity.Rare)
                continue;

            count++;
            if (UnityEngine.Random.Range(0, count) == 0)
                result = b;
        }

        return result;
    }

    public bool HasAnyActive()
    {
        return brainrotActives.Count > 0;
    }

    public BrainrotController SpawnForSlot(
        string brainrotId,
        HouseSlot slot
    )
    {
        var dataSO = database.Get(brainrotId);
        if (dataSO == null) return null;

        var pool = GetPool(dataSO);
        var brainrot = pool.Get();

        brainrot.InitForSlot(slot, slot.SlotData, b => pool.Release(b));

        return brainrot;
    }

    public BrainrotController SpawnForAds(string brainrotId, Vector3 pos, Quaternion localRotation)
    {
        var dataSO = database.Get(brainrotId);
        if (dataSO == null) return null;

        var pool = GetPool(dataSO);
        var brainrot = pool.Get();

        brainrot.transform.position = pos;
        brainrot.transform.localRotation = localRotation;

        brainrot.InitAsAdsFake(b => pool.Release(b));

        return brainrot;
    }

    private void OnDestroy()
    {
        if (cts != null)
        {
            cts.Cancel();
            cts.Dispose();
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (groups == null) return;
        
        foreach (var group in groups)
        {
            if (group.spawnPoints == null) continue;

            switch (group.rarityGroup)
            {
                case BrainrotRarity.Common:
                    Gizmos.color = Color.white;
                    break;
                case BrainrotRarity.Rare:
                    Gizmos.color = Color.blue;
                    break;
                case BrainrotRarity.Epic:
                    Gizmos.color = Color.magenta;
                    break;
                case BrainrotRarity.Legend:
                    Gizmos.color = Color.yellow;
                    break;
                case BrainrotRarity.Mythic:
                    Gizmos.color = Color.cyan;
                    break;
                case BrainrotRarity.BrainrotGod:
                    Gizmos.color = Color.red;
                    break;
                default:
                    Gizmos.color = Color.gray;
                    break;
            }
            foreach (var point in group.spawnPoints)
            {
                if (point == null) continue;
                
                Gizmos.DrawSphere(point.position, 0.5f);
            }
        }
    }
#endif
}