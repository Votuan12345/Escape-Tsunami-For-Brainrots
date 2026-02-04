using Sirenix.OdinInspector;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Edit Tools/Inventory Data Editor", fileName = "Inventory Data Editor")]
public class InventoryDataEditorSO : ScriptableObject
{
    [OnValueChanged(nameof(OnSearchChanged))]
    [LabelText("Search by ID")]
    public string searchId = "";

    [Space(10)]
    [ShowIf(nameof(HasSearchResult))]
    [BoxGroup("Search Result")]
    [ShowInInspector]
    private InventoryData searchResult;

    [Space(10)]
    public InventoryDataCollection inventoryCollection;

    private string InventoryFilePath =>
        Path.Combine(Application.persistentDataPath, "inventory.json");

    private bool HasSearchResult => searchResult != null;

    private void OnSearchChanged()
    {
        if (string.IsNullOrEmpty(searchId) || inventoryCollection?.items == null)
        {
            searchResult = null;
            return;
        }

        searchResult = inventoryCollection.items.FirstOrDefault(x => x.Id.Contains(searchId));
    }

    [ButtonGroup("Data")]
    public void SaveInventoryData()
    {
        if (EditorUtility.DisplayDialog("Save Inventory Data", "Save this data?", "Yes", "No"))
        {
            JsonDataHandler.SaveBase64(inventoryCollection, InventoryFilePath);
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Data")]
    public void ReloadInventoryData()
    {
        var loaded = JsonDataHandler.LoadBase64<InventoryDataCollection>(InventoryFilePath);
        inventoryCollection = loaded ?? new InventoryDataCollection();
        OnSearchChanged();
        EditorUtility.SetDirty(this);
    }

    [ButtonGroup("Data")]
    public void DeleteInventoryData()
    {
        if (EditorUtility.DisplayDialog("Delete Inventory Data", "Delete save?", "Yes", "No"))
        {
            JsonDataHandler.DeleteData(InventoryFilePath);
            inventoryCollection = new InventoryDataCollection();
            searchResult = null;
            EditorUtility.SetDirty(this);
        }
    }
}
#endif