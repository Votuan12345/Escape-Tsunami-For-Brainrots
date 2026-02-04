#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class BrainrotRenameTool : EditorWindow
{
    private int startIndex = 1;
    private string modelName = "Brainrot";

    private static readonly BrainrotVariant[] variants =
    {
        BrainrotVariant.Normal,
        BrainrotVariant.Green,
        BrainrotVariant.Gold,
        BrainrotVariant.Diamond,
        BrainrotVariant.Blood,
        BrainrotVariant.Rainbow
    };

    [MenuItem("Tools/Brainrot/Rename Selected Models")]
    public static void Open()
    {
        GetWindow<BrainrotRenameTool>("Brainrot Renamer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Brainrot Rename Tool", EditorStyles.boldLabel);

        startIndex = EditorGUILayout.IntField("Start Index", startIndex);
        modelName = EditorGUILayout.TextField("Model Name", modelName);

        GUILayout.Space(10);

        if (GUILayout.Button("Rename Selected Objects / Prefabs"))
        {
            RenameSelected();
        }
    }

    private void RenameSelected()
    {
        var selectedObjects = Selection.objects;

        if (selectedObjects == null || selectedObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected.");
            return;
        }

        int index = startIndex;
        int variantIndex = 0;
        int renamedCount = 0;

        foreach (var obj in selectedObjects)
        {
            var variant = variants[Mathf.Min(variantIndex, variants.Length - 1)];
            string newName = $"{index}_{modelName}_{variant}_model";

            // ===== ASSET (Prefab / FBX) =====
            string assetPath = AssetDatabase.GetAssetPath(obj);
            if (!string.IsNullOrEmpty(assetPath))
            {
                AssetDatabase.RenameAsset(assetPath, newName);
                renamedCount++;
            }
            // ===== SCENE OBJECT =====
            else if (obj is GameObject go)
            {
                Undo.RecordObject(go, "Brainrot Rename");
                go.name = newName;
                renamedCount++;
            }

            index++;
            variantIndex++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"BrainrotRenameTool: Renamed {renamedCount} object(s).");
    }
}
#endif
