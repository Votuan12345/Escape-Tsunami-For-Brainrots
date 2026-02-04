using System.Collections.Generic;
using UnityEngine;

public abstract class BaseFitoutManager : MonoBehaviour
{
    [Header("Fitout Bindings")]
    [SerializeField] protected List<FitoutBinding> bindings;

    protected Dictionary<string, FitoutBinding> fitoutMap;
    protected string currentFitoutId;

    protected virtual void Awake()
    {
        BuildMap();
        DisableAll();
    }

    protected void BuildMap()
    {
        fitoutMap = new Dictionary<string, FitoutBinding>();

        foreach (var b in bindings)
        {
            if (b == null || string.IsNullOrEmpty(b.fitoutId))
                continue;

            if (!fitoutMap.ContainsKey(b.fitoutId))
            {
                fitoutMap.Add(b.fitoutId, b);
            }
        }
    }

    public virtual void Equip(string fitoutId)
    {
        if (string.IsNullOrEmpty(fitoutId))
        {
            UnEquip();
            return;
        }

        if (currentFitoutId == fitoutId)
            return;

        DisableAll();

        if (fitoutMap.TryGetValue(fitoutId, out var binding))
        {
            binding.Apply();
            currentFitoutId = fitoutId;
        }
        else
        {
            GameLogger.LogWarning($"[Fitout] Not found: {fitoutId}", context: this);
        }
    }

    public virtual void UnEquip()
    {
        DisableAll();
        currentFitoutId = null;
    }

    protected void DisableAll()
    {
        foreach (var kv in fitoutMap)
        {
            kv.Value.Reset();
        }
    }
}
