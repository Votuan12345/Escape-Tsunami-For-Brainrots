#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Linq;

public class BrainrotBatchBalanceTool : EditorWindow
{
    // ===== Base values =====
    private float basePrice = 3;
    private float baseMoneyPerSecond = 1;
    private float baseWeight = 10;

    private float noiseRadius = 9;
    private BrainrotRarity rarity = BrainrotRarity.Common;

    // ===== Step values =====
    private float priceStep = 3;
    private float moneyPerSecondStep = 1;
    private float weightStep = 5;

    [MenuItem("Tools/Brainrot/Batch Balance Tool")]
    public static void Open()
    {
        GetWindow<BrainrotBatchBalanceTool>("Brainrot Batch Balance");
    }

    private void OnGUI()
    {
        GUILayout.Label("Brainrot Batch Balance Tool", EditorStyles.boldLabel);

        GUILayout.Space(8);
        DrawBaseSection();

        GUILayout.Space(8);
        DrawStepSection();

        GUILayout.Space(12);

        if (GUILayout.Button("Apply To Selected Brainrot SO", GUILayout.Height(30)))
        {
            Apply();
        }
    }

    private void DrawBaseSection()
    {
        GUILayout.Label("Base Values (First Brainrot)", EditorStyles.boldLabel);

        basePrice = EditorGUILayout.FloatField("Base Price", basePrice);
        baseMoneyPerSecond = EditorGUILayout.FloatField("Money / Second", baseMoneyPerSecond);
        baseWeight = EditorGUILayout.FloatField("Weight", baseWeight);

        noiseRadius = EditorGUILayout.FloatField("Noise Radius", noiseRadius);
        rarity = (BrainrotRarity)EditorGUILayout.EnumPopup("Rarity", rarity);
    }

    private void DrawStepSection()
    {
        GUILayout.Label("Step Between Brainrots", EditorStyles.boldLabel);

        priceStep = EditorGUILayout.FloatField("Price Step", priceStep);
        moneyPerSecondStep = EditorGUILayout.FloatField("Money / Second Step", moneyPerSecondStep);
        weightStep = EditorGUILayout.FloatField("Weight Step", weightStep);
    }

    private void Apply()
    {
        var selected = Selection.objects
            .OfType<BrainrotDataSO>()
            .ToArray();

        if (selected.Length == 0)
        {
            Debug.LogWarning("No BrainrotDataSO selected.");
            return;
        }

        Undo.RecordObjects(selected, "Batch Balance Brainrot");

        int lastIndex = selected.Length - 1;

        for (int i = 0; i < selected.Length; i++)
        {
            var so = selected[i];

            int offset = 0;

            if (i == lastIndex)
                offset += 1;

            float price =
                basePrice + priceStep * (i + offset);

            float mps =
                baseMoneyPerSecond + moneyPerSecondStep * (i + offset);

            float weight =
                baseWeight + weightStep * (i + offset);

            so.SetEconomy(
                price,
                mps,
                Mathf.RoundToInt(mps + 5)
            );

            so.SetStats(
                weight,
                noiseRadius
            );

            so.SetRarity(rarity);

            EditorUtility.SetDirty(so);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Balanced {selected.Length} BrainrotDataSO");
    }
}

#endif