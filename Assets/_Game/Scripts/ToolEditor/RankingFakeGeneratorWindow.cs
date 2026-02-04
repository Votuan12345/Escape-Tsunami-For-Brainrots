#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class RankingFakeGeneratorWindow : EditorWindow
{
    [Header("Name Source")]
    [SerializeField] private TextAsset nameJson;

    [Header("Generate Settings")]
    private int totalFakeEntries = 999;
    private int minCup = 10;
    private int maxCup = 50000;

    [Header("Name Settings")]
    private List<string> _cachedNames;

    [Header("Flag Database")]
    [SerializeField] private FlagDatabase flagDatabase;

    [Header("Output")]
    private string outputPath = "Assets/_Game/Json/ranking_fake.json";

    private List<string> _cachedFlagIds;
    private TextAsset _lastNameJson;

    [MenuItem("Tools/Ranking/Fake Ranking Generator")]
    public static void Open()
    {
        GetWindow<RankingFakeGeneratorWindow>("Fake Ranking Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Fake Ranking Generator", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        totalFakeEntries = EditorGUILayout.IntField("Total Fake Entries", totalFakeEntries);
        minCup = EditorGUILayout.IntField("Min Cup", minCup);
        maxCup = EditorGUILayout.IntField("Max Cup", maxCup);

        EditorGUILayout.Space();
        nameJson = (TextAsset)EditorGUILayout.ObjectField(
            "Name JSON",
            nameJson,
            typeof(TextAsset),
            false
        );

        EditorGUILayout.Space();
        flagDatabase = (FlagDatabase)EditorGUILayout.ObjectField(
            "Flag Database",
            flagDatabase,
            typeof(FlagDatabase),
            false
        );

        EditorGUILayout.Space();
        outputPath = EditorGUILayout.TextField("Output Path", outputPath);

        if (EditorGUI.EndChangeCheck())
        {
            _cachedNames = null; // reset cache
        }

        bool canGenerate =
            flagDatabase != null &&
            GetFlagIds().Count > 0 &&
            GetNames().Count > 0;

        if (!canGenerate)
        {
            EditorGUILayout.HelpBox(
                "Please assign FlagDatabase and Name JSON (with at least 1 name).",
                MessageType.Warning
            );
        }

        GUI.enabled = canGenerate;

        if (GUILayout.Button("Generate JSON", GUILayout.Height(40)))
        {
            Generate();
        }

        GUI.enabled = true;
    }

    private List<string> GetFlagIds()
    {
        if (_cachedFlagIds != null)
            return _cachedFlagIds;

        _cachedFlagIds = new List<string>();

        if (flagDatabase == null)
            return _cachedFlagIds;

        var so = new SerializedObject(flagDatabase);
        var flagsProp = so.FindProperty("flags");

        for (int i = 0; i < flagsProp.arraySize; i++)
        {
            var entry = flagsProp.GetArrayElementAtIndex(i);
            var idProp = entry.FindPropertyRelative("id");

            if (!string.IsNullOrEmpty(idProp.stringValue))
                _cachedFlagIds.Add(idProp.stringValue);
        }

        return _cachedFlagIds;
    }

    private void Generate()
    {
        var list = new List<RankingEntry>();
        var flagIds = GetFlagIds();
        var names = GetNames();

        int nameCount = names.Count;

        for (int i = 0; i < totalFakeEntries; i++)
        {
            float t = totalFakeEntries <= 1 ? 0 : (float)i / (totalFakeEntries - 1);
            int cup = Mathf.RoundToInt(Mathf.Lerp(minCup, maxCup, t));

            string name = names[i % nameCount];

            var entry = new RankingEntry
            {
                name = name,
                flagId = flagIds[Random.Range(0, flagIds.Count)],
                cup = cup,
                isPlayer = false
            };

            list.Add(entry);
        }

        string json = JsonUtilityWrapper.ToJson(list, true);

        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(outputPath, json);

        AssetDatabase.Refresh();

        Debug.Log(
            $"✅ Fake ranking generated\n" +
            $"• Entries: {totalFakeEntries}\n" +
            $"• Names used: {names.Count}\n" +
            $"• Output: {outputPath}"
        );
    }

    private List<string> GetNames()
    {
        if (_cachedNames != null && _lastNameJson == nameJson)
            return _cachedNames;

        _cachedNames = new List<string>();
        _lastNameJson = nameJson;

        if (nameJson == null)
            return _cachedNames;

        var collection = JsonUtility.FromJson<RankingNameCollection>(nameJson.text);
        if (collection == null || collection.names == null)
            return _cachedNames;

        foreach (var n in collection.names)
        {
            if (!string.IsNullOrEmpty(n))
                _cachedNames.Add(n);
        }

        return _cachedNames;
    }

}

[System.Serializable]
public class RankingNameCollection
{
    public List<string> names = new();
}
#endif
