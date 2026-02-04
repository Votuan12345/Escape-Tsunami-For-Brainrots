#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(InventoryDataSO))]
public class InventoryDataSOEditor : Editor
{
    private SerializedProperty id;
    private SerializedProperty type;
    private SerializedProperty icon;
    private SerializedProperty background;
    private SerializedProperty adsToUnlock;
    private SerializedProperty buff;
    private SerializedProperty petVisual;
    private SerializedProperty weaponVisual;

    private void OnEnable()
    {
        id = serializedObject.FindProperty("id");
        type = serializedObject.FindProperty("type");
        icon = serializedObject.FindProperty("icon");
        background = serializedObject.FindProperty("background");
        adsToUnlock = serializedObject.FindProperty("adsToUnlock");
        buff = serializedObject.FindProperty("buff");
        petVisual = serializedObject.FindProperty("petVisual");
        weaponVisual = serializedObject.FindProperty("weaponVisual");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Header Identity
        EditorGUILayout.LabelField("Identity", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(id);
        EditorGUILayout.PropertyField(type);
        EditorGUILayout.Space();

        // Header Visual
        EditorGUILayout.LabelField("Visual", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(icon);
        EditorGUILayout.PropertyField(background);
        EditorGUILayout.Space();

        // Header Unlock
        EditorGUILayout.LabelField("Unlock", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(adsToUnlock, new GUIContent("Ads To Unlock", "Number of ad views required to unlock. If it's 0, it's free."));
        EditorGUILayout.Space();

        // Header Buff
        EditorGUILayout.LabelField("Buff", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(buff);
        EditorGUILayout.Space();

        InventoryType currentType = (InventoryType)type.enumValueIndex;

        switch (currentType)
        {
            case InventoryType.Pet:
                EditorGUILayout.LabelField("Pet Visual", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(petVisual);
                break;

            case InventoryType.Weapon:
                EditorGUILayout.LabelField("Weapon Visual", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(weaponVisual);
                break;

            case InventoryType.Vehicle:
                break;
        }

        serializedObject.ApplyModifiedProperties();
    }
}
#endif