using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "StrengthConfigs", menuName = "DataConfig/Strength")]
public class StrengthConfigs : ScriptableObject
{
    public List<StrengthLevel> StrengthLevels = new List<StrengthLevel>();

    private Dictionary<int, StrengthLevel> _levelDict;

    private void InitializeDictionary()
    {
        if (_levelDict == null || _levelDict.Count != StrengthLevels.Count)
        {
            _levelDict = new Dictionary<int, StrengthLevel>();
            foreach (var strengthLevel in StrengthLevels)
            {
                if (strengthLevel != null)
                {
                    _levelDict[strengthLevel.level] = strengthLevel;
                }
            }
        }
    }

    public StrengthLevel GetByLevel(int level)
    {
        InitializeDictionary();
        return _levelDict.TryGetValue(level, out var strengthLevel) ? strengthLevel : null;
    }

    public StrengthLevel GetByLevelDirect(int level)
    {
        int index = level - 1;
        if (index >= 0 && index < StrengthLevels.Count)
        {
            return StrengthLevels[index];
        }
        return null;
    }

    public int GetPriceByLevel(int level)
    {
        var strengthLevel = GetByLevelDirect(level);

        if (strengthLevel != null)
        {
            return strengthLevel.sprice;
        }

        if (StrengthLevels.Count == 0)
            return 0;

        var lastLevel = StrengthLevels[StrengthLevels.Count - 1];
        int lastLevelNumber = lastLevel.level;
        int lastPrice = lastLevel.sprice;

        int currentPrice = lastPrice;

        for (int i = lastLevelNumber + 1; i <= level; i++)
        {
            int increment = GetIncrementForPrice(currentPrice);
            currentPrice += increment;
        }

        return currentPrice;
    }

    private int GetIncrementForPrice(int currentPrice)
    {
        if (currentPrice < 1000)
            return 50;
        else if (currentPrice < 10000)
            return 500;
        else if (currentPrice < 100000)
            return 5000;
        else if (currentPrice < 1000000)
            return 50000;
        else if (currentPrice < 5000000)
            return 100000;
        else if (currentPrice < 10000000)
            return 500000;
        else if (currentPrice < 100000000)
            return 3000000;
        else
            return 20000000;
    }
#if UNITY_EDITOR

    private void OnValidate()
    {
        UpdateLevels();
    }

    private void UpdateLevels()
    {
        if (StrengthLevels == null) return;

        for (int i = 0; i < StrengthLevels.Count; i++)
        {
            if (StrengthLevels[i] != null)
            {
                StrengthLevels[i].level = i + 1;
            }
        }
    }
#endif
}

[System.Serializable]
public class StrengthLevel
{
    [ReadOnly]
    public int level = 1;
    public int sprice;
}

#if UNITY_EDITOR
[CustomEditor(typeof(StrengthConfigs))]
public class StrengthConfigsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        StrengthConfigs config = (StrengthConfigs)target;

        EditorGUILayout.Space();


        if (GUILayout.Button("Add New Level", GUILayout.Height(30)))
        {
            Undo.RecordObject(config, "Add New Level");

            int newLevel = config.StrengthLevels.Count + 1;
            config.StrengthLevels.Add(new StrengthLevel
            {
                level = newLevel,
                sprice = 0
            });

            EditorUtility.SetDirty(config);
        }

        if (config.StrengthLevels.Count > 0)
        {
            if (GUILayout.Button("Remove Last Level", GUILayout.Height(25)))
            {
                Undo.RecordObject(config, "Remove Last Level");
                config.StrengthLevels.RemoveAt(config.StrengthLevels.Count - 1);
                EditorUtility.SetDirty(config);
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox($"Total Levels: {config.StrengthLevels.Count}", MessageType.Info);
    }
}
#endif