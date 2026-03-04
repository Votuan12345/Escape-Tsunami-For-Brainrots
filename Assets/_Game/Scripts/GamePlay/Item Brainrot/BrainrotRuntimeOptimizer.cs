using UnityEngine;
using System.Collections.Generic;

public class BrainrotRuntimeOptimizer : Singleton<BrainrotRuntimeOptimizer>
{
    [Header("Update Settings")]
    [SerializeField] private float updateInterval = 0.4f;

    [Header("Distance Thresholds")]
    [SerializeField] private float fullAnimDistance = 30f;
    [SerializeField] private float partialAnimDistance = 45f;
    [SerializeField] private float disableDistance = 60f;

    [Header("Performance")]
    [SerializeField] private int maxActiveCharacters = 150; 

    private readonly List<BrainrotController> list = new();
    private Transform cam;
    private float timer;
    private int cleanupCounter = 0; 

    void Start()
    {
        cam = Camera.main?.transform;
        if (cam == null)
            GameLogger.LogWarning("BrainrotRuntimeOptimizer: No main camera found!");
    }

    public void Register(BrainrotController b)
    {
        if (b == null || list.Contains(b)) return;
        list.Add(b);
    }

    public void Unregister(BrainrotController b)
    {
        list.Remove(b);
    }

    //void Update()
    //{
    //    if (!cam)
    //    {
    //        return;
    //    }

    //    timer += Time.deltaTime;
    //    if (timer < updateInterval) return;
    //    timer = 0f;

    //    cleanupCounter++;
    //    if (cleanupCounter >= 10)
    //    {
    //        cleanupCounter = 0;
    //        list.RemoveAll(b => !b);
    //    }

    //    OptimizeCharacters();
    //}

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i])
                {
                    list[i] = list[list.Count - 1];
                    list.RemoveAt(list.Count - 1);
                }
            }

            OptimizeCharacters();
        }

        for (int i = 0; i < list.Count; i++)
        {
            var b = list[i];
            if (b == null || !b.gameObject.activeSelf) continue;
            b.ManualUpdate();
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    void OptimizeCharacters()
    {
        Vector3 camPos = cam.position;

        // Pre-calculate squared distances (no Sqrt)
        float fullDistSqr = fullAnimDistance * fullAnimDistance;
        float partialDistSqr = partialAnimDistance * partialAnimDistance;
        float disableDistSqr = disableDistance * disableDistance;

        // Optional: Sort by distance and only enable the N nearest characters
        if (list.Count > maxActiveCharacters)
        {
            list.Sort((a, b) =>
            {
                if (a == null || b == null) return 0;
                float distA = (camPos - a.transform.position).sqrMagnitude;
                float distB = (camPos - b.transform.position).sqrMagnitude;
                return distA.CompareTo(distB);
            });
        }

        for (int i = 0; i < list.Count; i++)
        {
            var b = list[i];
            if (!b) continue;

            float distSqr = (camPos - b.transform.position).sqrMagnitude;

            // Force disable if maxActiveCharacters exceeds
            if (i >= maxActiveCharacters)
            {
                b.ForceDisable();
                continue;
            }

            // Apply culling based on distance
            b.ApplyAnimOptimizeSqr(distSqr, fullDistSqr, partialDistSqr, disableDistSqr);
        }
    }

    // Utility methods
    public int GetActiveCount()
    {
        return list.Count;
    }

    public void SetUpdateInterval(float interval)
    {
        updateInterval = Mathf.Max(0.1f, interval);
    }

#if UNITY_EDITOR
    [Header("Debug")]
    [SerializeField] private bool showGizmos = true;

    void OnDrawGizmos()
    {
        if (!showGizmos || cam == null) return;

        // Full animation range
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawWireSphere(cam.position, fullAnimDistance);

        // Partial animation range
        Gizmos.color = new Color(1, 1, 0, 0.3f);
        Gizmos.DrawWireSphere(cam.position, partialAnimDistance);

        // Disable range
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawWireSphere(cam.position, disableDistance);
    }

    void OnGUI()
    {
        if (!showGizmos) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 100));
        GUILayout.Box("Brainrot Optimizer Stats");
        GUILayout.Label($"Active Characters: {list.Count}");
        GUILayout.Label($"Update Interval: {updateInterval:F2}s");
        GUILayout.Label($"Camera: {(cam ? "OK" : "NULL")}");
        GUILayout.EndArea();
    }
#endif
}