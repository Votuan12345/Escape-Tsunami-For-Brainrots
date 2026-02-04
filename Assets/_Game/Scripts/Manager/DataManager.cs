using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    private static string playerFilePath;
    private static string houseDataFolderPath;
    private static string inventoryFilePath;
    private static string outfitFilePath;

    [Header("Configs")]
    [SerializeField] private List<HouseConfigSO> houseConfigs;
    [SerializeField] private InventoryDatabaseSO inventoryDatabaseSO;
    [SerializeField] private OutfitDatabaseSO outfitDatabaseSO;

    public PlayerData PlayerData { get; private set; }
    public Dictionary<string, HouseData> HouseDatas { get; private set; } = new();
    public List<InventoryData> InventoryDatas { get; private set; } = new();
    public Dictionary<string, InventoryData> InventoryMap { get; private set; } = new();
    public List<OutfitRuntimeData> OutfitDatas { get; private set; } = new();
    public Dictionary<string, OutfitRuntimeData> OutfitMap { get; private set; } = new();

    protected string BasePath => Application.persistentDataPath;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        playerFilePath = Path.Combine(BasePath, "playerData.json");
        houseDataFolderPath = Path.Combine(BasePath, "HouseDatas");
        inventoryFilePath = Path.Combine(BasePath, "inventory.json");
        outfitFilePath = Path.Combine(BasePath, "outfits.json");

        Init();
    }

#if UNITY_EDITOR
    [Button("Open Save Folder")]
    private void OpenSaveFolder()
    {
        OpenFolder(BasePath);
        GameLogger.Log(BasePath);
    }

    private static void OpenFolder(string folderPath)
    {
        folderPath = Path.GetFullPath(folderPath);

        if (!Directory.Exists(folderPath))
        {
            GameLogger.LogWarning("Folder not found: " + folderPath);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = folderPath,
                UseShellExecute = true
            });
        }
        catch (System.Exception ex)
        {
            GameLogger.LogError("Failed to open folder: " + ex);
        }
    }
