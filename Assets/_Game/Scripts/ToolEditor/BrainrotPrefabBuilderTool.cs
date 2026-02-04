#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

public class BrainrotPrefabBuilderTool : EditorWindow
{
    [Header("Save")]
    private string prefabSaveFolder = "Assets/_Game/Prefabs/BrainrotItem/BrainrotItem new";

    [Header("Required Prefabs")]
    private GameObject brainrotMapDetectorPrefab;
    private GameObject modelContainerPrefab;
    private GameObject viewPrefab;

    [Header("Root Settings")]
    private string rootTag = "Untagged";
    private int rootLayer = 0;

    [Header("Root Components")]
    private Vector3 capsuleCenter = new Vector3(0f, 2.26f, 0f);
    private float capsuleRadius = 4.42f;
    private float capsuleHeight = 5.68f;
    private int capsuleDirection = 1; // Y axis

    [MenuItem("Tools/Brainrot/Build Brainrot Prefabs")]
    public static void Open()
    {
        GetWindow<BrainrotPrefabBuilderTool>("Brainrot Prefab Builder");
    }

    private void OnGUI()
    {
        GUILayout.Label("Brainrot Prefab Builder", EditorStyles.boldLabel);

        prefabSaveFolder = EditorGUILayout.TextField("Prefab Save Folder", prefabSaveFolder);

        GUILayout.Space(5);
        GUILayout.Label("Base Prefabs", EditorStyles.boldLabel);

        brainrotMapDetectorPrefab = (GameObject)EditorGUILayout.ObjectField(
            "BrainrotMapDetector",
            brainrotMapDetectorPrefab,
            typeof(GameObject),
            false
        );

        modelContainerPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Model Container",
            modelContainerPrefab,
            typeof(GameObject),
            false
        );

        viewPrefab = (GameObject)EditorGUILayout.ObjectField(
            "View",
            viewPrefab,
            typeof(GameObject),
            false
        );

        GUILayout.Space(5);
        GUILayout.Label("Capsule Collider (Root)", EditorStyles.boldLabel);

        capsuleCenter = EditorGUILayout.Vector3Field("Center", capsuleCenter);
        capsuleRadius = EditorGUILayout.FloatField("Radius", capsuleRadius);
        capsuleHeight = EditorGUILayout.FloatField("Height", capsuleHeight);
        capsuleDirection = EditorGUILayout.IntSlider("Direction (0=X,1=Y,2=Z)", capsuleDirection, 0, 2);

        GUILayout.Space(5);
        GUILayout.Label("Root Settings", EditorStyles.boldLabel);

        rootTag = EditorGUILayout.TagField("Root Tag", rootTag);
        rootLayer = EditorGUILayout.LayerField("Root Layer", rootLayer);

        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "Select model FBX prefabs in Project window, then click Build.\n" +
            "Supports multi-selection (Ctrl / Shift).",
            MessageType.Info
        );

        GUI.enabled = CanBuild();

        if (GUILayout.Button("Build Prefabs From Selection"))
        {
            BuildPrefabsFromSelection();
        }

        GUI.enabled = true;
    }

    private bool CanBuild()
    {
        return
            AssetDatabase.IsValidFolder(prefabSaveFolder) &&
            brainrotMapDetectorPrefab &&
            modelContainerPrefab &&
            viewPrefab &&
            Selection.objects.Length > 0;
    }

    private void BuildPrefabsFromSelection()
    {
        var selectedObjects = Selection.objects;

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Build Brainrot Prefabs");

        int createdCount = 0;

        foreach (var obj in selectedObjects)
        {
            if (obj is not GameObject modelPrefab)
                continue;

            string assetPath = AssetDatabase.GetAssetPath(modelPrefab);
            if (string.IsNullOrEmpty(assetPath))
                continue; // skip scene objects

            string prefabName = GetPrefabName(modelPrefab.name);
            string prefabPath = Path.Combine(prefabSaveFolder, prefabName + ".prefab");

            // Root (TEMP)
            var root = new GameObject(prefabName);

            // SET TAG & LAYER (ROOT ONLY)
            root.tag = rootTag;
            root.layer = rootLayer;

            // Capsule Collider
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.center = capsuleCenter;
            capsule.radius = capsuleRadius;
            capsule.height = capsuleHeight;
            capsule.direction = capsuleDirection;

            // BrainrotController
            var controller = root.AddComponent<BrainrotController>();

            // BrainrotMapDetector
            InstantiateAsChild(brainrotMapDetectorPrefab, root.transform);

            // Model container
            var modelContainer = InstantiateAsChild(modelContainerPrefab, root.transform);

            // Model FBX (KEEP PREFAB LINK)
            PrefabUtility.InstantiatePrefab(modelPrefab, modelContainer.transform);

            // View
            InstantiateAsChild(viewPrefab, root.transform);

            controller.FindRef();

            EditorUtility.SetDirty(controller);

            // Save prefab
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            DestroyImmediate(root);

            createdCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"BrainrotPrefabBuilder: Created {createdCount} prefabs.");
    }

    private GameObject InstantiateAsChild(GameObject prefab, Transform parent)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.SetParent(parent, false);
        return instance;
    }

    private string GetPrefabName(string modelName)
    {
        const string suffix = "_model";

        if (modelName.Length >= suffix.Length &&
            modelName.EndsWith(suffix, System.StringComparison.OrdinalIgnoreCase))
        {
            return modelName.Substring(0, modelName.Length - suffix.Length);
        }

        return modelName;
    }
}
#endif
