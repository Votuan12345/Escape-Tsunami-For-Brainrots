using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR

[CreateAssetMenu(menuName = "Edit Tools/House Data Editor", fileName = "House Data Editor")]
public class HouseDataEditorSO : ScriptableObject
{
    [ValueDropdown(nameof(GetHouseIdOptions))]
    [OnValueChanged(nameof(OnHouseIdChanged))]
    [LabelText("Select House ID")]
    public string selectedHouseId = "";

    [Space(10)]
    [ShowIf(nameof(HasSelectedHouse))]
    [BoxGroup("Selected House Data")]
    [ShowInInspector]
    [PropertyOrder(1)]
    public HouseData currentHouseData;

    [Space(10)]
    [InfoBox("All house data files found in folder", InfoMessageType.None)]
    [ShowInInspector, ReadOnly]
    [ListDrawerSettings(ShowFoldout = true, DefaultExpandedState = true)]
    private List<string> availableHouseIds = new List<string>();

    private string HouseDataFolderPath =>
        Path.Combine(Application.persistentDataPath, "HouseDatas");

    private bool HasSelectedHouse => currentHouseData != null && !string.IsNullOrEmpty(selectedHouseId);

    private void OnEnable()
    {
        RefreshHouseList();
        if (!string.IsNullOrEmpty(selectedHouseId))
        {
            LoadSelectedHouse();
        }
    }

    private IEnumerable<string> GetHouseIdOptions()
    {
        RefreshHouseList();
        return availableHouseIds;
    }

    private void OnHouseIdChanged()
    {
        LoadSelectedHouse();
    }

    [ButtonGroup("Actions")]
    [Button("Refresh House List", ButtonSizes.Medium)]
    public void RefreshHouseList()
    {
        availableHouseIds.Clear();

        if (!Directory.Exists(HouseDataFolderPath))
        {
            Directory.CreateDirectory(HouseDataFolderPath);
            return;
        }

        var files = Directory.GetFiles(HouseDataFolderPath, "House_*.json");

        foreach (var file in files)
        {
            string fileName = Path.GetFileNameWithoutExtension(file);
            string houseId = fileName.Replace("House_", "");
            availableHouseIds.Add(houseId);
        }

        availableHouseIds.Sort();
    }

    [ButtonGroup("Actions")]
    [Button("Load Selected", ButtonSizes.Medium)]
    [EnableIf(nameof(selectedHouseId))]
    public void LoadSelectedHouse()
    {
        if (string.IsNullOrEmpty(selectedHouseId))
        {
            currentHouseData = null;
            return;
        }

        string filePath = Path.Combine(HouseDataFolderPath, $"House_{selectedHouseId}.json");

        if (!File.Exists(filePath))
        {
            Debug.LogWarning($"House data file not found: {filePath}");
            currentHouseData = null;
            return;
        }

        currentHouseData = JsonDataHandler.LoadBase64<HouseData>(filePath);
        EditorUtility.SetDirty(this);
    }

    [ButtonGroup("Data Operations")]
    [Button("Save House Data", ButtonSizes.Large)]
    [EnableIf(nameof(HasSelectedHouse))]
    public void SaveHouseData()
    {
        if (currentHouseData == null || string.IsNullOrEmpty(selectedHouseId))
        {
            Debug.LogWarning("No house data to save!");
            return;
        }

        if (EditorUtility.DisplayDialog("Save House Data",
            $"Save data for House {selectedHouseId}?", "Yes", "No"))
        {
            string filePath = Path.Combine(HouseDataFolderPath, $"House_{selectedHouseId}.json");
            JsonDataHandler.SaveBase64(currentHouseData, filePath);
            Debug.Log($"Saved House Data: {selectedHouseId}");
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Data Operations")]
    [Button("Delete House Data", ButtonSizes.Large)]
    [EnableIf(nameof(HasSelectedHouse))]
    public void DeleteHouseData()
    {
        if (string.IsNullOrEmpty(selectedHouseId))
            return;

        if (EditorUtility.DisplayDialog("Delete House Data",
            $"Delete data for House {selectedHouseId}? This cannot be undone!", "Delete", "Cancel"))
        {
            string filePath = Path.Combine(HouseDataFolderPath, $"House_{selectedHouseId}.json");

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log($"Deleted House Data: {selectedHouseId}");
            }

            currentHouseData = null;
            selectedHouseId = "";
            RefreshHouseList();
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Utility")]
    [Button("Create New House")]
    public void CreateNewHouse()
    {
        string newHouseId = EditorUtility.SaveFilePanel(
            "Create New House Data",
            HouseDataFolderPath,
            "House_NewHouse",
            "json"
        );

        if (string.IsNullOrEmpty(newHouseId))
            return;

        string fileName = Path.GetFileNameWithoutExtension(newHouseId);
        string houseId = fileName.Replace("House_", "");

        var newHouse = new HouseData(houseId);
        JsonDataHandler.SaveBase64(newHouse, newHouseId);

        selectedHouseId = houseId;
        RefreshHouseList();
        LoadSelectedHouse();

        Debug.Log($"Created new House Data: {houseId}");
    }

    [ButtonGroup("Utility")]
    [Button("Open House Data Folder")]
    public void OpenHouseDataFolder()
    {
        if (!Directory.Exists(HouseDataFolderPath))
        {
            Directory.CreateDirectory(HouseDataFolderPath);
        }

        EditorUtility.RevealInFinder(HouseDataFolderPath);
    }

    [ButtonGroup("Utility")]
    [Button("Save All Houses")]
    public void SaveAllHouses()
    {
        if (EditorUtility.DisplayDialog("Save All Houses",
            "This will save current data and reload all houses from disk. Continue?", "Yes", "No"))
        {
            if (HasSelectedHouse)
            {
                SaveHouseData();
            }

            RefreshHouseList();
            Debug.Log($"Refreshed all house data. Found {availableHouseIds.Count} houses.");
        }
    }
}

#endif