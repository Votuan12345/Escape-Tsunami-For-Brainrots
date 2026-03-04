using System.Collections.Generic;
using UnityEngine;

public class 
    BrainrotAdsSpawnManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private BrainrotSpawnManager brainrotSpawner;
    [SerializeField] private BrainrotAdsUnlock adsPrefab;

    [Header("Spawn Points")]
    [SerializeField] private List<AdsBrainrotSpawnPoint> spawnPoints;

    [SerializeField] private float checkInterval = 0.4f;
    [SerializeField] private float hideDistance = 30f;

    private readonly List<BrainrotController> spawnedBrainrots = new();
    private readonly List<BrainrotAdsUnlock> spawnedAds = new();
    public IReadOnlyList<BrainrotController> BrainrotAds => spawnedBrainrots;

    private Transform cam;
    private float timer;

    private void Awake()
    {
        cam = Camera.main?.transform;
    }

    private void Start()
    {
        SpawnAllAdsBrainrots();
    }

    private void Update()
    {
        if (cam == null || spawnedAds.Count == 0)
            return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        timer = 0f;

        float hideDistSqr = hideDistance * hideDistance;
        Vector3 camPos = cam.position;

        for (int i = 0; i < spawnedAds.Count; i++)
        {
            var ads = spawnedAds[i];
            if (ads == null) continue;
            if (!ads.gameObject.activeSelf) continue;

            float distSqr = (camPos - ads.transform.position).sqrMagnitude;
            ads.SetVisible(distSqr <= hideDistSqr);
        }
    }

    public void SpawnAllAdsBrainrots()
    {
        foreach (var p in spawnPoints)
        {
            if (p.spawned)
                continue;

            var id = PickRandomBrainrotId(p.brainrotIds);
            if (string.IsNullOrEmpty(id))
                continue;

            SpawnForAds(id, p.spawnPoint.position, p.localRot);
            p.spawned = true;
        }
    }

    public void SpawnForAds(string brainrotId, Vector3 pos, Quaternion localRot)
    {
        var brainrot = brainrotSpawner.SpawnForAds(brainrotId, pos, localRot);
        if (brainrot == null)
            return;

        spawnedBrainrots.Add(brainrot);

        var ads = Instantiate(adsPrefab, pos, Quaternion.identity, transform);
        ads.SetPosYLockIcon(brainrot.View.LifeTimePos.y + 0.2f);
        ads.Init(brainrot);

        spawnedAds.Add(ads);
    }

    private string PickRandomBrainrotId(List<string> ids)
    {
        if (ids == null || ids.Count == 0)
            return null;

        return ids[UnityEngine.Random.Range(0, ids.Count)];
    }

    public void ClearAll()
    {
        foreach (var ads in spawnedAds)
        {
            if (ads != null)
                Destroy(ads.gameObject);
        }

        spawnedAds.Clear();
        spawnedBrainrots.Clear();
    }
}
