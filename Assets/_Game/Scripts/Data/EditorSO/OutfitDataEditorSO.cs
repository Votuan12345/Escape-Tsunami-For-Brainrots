using Sirenix.OdinInspector;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Edit Tools/Outfit Data Editor", fileName = "Outfit Data Editor")]
public class OutfitDataEditorSO : ScriptableObject
{
    [OnValueChanged(nameof(OnSearchChanged))]
    [LabelText("Search by ID")]
    public string searchId = "";

    [Space(10)]
    [ShowIf(nameof(HasSearchResult))]
    [BoxGroup("Search Result")]
    [ShowInInspector]
    private OutfitRuntimeData searchResult;

    [Space(10)]
    public OutfitRuntimeCollection outfitCollection;

    private string OutfitFilePath =>
        Path.Combine(Application.persistentDataPath, "outfits.json");

    private bool HasSearchResult => searchResult != null;

    private void OnSearchChanged()
    {
        if (string.IsNullOrEmpty(searchId) || outfitCollection?.items == null)
        {
            searchResult = null;
            return;
        }

        searchResult = outfitCollection.items.FirstOrDefault(x => x.Id.Contains(searchId));
    }

    [ButtonGroup("Data")]
    public void SaveOutfitData()
    {
        if (EditorUtility.DisplayDialog("Save Outfit Data", "Save this data?", "Yes", "No"))
        {
            JsonDataHandler.SaveBase64(outfitCollection, OutfitFilePath);
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Data")]
    public void ReloadOutfitData()
    {
        var loaded = JsonDataHandler.LoadBase64<OutfitRuntimeCollection>(OutfitFilePath);
        outfitCollection = loaded ?? new OutfitRuntimeCollection();
        OnSearchChanged();
        EditorUtility.SetDirty(this);
    }

    [ButtonGroup("Data")]
    public void DeleteOutfitData()
    {
        if (EditorUtility.DisplayDialog("Delete Outfit Data", "Delete save?", "Yes", "No"))
        {
            JsonDataHandler.DeleteData(OutfitFilePath);
            outfitCollection = new OutfitRuntimeCollection();
            searchResult = null;
            EditorUtility.SetDirty(this);
        }
    }
}

#endif