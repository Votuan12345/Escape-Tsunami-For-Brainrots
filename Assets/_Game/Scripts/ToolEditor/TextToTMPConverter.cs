#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public class TextToTMPConverter : EditorWindow
{
    private DefaultAsset outputFolder;

    [MenuItem("Tools/TextMeshPro/Multi Font Text → TMP")]
    public static void Open()
    {
        GetWindow<TextToTMPConverter>("Text → TMP (Multi Font)");
    }

    private void OnGUI()
    {
        GUILayout.Label("Convert Legacy Text to TextMeshProUGUI", EditorStyles.boldLabel);

        EditorGUILayout.HelpBox(
            "• Select one or more Font assets in Project window (Ctrl / Ctrl+A)\n" +
            "• Select GameObjects with Text in Hierarchy\n" +
            "• TMP Font Asset will be created per selected Font",
            MessageType.Info
        );

        GUILayout.Space(10);

        outputFolder = (DefaultAsset)EditorGUILayout.ObjectField(
            "Output TMP Folder",
            outputFolder,
            typeof(DefaultAsset),
            false
        );

        GUILayout.Space(10);

        if (GUILayout.Button("Convert Selected Text"))
        {
            ConvertSelected();
        }
    }

    private void ConvertSelected()
    {
        if (outputFolder == null)
        {
            EditorUtility.DisplayDialog("Missing Folder", "Please select an output folder.", "OK");
            return;
        }

        string folderPath = AssetDatabase.GetAssetPath(outputFolder);
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            EditorUtility.DisplayDialog("Invalid Folder", "Output path is not a folder.", "OK");
            return;
        }

        Dictionary<Font, TMP_FontAsset> fontMap = CreateTMPFonts(folderPath);
        if (fontMap.Count == 0)
            return;

        int convertedCount = 0;

        foreach (var go in Selection.gameObjects)
        {
            var text = go.GetComponent<Text>();
            if (text == null)
                continue;

            if (!fontMap.TryGetValue(text.font, out TMP_FontAsset tmpFont))
                continue;

            Undo.RecordObject(go, "Convert Text To TMP");

            // Backup values
            string content = text.text;
            Color color = text.color;
            int fontSize = text.fontSize;
            TextAnchor alignment = text.alignment;
            bool raycast = text.raycastTarget;

            DestroyImmediate(text, true);

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.font = tmpFont;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.raycastTarget = raycast;
            tmp.alignment = ConvertAlignment(alignment);

            FixTMPMaterial(tmp);

            convertedCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"✅ Converted {convertedCount} Text components to TextMeshProUGUI");
    }

    private Dictionary<Font, TMP_FontAsset> CreateTMPFonts(string folderPath)
    {
        var map = new Dictionary<Font, TMP_FontAsset>();

        foreach (var obj in Selection.objects)
        {
            if (obj is not Font font)
                continue;

            if (map.ContainsKey(font))
                continue;

            string fontName = font.name;
            string assetPath = Path.Combine(folderPath, $"{fontName}_TMP.asset");

            TMP_FontAsset tmpFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);

            if (tmpFont == null)
            {
                // 1. Create font asset
                tmpFont = TMP_FontAsset.CreateFontAsset(
                    font,
                    90,
                    9,
                    GlyphRenderMode.SDFAA,
                    1024,
                    1024
                );

                // 2. Set STATIC to force atlas bake
                tmpFont.atlasPopulationMode = AtlasPopulationMode.Static;

                // 3. Create asset first
                AssetDatabase.CreateAsset(tmpFont, assetPath);

                // 4. FORCE TMP TO BUILD ATLAS
                tmpFont.ReadFontAssetDefinition();

                // 5. Save atlas texture
                if (tmpFont.atlasTextures != null && tmpFont.atlasTextures.Length > 0)
                {
                    foreach (var atlas in tmpFont.atlasTextures)
                    {
                        if (atlas != null)
                        {
                            atlas.name = $"{fontName}_Atlas";
                            AssetDatabase.AddObjectToAsset(atlas, tmpFont);
                        }
                    }
                }

                // 6. Save material
                if (tmpFont.material != null)
                {
                    tmpFont.material.shader =
                        Shader.Find("TextMeshPro/Distance Field Overlay");

                    tmpFont.material.name = $"{fontName}_Material";
                    AssetDatabase.AddObjectToAsset(tmpFont.material, tmpFont);
                }

                EditorUtility.SetDirty(tmpFont);
            }

            map.Add(font, tmpFont);
        }

        if (map.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "No Font Selected",
                "Please select one or more Font assets in Project window.",
                "OK"
            );
        }

        return map;
    }


    // ===================== FIX MATERIAL (KHÔNG TẠO INSTANCE) =====================
    private static void FixTMPMaterial(TextMeshProUGUI tmp)
    {
        var mat = tmp.font.material;
        mat.shader = Shader.Find("TextMeshPro/Distance Field Overlay");
        tmp.fontMaterial = mat;
    }

    private static TextAlignmentOptions ConvertAlignment(TextAnchor anchor)
    {
        return anchor switch
        {
            TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft,
            TextAnchor.UpperCenter => TextAlignmentOptions.Top,
            TextAnchor.UpperRight => TextAlignmentOptions.TopRight,

            TextAnchor.MiddleLeft => TextAlignmentOptions.Left,
            TextAnchor.MiddleCenter => TextAlignmentOptions.Center,
            TextAnchor.MiddleRight => TextAlignmentOptions.Right,

            TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft,
            TextAnchor.LowerCenter => TextAlignmentOptions.Bottom,
            TextAnchor.LowerRight => TextAlignmentOptions.BottomRight,

            _ => TextAlignmentOptions.Center
        };
    }
}
#endif
