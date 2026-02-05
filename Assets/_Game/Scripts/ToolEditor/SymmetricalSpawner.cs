using UnityEngine;
using Sirenix.OdinInspector;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SymmetricalSpawner : MonoBehaviour
{
    [Title("Central Object")]
    [Required]
    [Tooltip("Đối tượng ở trung tâm làm gốc")]
    public Transform centerObject;

    [Title("Spawn Settings")]
    [Min(1)]
    [Tooltip("Số lượng spawn MỖI BÊN (tổng = count x 2)")]
    public int countPerSide = 5;

    [Min(0.1f)]
    [Tooltip("Khoảng cách offset Z giữa các object (local space)")]
    public float offsetZ = 2f;

    [Title("Preview")]
    [ReadOnly]
    [ShowInInspector]
    private int TotalObjects => countPerSide * 2;

    // =====================================================
    // =================== SPAWN BUTTONS ===================
    // =====================================================

    [Button(ButtonSizes.Large), GUIColor(0.4f, 0.8f, 1f)]
    [PropertyOrder(10)]
    private void SpawnSymmetrical()
    {
        if (!ValidateSetup()) return;

#if UNITY_EDITOR
        Undo.SetCurrentGroupName("Spawn Symmetrical Objects");
        int undoGroup = Undo.GetCurrentGroup();

        // Clear old children (optional, comment nếu không muốn xóa)
        // ClearChildren();

        GameObject prefab = GetPrefabAsset(centerObject.gameObject);
        bool isPrefab = prefab != null;

        // Spawn bên TRÁI (Z âm)
        for (int i = 1; i <= countPerSide; i++)
        {
            SpawnObject(-i * offsetZ, isPrefab, prefab, $"Left_{i}");
        }

        // Spawn bên PHẢI (Z dương)
        for (int i = 1; i <= countPerSide; i++)
        {
            SpawnObject(i * offsetZ, isPrefab, prefab, $"Right_{i}");
        }

        Undo.CollapseUndoOperations(undoGroup);
        Debug.Log($"✅ Spawned {TotalObjects} objects ({countPerSide} per side)");
#endif
    }

    [Button(ButtonSizes.Medium), GUIColor(1f, 0.6f, 0.6f)]
    [PropertyOrder(11)]
    private void ClearSpawnedObjects()
    {
#if UNITY_EDITOR
        if (!EditorUtility.DisplayDialog(
            "Clear Spawned Objects",
            $"Xóa tất cả {transform.childCount - 1} objects (trừ center object)?",
            "Xóa", "Hủy"))
        {
            return;
        }

        Undo.SetCurrentGroupName("Clear Spawned Objects");
        ClearChildren();
        Debug.Log("🗑️ Cleared all spawned objects");
#endif
    }

    // =====================================================
    // =================== CORE LOGIC ======================
    // =====================================================

    private void SpawnObject(float localZ, bool isPrefab, GameObject prefab, string objName)
    {
#if UNITY_EDITOR
        GameObject newObj;

        if (isPrefab)
        {
            // Spawn prefab instance (giữ connection)
            newObj = (GameObject)PrefabUtility.InstantiatePrefab(prefab, transform);
        }
        else
        {
            // Duplicate object thường
            newObj = Instantiate(centerObject.gameObject, transform);
        }

        newObj.name = objName;

        // Set vị trí LOCAL
        newObj.transform.localPosition = new Vector3(centerObject.localPosition.x, centerObject.localPosition.y, localZ);
        newObj.transform.localRotation = Quaternion.identity;
        newObj.transform.localScale = centerObject.localScale;

        Undo.RegisterCreatedObjectUndo(newObj, "Spawn Object");
#endif
    }

    private void ClearChildren()
    {
#if UNITY_EDITOR
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (child == centerObject) continue;

            Undo.DestroyObjectImmediate(child.gameObject);
        }
#endif
    }

    private bool ValidateSetup()
    {
        if (centerObject == null)
        {
            Debug.LogError("❌ Center Object chưa được gán!");
            return false;
        }

        if (centerObject.parent != transform)
        {
            Debug.LogWarning("⚠️ Center Object không phải con của spawner này");
        }

        return true;
    }

    private GameObject GetPrefabAsset(GameObject obj)
    {
#if UNITY_EDITOR
        return PrefabUtility.GetCorrespondingObjectFromSource(obj);
#else
        return null;
#endif
    }

    // =====================================================
    // =================== GIZMOS ==========================
    // =====================================================

    [Title("Gizmos")]
    [Tooltip("Hiển thị preview vị trí spawn")]
    public bool showGizmos = true;

    [ShowIf("showGizmos")]
    public Color gizmoColor = new Color(0.3f, 1f, 0.3f, 0.6f);

    private void OnDrawGizmos()
    {
        if (!showGizmos || centerObject == null) return;

        Gizmos.color = gizmoColor;

        for (int i = 1; i <= countPerSide; i++)
        {
            Vector3 pos = centerObject.position + transform.forward * (-i * offsetZ);
            Gizmos.DrawWireCube(pos, Vector3.one * 0.5f);
        }

        for (int i = 1; i <= countPerSide; i++)
        {
            Vector3 pos = centerObject.position + transform.forward * (i * offsetZ);
            Gizmos.DrawWireCube(pos, Vector3.one * 0.5f);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(centerObject.position, 0.3f);
    }
}
