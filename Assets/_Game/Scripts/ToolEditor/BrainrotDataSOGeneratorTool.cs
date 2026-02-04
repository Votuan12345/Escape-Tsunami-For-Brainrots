#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Text.RegularExpressions;

public class BrainrotDataSOGeneratorTool : EditorWindow
{
    [Header("Save")]
    private string saveFolder = "Assets/_Game/Data/SO/BrainrotSO";

    [Header("Default Values")]
    private float lifeTimeSeconds = 120f;
    private float noiseRadius = 9f;
    private float weight = 10f;

    private static readonly Regex nameRegex =
        new(@"^(\d+)_([A-Za-z0-9]+)_([A-Za-z]+)$");

    [MenuItem("Tools/Brainrot/Create Brainrot Data SO")]
    public static void Open()
    {
        GetWindow<BrainrotDataSOGeneratorTool>("Brainrot Data SO Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Brainrot Data SO Generator", EditorStyles.boldLabel);

        saveFolder = EditorGUILayout.TextField("Save Folder", saveFolder);

        GUILayout.Space(5);
        GUILayout.Label("Default Stats", EditorStyles.boldLabel);

        lifeTimeSeconds = EditorGUILayout.FloatField("Life Time (s)", lifeTimeSeconds);
        noiseRadius = EditorGUILayout.FloatField("Noise Radius", noiseRadius);
        weight = EditorGUILayout.FloatField("Weight", weight);

        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "Select Brainrot prefabs in Project window.\n" +
            "Prefab name format: Stt_Name_Variant\n" +
            "Example: 1_NoobiniPizzanini_Normal",
            MessageType.Info
        );

        GUI.enabled = CanGenerate();

        if (GUILayout.Button("Generate Brainrot Data SO"))
        {
            Generate();
        }

        GUI.enabled = true;
    }

    private bool CanGenerate()
    {
        return
            AssetDatabase.IsValidFolder(saveFolder) &&
            Selection.objects.Length > 0;
    }

    private void Generate()
    {
        int created = 0;

        foreach (var obj in Selection.objects)
        {
            if (obj is not GameObject prefab)
                continue;

            var prefabPath = AssetDatabase.GetAssetPath(prefab);
            if (string.IsNullOrEmpty(prefabPath))
                continue;

            var controller = prefab.GetComponent<BrainrotController>();
            if (!controller)
            {
                Debug.LogError($"❌ Prefab '{prefab.name}' has no BrainrotController");
                continue;
            }

            if (!TryParseName(prefab.name,
                out int index,
                out string brainrotName,
                out BrainrotVariant variant))
            {
                Debug.LogError($"❌ Invalid prefab name format: {prefab.name}");
                continue;
            }

            string soName = $"{prefab.name}_DataSO";
            string soPath = Path.Combine(saveFolder, soName + ".asset");

            var dataSO = ScriptableObject.CreateInstance<BrainrotDataSO>();

            SetupDataSO(
                dataSO,
                index,
                brainrotName,
                variant,
                controller
            );

            AssetDatabase.CreateAsset(dataSO, soPath);

            // Assign back to controller
            AssignDataToController(controller, dataSO);

            EditorUtility.SetDirty(dataSO);
            EditorUtility.SetDirty(controller);

            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"✅ Created {created} BrainrotDataSO");
    }

    private bool TryParseName(
        string prefabName,
        out int index,
        out string brainrotName,
        out BrainrotVariant variant)
    {
        index = 0;
        brainrotName = null;
        variant = BrainrotVariant.Normal;

        var match = nameRegex.Match(prefabName);
        if (!match.Success)
            return false;

        index = int.Parse(match.Groups[1].Value);
        brainrotName = match.Groups[2].Value;

        if (!System.Enum.TryParse(match.Groups[3].Value, out variant))
            return false;

        return true;
    }

    private void SetupDataSO(
        BrainrotDataSO so,
        int index,
        string brainrotName,
        BrainrotVariant variant,
        BrainrotController prefab)
    {
        var serialized = new SerializedObject(so);

        serialized.FindProperty("id").stringValue =
            $"{index}{brainrotName[0]}";

        string displayName =
            variant == BrainrotVariant.Normal
                ? brainrotName
                : $"{brainrotName}_{variant}";

        serialized.FindProperty("displayName").stringValue = displayName;


        serialized.FindProperty("variant").enumValueIndex =
            (int)variant;

        serialized.FindProperty("prefab").objectReferenceValue =
            prefab;

        serialized.FindProperty("lifeTimeSeconds").floatValue =
            lifeTimeSeconds;

        serialized.FindProperty("noiseRadius").floatValue =
            noiseRadius;

        serialized.FindProperty("weight").floatValue =
            weight;

        serialized.ApplyModifiedProperties();
    }

    private void AssignDataToController(
        BrainrotController controller,
        BrainrotDataSO dataSO)
    {
        var serialized = new SerializedObject(controller);
        var prop = serialized.FindProperty("BrainrotDataSO");

        if (prop == null)
        {
            Debug.LogError(
                $"❌ BrainrotController on '{controller.name}' has no field 'BrainrotDataSO'");
            return;
        }

        prop.objectReferenceValue = dataSO;
        serialized.ApplyModifiedProperties();
    }
}
#endif