#endif

    private void Init()
    {
        LoadPlayerData();
        LoadHouseDatas();
        LoadInventoryData();
        LoadOutfitData();

        InitDefaultEquippedInventories();
        InitDefaultEquippedOutfit();
    }

    #region Load

    private void LoadPlayerData()
    {
        PlayerData = JsonDataHandler.LoadBase64<PlayerData>(playerFilePath) ?? new PlayerData();
    }

    private void LoadHouseDatas()
    {
        HouseDatas.Clear();

        if (!Directory.Exists(houseDataFolderPath))
            Directory.CreateDirectory(houseDataFolderPath);

        foreach (var houseConfig in houseConfigs)
        {
            string filePath = Path.Combine(
                houseDataFolderPath,
                $"House_{houseConfig.houseId}.json"
            );

            HouseData houseData;

            if (File.Exists(filePath))
            {
                houseData = JsonDataHandler.LoadBase64<HouseData>(filePath);
                ValidateHouseData(houseData, houseConfig);
            }
            else
            {
                houseData = CreateHouseDataFromConfig(houseConfig);
                SaveHouseData(houseData);
            }

            HouseDatas[houseData.HouseId] = houseData;
        }
    }

    private void LoadInventoryData()
    {
        var wrapper = JsonDataHandler
                .LoadBase64<InventoryDataCollection>(inventoryFilePath);

        InventoryDatas = wrapper?.items ?? new List<InventoryData>();

        InventoryMap.Clear();

        foreach (var data in InventoryDatas)
        {
            InventoryMap[data.Id] = data;
        }

        bool hasChanged = ValidateInventoryData();

        if (hasChanged)
            SaveInventoryData();
    }

    private void LoadOutfitData()
    {
        var wrapper = JsonDataHandler
            .LoadBase64<OutfitRuntimeCollection>(outfitFilePath);

        OutfitDatas = wrapper?.items ?? new List<OutfitRuntimeData>();
        OutfitMap.Clear();

        foreach (var data in OutfitDatas)
        {
            OutfitMap[data.Id] = data;
        }

        bool hasChanged = ValidateOutfitData();

        if (hasChanged)
            SaveOutfitData();
    }

    #endregion

    #region Create / Validate

    private void InitDefaultEquippedInventories()
    {
        if (PlayerData.HasWeapon())
            return;

        var defaultWeaponSO = GetDefaultFreeWeaponSO();
        if (defaultWeaponSO == null)
        {
            GameLogger.LogWarning("No free default weapon found. Player starts with nothing.");
            return;
        }

        var inventoryData = GetOrCreateInventoryData(defaultWeaponSO);
        if (inventoryData == null)
        {
            GameLogger.LogWarning($"InventoryData for {defaultWeaponSO.Id} not found.");
            return;
        }

        PlayerData.EquipInventory(InventoryType.Weapon, defaultWeaponSO.Id);
    }

    private void InitDefaultEquippedOutfit()
    {
        if (PlayerData.HasOutfit())
            return;

        var defaultOutfitSO = GetDefaultFreeOutfitSO();
        if (defaultOutfitSO == null)
        {
            GameLogger.LogWarning("No free default outfit found.");
            return;
        }

        PlayerData.SetEquippedOutfitId(defaultOutfitSO.Id);
    }

    private HouseData CreateHouseDataFromConfig(HouseConfigSO config)
    {
        var houseData = new HouseData(config.houseId);

        foreach (var slotConfig in config.slots)
        {
            var slotData = new BrainrotSlotData(
                slotConfig.slotId,
                slotConfig.defaultState
            );

            houseData.Slots.Add(slotData);
        }

        return houseData;
    }

    private void ValidateHouseData(HouseData houseData, HouseConfigSO config)
    {
        foreach (var slotConfig in config.slots)
        {
            var slot = houseData.GetSlot(slotConfig.slotId);
            if (slot == null)
            {
                houseData.Slots.Add(
                    new BrainrotSlotData(
                        slotConfig.slotId,
                        slotConfig.defaultState
                    )
                );
            }
        }
    }

    private bool ValidateInventoryData()
    {
        bool changed = false;

        foreach (var config in inventoryDatabaseSO.GetAll())
        {
            if (!InventoryMap.TryGetValue(config.Id, out var data))
            {
                data = new InventoryData(config.Id);

                InventoryDatas.Add(data);
                InventoryMap[config.Id] = data;
                changed = true;
            }
        }

        return changed;
    }

    private bool ValidateOutfitData()
    {
        bool changed = false;

        foreach (var config in outfitDatabaseSO.GetAll())
        {
            if (!OutfitMap.TryGetValue(config.Id, out var data))
            {
                data = new OutfitRuntimeData(config.Id);
                OutfitDatas.Add(data);
                OutfitMap[config.Id] = data;
                changed = true;
            }
        }

        return changed;
    }

    #endregion

    #region Save

    public void SavePlayerData()
    {
        JsonDataHandler.SaveBase64(PlayerData, playerFilePath);
    }

    public void SaveInventoryData()
    {
        var wrapper = new InventoryDataCollection(InventoryDatas);
        JsonDataHandler.SaveBase64(wrapper, inventoryFilePath);
    }

    public void SaveOutfitData()
    {
        var wrapper = new OutfitRuntimeCollection(OutfitDatas);
        JsonDataHandler.SaveBase64(wrapper, outfitFilePath);
    }

    public void SaveHouseData(HouseData houseData)
    {
        string path = Path.Combine(
            houseDataFolderPath,
            $"House_{houseData.HouseId}.json"
        );

        JsonDataHandler.SaveBase64(houseData, path);
    }

    public void SaveAllHouseData()
    {
        foreach (var house in HouseDatas.Values)
        {
            SaveHouseData(house);
        }
    }

    #endregion

    #region Auto Save

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SavePlayerData();
            SaveAllHouseData();
            SaveInventoryData();
            SaveOutfitData();
        }
    }

    private void OnApplicationQuit()
    {
        SavePlayerData();
        SaveAllHouseData();
        SaveInventoryData();
        SaveOutfitData();
    }

    #endregion

    #region Helpers

    public HouseData GetHouse(string houseId)
    {
        HouseDatas.TryGetValue(houseId, out var house);
        return house;
    }

    public InventoryData GetInventory(string id)
    {
        InventoryMap.TryGetValue(id, out var data);
        return data;
    }

    private InventoryDataSO GetDefaultFreeWeaponSO()
    {
        foreach (var so in inventoryDatabaseSO.GetAll())
        {
            if (so.Type == InventoryType.Weapon && so.IsFree)
                return so;
        }

        return null;
    }

    private InventoryData GetOrCreateInventoryData(InventoryDataSO so)
    {
        if (InventoryMap.TryGetValue(so.Id, out var data))
            return data;

        return null;
    }

    private OutfitDataSO GetDefaultFreeOutfitSO()
    {
        foreach (var so in outfitDatabaseSO.GetAll())
        {
            if (so.IsFree)
                return so;
        }

        return null;
    }

    public OutfitRuntimeData GetOutfit(string id)
    {
        OutfitMap.TryGetValue(id, out var data);
        return data;
    }

    #endregion
}
