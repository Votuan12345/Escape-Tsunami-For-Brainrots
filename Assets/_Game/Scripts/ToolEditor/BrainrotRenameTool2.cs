#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Text.RegularExpressions;

public static class BrainrotRenameTool2
{
    [MenuItem("Tools/Brainrot/Fix Selected SO Names")]
    private static void FixSelectedBrainrotSO()
    {
        var selected = Selection.objects;

        int count = 0;

        foreach (var obj in selected)
        {
            if (obj is not BrainrotDataSO so)
                continue;

            string assetPath = AssetDatabase.GetAssetPath(so);
            if (string.IsNullOrEmpty(assetPath))
                continue;

            // ===== Parse base name (remove old variant & suffix) =====
            // Expected format:
            // 1_NoobiniPizzanini_Anything_DataSO
            string fileName = Path.GetFileNameWithoutExtension(assetPath);

            // Remove suffix _DataSO
            fileName = Regex.Replace(fileName, "_DataSO$", "");

            // Split parts
            var parts = fileName.Split('_');
            if (parts.Length < 2)
            {
                Debug.LogWarning($"Skip invalid name: {fileName}");
                continue;
            }

            string index = parts[0];
            string baseName = parts[1];

            // ===== Build new names =====
            string variantName = so.Variant.ToString();

            string newFileName =
                $"{index}_{baseName}_{variantName}_DataSO";

            // ===== Rename asset =====
            AssetDatabase.RenameAsset(assetPath, newFileName);

            // ===== Update displayName =====
            if (so.Variant == BrainrotVariant.Normal)
                SetDisplayName(so, baseName);
            else
                SetDisplayName(so, $"{baseName}_{variantName}");

            EditorUtility.SetDirty(so);
            count++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[BrainrotRenameTool] Fixed {count} BrainrotDataSO");
    }

    private static void SetDisplayName(BrainrotDataSO so, string value)
    {
        var soSerialized = new SerializedObject(so);
        soSerialized.FindProperty("displayName").stringValue = value;
        soSerialized.ApplyModifiedProperties();
    }
}
#endif
