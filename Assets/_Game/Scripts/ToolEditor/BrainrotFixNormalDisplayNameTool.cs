#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Linq;

public static class BrainrotFixNormalDisplayNameTool
{
    [MenuItem("Tools/Brainrot/Fix Normal Display Names")]
    private static void Fix()
    {
        var selected = Selection.objects
            .OfType<BrainrotDataSO>()
            .ToArray();

        if (selected.Length == 0)
        {
            Debug.LogWarning("No BrainrotDataSO selected.");
            return;
        }

        int fixedCount = 0;

        foreach (var so in selected)
        {
            var serialized = new SerializedObject(so);

            var variantProp = serialized.FindProperty("variant");
            var displayNameProp = serialized.FindProperty("displayName");

            if (variantProp == null || displayNameProp == null)
                continue;

            var variant = (BrainrotVariant)variantProp.enumValueIndex;

            if (variant != BrainrotVariant.Normal)
                continue;

            string currentName = displayNameProp.stringValue;

            if (currentName.EndsWith("_Normal"))
            {
                string fixedName =
                    currentName.Substring(0, currentName.Length - "_Normal".Length);

                displayNameProp.stringValue = fixedName;

                serialized.ApplyModifiedProperties();
                EditorUtility.SetDirty(so);

                fixedCount++;
                Debug.Log($"✔ Fixed: {currentName} → {fixedName}", so);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"✅ Fixed {fixedCount} BrainrotDataSO (Variant = Normal)");
    }
}
#endif
