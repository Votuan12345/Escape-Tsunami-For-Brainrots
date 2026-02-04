//#if UNITY_EDITOR
//using UnityEditor;
//using UnityEngine;
//using System.Collections.Generic;
//using System.Reflection;

//public class BatchLODGeneratorTool : EditorWindow
//{
//    //private readonly List<LODGeneratorHelper> helpers = new();

//    [MenuItem("Tools/LOD/Batch LOD Generator")]
//    public static void Open()
//    {
//        GetWindow<BatchLODGeneratorTool>("Batch LOD Generator");
//    }

//    private void OnSelectionChange()
//    {
//        CollectHelpers();
//        Repaint();
//    }

//    private void OnGUI()
//    {
//        EditorGUILayout.LabelField("Selected LODGeneratorHelpers", EditorStyles.boldLabel);
//        EditorGUILayout.LabelField($"Found: {helpers.Count}");

//        if (helpers.Count == 0)
//        {
//            EditorGUILayout.HelpBox(
//                "Select GameObjects or Prefabs that contain children with LODGeneratorHelper.",
//                MessageType.Info);
//            return;
//        }

//        int canGenerate = 0;
//        int canDestroy = 0;

//        foreach (var h in helpers)
//        {
//            if (h == null) continue;

//            bool hasLODGroup = h.GetComponent<LODGroup>() != null;
//            if (hasLODGroup) canDestroy++;
//            else canGenerate++;
//        }

//        EditorGUILayout.Space();

//        if (canGenerate > 0)
//        {
//            if (GUILayout.Button($"Generate LODs ({canGenerate})"))
//            {
//                GenerateLODs();
//            }
//        }

//        if (canDestroy > 0)
//        {
//            if (GUILayout.Button($"Destroy LODs ({canDestroy})"))
//            {
//                DestroyLODs();
//            }
//        }
//    }

//    private void CollectHelpers()
//    {
//        helpers.Clear();

//        foreach (var obj in Selection.objects)
//        {
//            GameObject go = null;

//            if (obj is GameObject g)
//                go = g;
//            else
//            {
//                var path = AssetDatabase.GetAssetPath(obj);
//                if (!string.IsNullOrEmpty(path))
//                    go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
//            }

//            if (go == null) continue;

//            helpers.AddRange(go.GetComponentsInChildren<LODGeneratorHelper>(true));
//        }
//    }

//    private static MethodInfo generateMethod;
//    private static MethodInfo destroyMethod;

//    private static void CacheMethods()
//    {
//        if (generateMethod != null) return;

//        var lodGeneratorType = typeof(LODGenerator);

//        generateMethod = lodGeneratorType.GetMethod(
//            "GenerateLODs",
//            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
//            null,
//            new[] { typeof(LODGeneratorHelper) },
//            null
//        );

//        destroyMethod = lodGeneratorType.GetMethod(
//            "DestroyLODs",
//            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
//            null,
//            new[] { typeof(LODGeneratorHelper) },
//            null
//        );

//        if (generateMethod == null || destroyMethod == null)
//        {
//            Debug.LogError("LODGenerator methods not found. UnityMeshSimplifier version changed?");
//        }
//    }

//    private void GenerateLODs()
//    {
//        CacheMethods();

//        foreach (var h in helpers)
//        {
//            if (h == null) continue;
//            if (h.GetComponent<LODGroup>() != null) continue;

//            Undo.RegisterFullObjectHierarchyUndo(h.gameObject, "Generate LODs");
//            generateMethod.Invoke(null, new object[] { h });
//            EditorUtility.SetDirty(h.gameObject);
//        }
//    }

//    private static void CacheDestroyMethod()
//    {
//        if (destroyMethod != null) return;

//        var lodGeneratorType = typeof(LODGenerator);

//        destroyMethod = lodGeneratorType.GetMethod(
//            "DestroyLODs",
//            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
//            null,
//            new[] { typeof(LODGeneratorHelper) },
//            null
//        );

//        if (destroyMethod == null)
//        {
//            Debug.LogError("DestroyLODs not found. UnityMeshSimplifier version mismatch?");
//        }
//    }

//    private void DestroyLODs()
//    {
//        CacheDestroyMethod();
//        if (destroyMethod == null) return;

//        foreach (var h in helpers)
//        {
//            if (h == null) continue;
//            if (h.GetComponent<LODGroup>() == null) continue;

//            Undo.RegisterFullObjectHierarchyUndo(h.gameObject, "Destroy LODs");
//            destroyMethod.Invoke(null, new object[] { h });
//            EditorUtility.SetDirty(h.gameObject);
//        }
//    }
//}

//#endif