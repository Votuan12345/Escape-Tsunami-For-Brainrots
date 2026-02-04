#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class BrainrotNameNormalizerTool
{
    [MenuItem("Tools/Brainrot/Normalize Selected Names")]
    private static void NormalizeSelectedNames()
    {
        var selected = Selection.objects;
        if (selected == null || selected.Length == 0)
        {
            Debug.LogWarning("No objects selected.");
            return;
        }

        int renamedCount = 0;
        int skippedCount = 0;

        foreach (var obj in selected)
        {
            // ===== CASE 1: ASSET (Prefab / FBX) =====
            string assetPath = AssetDatabase.GetAssetPath(obj);
            if (!string.IsNullOrEmpty(assetPath))
            {
                string oldName = obj.name;
                if (!TryNormalizeName(oldName, out string newName, out string error))
                {
                    Debug.LogWarning($"[Skip] {oldName}: {error}");
                    skippedCount++;
                    continue;
                }

                if (oldName == newName)
                {
                    Debug.Log($"[Already Correct] {oldName}");
                    continue;
                }

                string result = AssetDatabase.RenameAsset(assetPath, newName);
                if (string.IsNullOrEmpty(result))
                {
                    renamedCount++;
                    Debug.Log($"[Asset Renamed] {oldName} → {newName}");
                }
                else
                {
                    Debug.LogError($"[Rename Failed] {oldName}: {result}");
                }
                continue;
            }

            // ===== CASE 2: SCENE OBJECT =====
            if (obj is GameObject go)
            {
                string oldName = go.name;
                if (!TryNormalizeName(oldName, out string newName, out string error))
                {
                    Debug.LogWarning($"[Skip] {oldName}: {error}", go);
                    skippedCount++;
                    continue;
                }

                if (oldName == newName)
                {
                    Debug.Log($"[Already Correct] {oldName}", go);
                    continue;
                }

                Undo.RecordObject(go, "Normalize Brainrot Name");
                go.name = newName;
                renamedCount++;
                Debug.Log($"[Scene Renamed] {oldName} → {newName}", go);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"<b>Normalize Complete:</b> {renamedCount} renamed, {skippedCount} skipped.");
    }

    /// <summary>
    /// Normalize name to format: stt_name_variant[_model]
    /// Examples:
    /// - "1_brain_rot_common_Model" → "1_brainrot_common_model"
    /// - "2_skibidi toilet_rare_model" → "2_skibiditoilet_rare_model"
    /// </summary>
    private static bool TryNormalizeName(string originalName, out string normalizedName, out string error)
    {
        normalizedName = originalName;
        error = null;

        if (string.IsNullOrWhiteSpace(originalName))
        {
            error = "Name is empty";
            return false;
        }

        // 1. Detect & extract _model suffix (case-insensitive)
        bool hasModelSuffix = originalName.EndsWith("_model", StringComparison.OrdinalIgnoreCase) ||
                              originalName.EndsWith("_Model", StringComparison.Ordinal);

        string workingName = originalName;
        if (hasModelSuffix)
        {
            // Remove last 6 chars (_model or _Model)
            workingName = originalName.Substring(0, originalName.Length - 6);
        }

        // 2. Split by underscore
        var parts = workingName.Split('_');

        if (parts.Length < 3)
        {
            error = $"Invalid format. Expected: stt_name_variant[_model]. Got {parts.Length} parts.";
            return false;
        }

        // 3. Extract STT (first part)
        string sttPart = parts[0].Trim();
        if (!int.TryParse(sttPart, out int stt))
        {
            error = $"STT '{sttPart}' is not a valid number";
            return false;
        }

        // 4. Extract Variant (last part)
        string variantPart = parts[^1].Trim();
        if (!Enum.TryParse<BrainrotVariant>(variantPart, true, out var variant))
        {
            error = $"Variant '{variantPart}' is invalid. Expected: {string.Join(", ", Enum.GetNames(typeof(BrainrotVariant)))}";
            return false;
        }

        // 5. Extract Name (everything between STT and Variant)
        // Join all middle parts and clean
        var nameParts = parts.Skip(1).Take(parts.Length - 2);
        string rawName = string.Join("_", nameParts);

        // Clean name: remove spaces, special chars, keep only alphanumeric
        string cleanName = CleanName(rawName);

        if (string.IsNullOrEmpty(cleanName))
        {
            error = "Name part is empty after cleaning";
            return false;
        }

        // 6. Build normalized name: stt_cleanname_variant[_model]
        normalizedName = $"{stt}_{cleanName}_{variant.ToString().ToLower()}";

        if (hasModelSuffix)
        {
            normalizedName += "_model";
        }

        return true;
    }

    /// <summary>
    /// Clean name: remove spaces, underscores, special chars
    /// Keep only letters and digits
    /// </summary>
    private static string CleanName(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Remove all non-alphanumeric characters (including spaces and underscores)
        string cleaned = Regex.Replace(input, @"[^a-zA-Z0-9]", "");

        return cleaned.ToLower();
    }

    // ===== VALIDATION MENU (Test without renaming) =====
    [MenuItem("Tools/Brainrot/Validate Selected Names (Dry Run)")]
    private static void ValidateSelectedNames()
    {
        var selected = Selection.objects;
        if (selected == null || selected.Length == 0)
        {
            Debug.LogWarning("No objects selected.");
            return;
        }

        int validCount = 0;
        int invalidCount = 0;

        Debug.Log("=== DRY RUN: Validation Only ===\n");

        foreach (var obj in selected)
        {
            string name = obj.name;

            if (TryNormalizeName(name, out string normalized, out string error))
            {
                if (name == normalized)
                {
                    Debug.Log($"✅ <color=green>[VALID]</color> {name}");
                    validCount++;
                }
                else
                {
                    Debug.Log($"⚠️ <color=yellow>[FIXABLE]</color> {name} → {normalized}");
                    validCount++;
                }
            }
            else
            {
                Debug.LogWarning($"❌ <color=red>[INVALID]</color> {name}\n   Reason: {error}");
                invalidCount++;
            }
        }

        Debug.Log($"\n<b>Validation Complete:</b> {validCount} valid/fixable, {invalidCount} invalid.");
    }
}
#endif