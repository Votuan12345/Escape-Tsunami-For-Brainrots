using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[CreateAssetMenu(
    fileName = "BrainrotDatabase",
    menuName = "Brainrot/Database"
)]

public class BrainrotDatabaseSO : ScriptableObject
{
    [SerializeField]
    private List<BrainrotDataSO> brainrotList = new();

    private Dictionary<string, BrainrotDataSO> lookup;
    private Dictionary<(BrainrotRarity, BrainrotVariant), List<BrainrotDataSO>> byRarityVariant;

    public void Init()
    {
        if (lookup != null && byRarityVariant != null) return;

        lookup = new Dictionary<string, BrainrotDataSO>();
        byRarityVariant = new Dictionary<(BrainrotRarity, BrainrotVariant), List<BrainrotDataSO>>();

        foreach (var data in brainrotList)
        {
            lookup[data.Id] = data;

            var key = (data.Rarity, data.Variant);
            if (!byRarityVariant.TryGetValue(key, out var list))
            {
                list = new List<BrainrotDataSO>();
                byRarityVariant.Add(key, list);
            }

            list.Add(data);
        }
    }

    public List<BrainrotDataSO> GetBy(
            BrainrotRarity rarity,
            BrainrotVariant variant
        )
    {
        if (byRarityVariant == null) Init();

        byRarityVariant.TryGetValue((rarity, variant), out var list);
        return list;
    }

    public List<BrainrotDataSO> GetByVariant(BrainrotVariant variant)
    {
        var result = new List<BrainrotDataSO>();
        foreach (var data in brainrotList)
        {
            if (data.Variant == variant)
                result.Add(data);
        }
        return result;
    }

    public BrainrotDataSO Get(string id)
    {
        if (lookup == null) Init();
        lookup.TryGetValue(id, out var result);
        return result;
    }

    public IReadOnlyList<BrainrotDataSO> GetAll()
    {
        return brainrotList;
    }

#if UNITY_EDITOR
    [Button("Clear")]
    private void Clear()
    {
        brainrotList.Clear();
    }
#endif
}
