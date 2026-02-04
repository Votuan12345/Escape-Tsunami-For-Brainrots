#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class TextureCompressorTool : EditorWindow
{
    private string selectedFolder = "Assets";

    [MenuItem("Tools/Texture Compressor")]
    public static void ShowWindow()
    {
        GetWindow<TextureCompressorTool>("Texture Compressor");
    }

    private void OnGUI()
    {
        GUILayout.Label("🧩 Texture Compressor Tool", EditorStyles.boldLabel);
        GUILayout.Space(8);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Folder:", GUILayout.Width(50));
        selectedFolder = EditorGUILayout.TextField(selectedFolder);
        if (GUILayout.Button("Browse", GUILayout.Width(70)))
        {
            string folder = EditorUtility.OpenFolderPanel("Select Folder", "Assets", "");
            if (!string.IsNullOrEmpty(folder))
            {
                if (folder.StartsWith(Application.dataPath))
                {
                    selectedFolder = "Assets" + folder.Substring(Application.dataPath.Length);
                }
                else
                {
                    EditorUtility.DisplayDialog("Invalid Folder", "Please select a folder inside the Assets directory.", "OK");
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(10);

        if (GUILayout.Button("Compress Textures", GUILayout.Height(30)))
        {
            CompressTextures(selectedFolder);
        }
    }

    private void CompressTextures(string folderPath)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });
        int processed = 0;
        int skipped = 0;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (tex == null) continue;

            try
            {
                int width = tex.width;
                int height = tex.height;

                var settings = new TextureImporterPlatformSettings
                {
                    name = "Android",
                    overridden = true
                };

                if (width % 4 == 0 && height % 4 == 0)
                {
                    settings.format = TextureImporterFormat.ETC2_RGBA8Crunched;
                }
                else
                {
                    settings.format = TextureImporterFormat.ASTC_8x8;
                }

                importer.SetPlatformTextureSettings(settings);
                importer.SaveAndReimport();

                Debug.Log($"✅ Compressed: {assetPath} ({width}x{height})");
                processed++;
            }
            catch
            {
                Debug.LogWarning($"⚠️ Skipped (unsupported format): {assetPath}");
                skipped++;
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"🎯 Done! Processed: {processed}, Skipped: {skipped}");
    }
}
#endif
