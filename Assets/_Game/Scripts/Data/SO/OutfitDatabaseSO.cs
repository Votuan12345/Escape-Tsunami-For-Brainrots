using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "OutfitDatabase",
    menuName = "DataConfig/Outfit/Outfit Database"
)]
public class OutfitDatabaseSO : ScriptableObject
{
    [Header("All Outfit Configs")]
    [SerializeField]
    private List<OutfitDataSO> outfits = new();

    // Runtime cache
    private Dictionary<string, OutfitDataSO> idMap;

    #region Init

    public void Build()
    {
        idMap = new Dictionary<string, OutfitDataSO>();

        foreach (var so in outfits)
        {
            if (so == null)
                continue;

            if (string.IsNullOrEmpty(so.Id))
            {
                Debug.LogError("[OutfitDatabase] Outfit ID is null or empty", so);
                continue;
            }

            if (idMap.ContainsKey(so.Id))
            {
                Debug.LogError(
                    $"[OutfitDatabase] Duplicate Outfit ID: {so.Id}",
                    so
                );
                continue;
            }

            idMap.Add(so.Id, so);
        }
    }

    private void OnEnable()
    {
        Build();
    }

    #endregion

    #region Getters

    public OutfitDataSO GetById(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        if (idMap == null)
            Build();

        idMap.TryGetValue(id, out var so);
        return so;
    }

    public IReadOnlyList<OutfitDataSO> GetAll()
    {
        return outfits;
    }

    public OutfitDataSO GetFirst()
    {
        return outfits.Count > 0 ? outfits[0] : null;
    }

    #endregion
}
