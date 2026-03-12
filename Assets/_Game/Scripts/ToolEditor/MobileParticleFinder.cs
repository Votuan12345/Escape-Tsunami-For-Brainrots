#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MobileParticleFinder : EditorWindow
{
    private string _searchFolder = "Assets/VFX";
    private Vector2 _scroll;
    private List<MaterialResult> _results = new();
    private bool _searched = false;

    private struct MaterialResult
    {
        public string Path;
        public string ShaderName;
        public Material Mat;
    }

    [MenuItem("Tools/Mobile Particle Finder")]
    public static void Open()
    {
        GetWindow<MobileParticleFinder>("Mobile Particle Finder");
    }

    private void OnGUI()
    {
        GUILayout.Label("Tìm Material dùng Mobile/Particles", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        // Folder picker
        EditorGUILayout.BeginHorizontal();
        _searchFolder = EditorGUILayout.TextField("Thư mục:", _searchFolder);
        if (GUILayout.Button("Browse", GUILayout.Width(60)))
        {
            var selected = EditorUtility.OpenFolderPanel("Chọn thư mục", "Assets", "");
            if (!string.IsNullOrEmpty(selected))
            {
                // Convert absolute → relative path
                if (selected.StartsWith(Application.dataPath))
                    _searchFolder = "Assets" + selected.Substring(Application.dataPath.Length);
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(6);

        if (GUILayout.Button("🔍 Tìm kiếm", GUILayout.Height(30)))
            Search();

        EditorGUILayout.Space(6);

        if (_searched)
        {
            if (_results.Count == 0)
            {
                EditorGUILayout.HelpBox("✅ Không tìm thấy material nào dùng Mobile/Particles!", MessageType.Info);
            }
            else
            {
                EditorGUILayout.LabelField($"Tìm thấy {_results.Count} material:", EditorStyles.boldLabel);
                EditorGUILayout.Space(4);

                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                foreach (var r in _results)
                {
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginHorizontal();

                    // Click để highlight trong Project window
                    if (GUILayout.Button("Select", GUILayout.Width(55)))
                    {
                        Selection.activeObject = r.Mat;
                        EditorGUIUtility.PingObject(r.Mat);
                    }

                    EditorGUILayout.BeginVertical();
                    EditorGUILayout.LabelField(r.Path, EditorStyles.miniLabel);
                    EditorGUILayout.LabelField($"Shader: {r.ShaderName}", EditorStyles.miniLabel);
                    EditorGUILayout.EndVertical();

                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                }
                EditorGUILayout.EndScrollView();

                EditorGUILayout.Space(6);

                // Upgrade tất cả
                GUI.backgroundColor = new Color(0.4f, 0.8f, 0.4f);
                if (GUILayout.Button("⚡ Upgrade tất cả → URP/Particles/Unlit", GUILayout.Height(30)))
                    UpgradeAll();
                GUI.backgroundColor = Color.white;
            }
        }
    }

    private void Search()
    {
        _results.Clear();
        _searched = true;

        if (!AssetDatabase.IsValidFolder(_searchFolder))
        {
            EditorUtility.DisplayDialog("Lỗi", $"Thư mục không hợp lệ:\n{_searchFolder}", "OK");
            return;
        }

        var guids = AssetDatabase.FindAssets("t:Material", new[] { _searchFolder });

        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null || mat.shader == null) continue;

            if (mat.shader.name.StartsWith("Mobile/Particles"))
            {
                _results.Add(new MaterialResult
                {
                    Path = path,
                    ShaderName = mat.shader.name,
                    Mat = mat
                });
            }
        }
    }

    private void UpgradeAll()
    {
        var urpShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (urpShader == null)
        {
            EditorUtility.DisplayDialog("Lỗi", "Không tìm thấy URP shader. Hãy chắc chắn đã cài URP package.", "OK");
            return;
        }

        foreach (var r in _results)
        {
            r.Mat.shader = urpShader;
            EditorUtility.SetDirty(r.Mat);
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Xong!", $"Đã upgrade {_results.Count} materials.", "OK");

        // Refresh lại list
        Search();
    }
}
#endif