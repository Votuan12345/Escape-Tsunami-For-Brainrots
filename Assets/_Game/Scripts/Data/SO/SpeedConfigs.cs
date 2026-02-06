using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "SpeedConfigs", menuName = "DataConfig/Speed")]
public class SpeedConfigs : ScriptableObject
{
    public List<SpeedLevel> SpeedLevels = new List<SpeedLevel>();

    private Dictionary<int, SpeedLevel> _levelDict;

    private void InitializeDictionary()
    {
        if (_levelDict == null || _levelDict.Count != SpeedLevels.Count)
        {
            _levelDict = new Dictionary<int, SpeedLevel>();
            foreach (var level in SpeedLevels)
            {
                if (level != null)
                    _levelDict[level.level] = level;
            }
        }
    }

    // ================= QUERY =================

    public SpeedLevel GetByLevel(int level)
    {
        InitializeDictionary();
        return _levelDict.TryGetValue(level, out var speedLevel) ? speedLevel : null;
    }

    public SpeedLevel GetByLevelDirect(int level)
    {
        int index = level - 1;
        if (index >= 0 && index < SpeedLevels.Count)
            return SpeedLevels[index];

        return null;
    }

    // ================= PRICE =================

    public int GetPriceByLevel(int level)
    {
        var speedLevel = GetByLevelDirect(level);
        if (speedLevel != null)
            return speedLevel.price;

        if (SpeedLevels.Count == 0)
            return 0;

        var last = SpeedLevels[^1];
        int currentPrice = last.price;

        for (int i = last.level + 1; i <= level; i++)
        {
            currentPrice += GetIncrementForPrice(currentPrice);
        }

        return currentPrice;
    }

    private int GetIncrementForPrice(int currentPrice)
    {
        if (currentPrice < 1000)
            return 35;
        else if (currentPrice < 10000)
            return 350;
        else if (currentPrice < 100000)
            return 3500;
        else if (currentPrice < 1000000)
            return 35000;
        else if (currentPrice < 5000000)
            return 100000;
        else if (currentPrice < 10000000)
            return 350000;
        else if (currentPrice < 100000000)
            return 2500000;
        else
            return 15000000;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UpdateLevels();
    }

    private void UpdateLevels()
    {
        if (SpeedLevels == null) return;

        for (int i = 0; i < SpeedLevels.Count; i++)
        {
            if (SpeedLevels[i] != null)
                SpeedLevels[i].level = i + 1;
        }
    }
#endif
}

[System.Serializable]
public class SpeedLevel
{
    [ReadOnly]
    public int level = 1;

    [Tooltip("Speed upgrade price")]
    public int price;
}

#if UNITY_EDITOR
[CustomEditor(typeof(SpeedConfigs))]
public class SpeedConfigsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SpeedConfigs config = (SpeedConfigs)target;

        EditorGUILayout.Space();

        if (GUILayout.Button("Add New Level", GUILayout.Height(30)))
        {
            Undo.RecordObject(config, "Add Speed Level");

            int newLevel = config.SpeedLevels.Count + 1;
            config.SpeedLevels.Add(new SpeedLevel
            {
                level = newLevel,
                price = 0,
            });

            EditorUtility.SetDirty(config);
        }

        if (config.SpeedLevels.Count > 0)
        {
            if (GUILayout.Button("Remove Last Level", GUILayout.Height(25)))
            {
                Undo.RecordObject(config, "Remove Speed Level");
                config.SpeedLevels.RemoveAt(config.SpeedLevels.Count - 1);
                EditorUtility.SetDirty(config);
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox($"Total Speed Levels: {config.SpeedLevels.Count}", MessageType.Info);
    }
}
#endif
