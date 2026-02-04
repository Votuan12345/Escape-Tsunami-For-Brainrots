#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;
using System;

[CustomEditor(typeof(BrainrotColorConfig))]
public class BrainrotColorConfigEditor : Editor
{
    private SerializedProperty nameColorsProp;
    private SerializedProperty typeColorsProp;

    private int MaxVariantCount =>
        Enum.GetValues(typeof(BrainrotVariant)).Length;

    private int MaxRarityCount =>
        Enum.GetValues(typeof(BrainrotRarity)).Length;

    private void OnEnable()
    {
        nameColorsProp = serializedObject.FindProperty("nameColors");
        typeColorsProp = serializedObject.FindProperty("typeColors");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawVariantColorList(
            nameColorsProp,
            "Name Colors (by Variant)",
            MaxVariantCount,
            typeof(BrainrotVariant),
            "variant"
        );

        EditorGUILayout.Space(12);

        DrawRarityColorList(
            typeColorsProp,
            "Type Colors (by Rarity)",
            MaxRarityCount,
            typeof(BrainrotRarity),
            "rarity"
        );

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            ((BrainrotColorConfig)target).BuildLookup();
            EditorUtility.SetDirty(target);
        }
    }

    // =========================================================
    // Variant List
    // =========================================================

    private void DrawVariantColorList(
        SerializedProperty listProp,
        string label,
        int maxCount,
        Type enumType,
        string enumFieldName
    )
    {
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

        DrawEnumColorList(listProp, enumType, enumFieldName);

        DrawAddButton(
            listProp,
            maxCount,
            enumType,
            enumFieldName
        );
    }

    // =========================================================
    // Rarity List
    // =========================================================

    private void DrawRarityColorList(
        SerializedProperty listProp,
        string label,
        int maxCount,
        Type enumType,
        string enumFieldName
    )
    {
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

        DrawEnumColorList(listProp, enumType, enumFieldName);

        DrawAddButton(
            listProp,
            maxCount,
            enumType,
            enumFieldName
        );
    }

    // =========================================================
    // Shared Helpers
    // =========================================================

    private void DrawEnumColorList(
        SerializedProperty listProp,
        Type enumType,
        string enumFieldName
    )
    {
        for (int i = 0; i < listProp.arraySize; i++)
        {
            var element = listProp.GetArrayElementAtIndex(i);
            var enumProp = element.FindPropertyRelative(enumFieldName);
            var colorProp = element.FindPropertyRelative("color");

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(enumProp, GUIContent.none, GUILayout.Width(140));
            EditorGUILayout.PropertyField(colorProp, GUIContent.none);

            if (GUILayout.Button("-", GUILayout.Width(22)))
            {
                listProp.DeleteArrayElementAtIndex(i);
                break;
            }

            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawAddButton(
        SerializedProperty listProp,
        int maxCount,
        Type enumType,
        string enumFieldName
    )
    {
        bool isFull = listProp.arraySize >= maxCount;

        EditorGUI.BeginDisabledGroup(isFull);

        if (GUILayout.Button("Add"))
        {
            AddNextEnum(listProp, enumType, enumFieldName);
        }

        EditorGUI.EndDisabledGroup();

        if (isFull)
        {
            EditorGUILayout.HelpBox(
                $"All {enumType.Name} values have been added.",
                MessageType.Info
            );
        }
    }

    private void AddNextEnum(
        SerializedProperty listProp,
        Type enumType,
        string enumFieldName
    )
    {
        int index = listProp.arraySize;
        listProp.InsertArrayElementAtIndex(index);

        var element = listProp.GetArrayElementAtIndex(index);
        var enumProp = element.FindPropertyRelative(enumFieldName);
        var colorProp = element.FindPropertyRelative("color");

        int enumCount = Enum.GetValues(enumType).Length;

        if (index == 0)
        {
            enumProp.enumValueIndex = 0;
        }
        else
        {
            var prev = listProp.GetArrayElementAtIndex(index - 1);
            int prevIndex = prev.FindPropertyRelative(enumFieldName).enumValueIndex;

            enumProp.enumValueIndex = Mathf.Clamp(
                prevIndex + 1,
                0,
                enumCount - 1
            );
        }

        colorProp.colorValue = Color.white;
    }
}

#endif
