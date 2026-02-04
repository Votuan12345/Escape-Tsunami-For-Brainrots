#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Linq;

public class AutoAssignLODRenderers
{
    [MenuItem("Tools/LOD/Auto Assign SkinnedMeshRenderers")]
    private static void AutoAssign()
    {
        var selectedObjects = Selection.objects;

        if (selectedObjects == null || selectedObjects.Length == 0)
        {
            Debug.LogWarning("[LOD Tool] No objects selected");
            return;
        }

        int success = 0;
        int failed = 0;

        foreach (var obj in selectedObjects)
        {
            // ===== CASE 1: GameObject trong Scene =====
            if (obj is GameObject sceneGO && !EditorUtility.IsPersistent(sceneGO))
            {
                if (ProcessGameObject(sceneGO))
                    success++;
                else
                    failed++;

                continue;
            }

            // ===== CASE 2: Prefab Asset =====
            var prefabPath = AssetDatabase.GetAssetPath(obj);
            if (!string.IsNullOrEmpty(prefabPath))
            {
                var prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);

                bool result = ProcessGameObject(prefabRoot);

                if (result)
                {
                    PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
                    success++;
                }
                else
                {
                    failed++;
                }

                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        Debug.Log($"[LOD Tool] Done! Success: {success}, Failed: {failed}");
    }

    private static bool ProcessGameObject(GameObject root)
    {
        var lodGroup = root.GetComponentInChildren<LODGroup>(true);
        if (lodGroup == null)
        {
            Debug.LogWarning($"[LOD Tool] No LODGroup found in {root.name}");
            return false;
        }

        var lodRoot = lodGroup.gameObject;

        var skinnedMeshes = lodRoot
            .GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .Where(r => r.enabled)
            .ToArray();

        if (skinnedMeshes.Length == 0)
        {
            Debug.LogWarning($"[LOD Tool] No SkinnedMeshRenderer found in {root.name}");
            return false;
        }

        var lods = lodGroup.GetLODs();

        if (lods.Length == 0)
        {
            Debug.LogWarning($"[LOD Tool] LODGroup has no LODs in {root.name}");
            return false;
        }

        // Gán cho LOD0
        lods[0].renderers = skinnedMeshes;

        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();

        EditorUtility.SetDirty(lodGroup);

        return true;
    }
}
#endif
