using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "InventoryDatabase",
    menuName = "DataConfig/Inventory/Inventory Database"
)]
public class InventoryDatabaseSO : ScriptableObject
{
    [Header("All Inventory Configs")]
    [SerializeField]
    private List<InventoryDataSO> inventories = new();

    // Runtime cache
    private Dictionary<string, InventoryDataSO> idMap;
    private Dictionary<InventoryType, List<InventoryDataSO>> typeMap;

    #region Init

    public void Build()
    {
        idMap = new Dictionary<string, InventoryDataSO>();
        typeMap = new Dictionary<InventoryType, List<InventoryDataSO>>();

        foreach (var so in inventories)
        {
            if (so == null)
                continue;

            // ID map
            if (idMap.ContainsKey(so.Id))
            {
                Debug.LogError(
                    $"[InventoryDatabase] Duplicate Inventory ID: {so.Id}",
                    so
                );
                continue;
            }

            idMap.Add(so.Id, so);

            // Type map
            if (!typeMap.TryGetValue(so.Type, out var list))
            {
                list = new List<InventoryDataSO>();
                typeMap.Add(so.Type, list);
            }

            list.Add(so);
        }
    }

    private void OnEnable()
    {
        Build();
    }

    #endregion

    #region Getters

    public InventoryDataSO GetById(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        if (idMap == null)
            Build();

        idMap.TryGetValue(id, out var so);
        return so;
    }

    public IReadOnlyList<InventoryDataSO> GetByType(InventoryType type)
    {
        if (typeMap == null)
            Build();

        if (typeMap.TryGetValue(type, out var list))
            return list;

        return System.Array.Empty<InventoryDataSO>();
    }

    public InventoryDataSO GetFirstByType(InventoryType type)
    {
        var list = GetByType(type);
        return list.Count > 0 ? list[0] : null;
    }

    public IReadOnlyList<InventoryDataSO> GetAll()
    {
        return inventories;
    }

    #endregion
}
