using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
using UnityEditor;
#endif

public class ObjectSpawner : MonoBehaviour
{
#if UNITY_EDITOR

    [Title("Spawn Settings")]
    [Tooltip("Base prefab to spawn")]
    public GameObject prefab;

    [Tooltip("Number of objects to spawn")]
    [MinValue(1)]
    public int amount = 5;

    [Title("Offset Settings")]
    [Tooltip("Offset distance on X axis")]
    public float offsetX = 1f;

    [Tooltip("Offset distance on Y axis")]
    public float offsetY = 0f;

    [Tooltip("Offset distance on Z axis")]
    public float offsetZ = 0f;

    [Title("Options")]
    [Tooltip("Set spawned objects as children of this object")]
    public bool setAsChild = true;

    [Tooltip("Name prefix for spawned objects")]
    public string namePrefix = "Object_";

    [Title("Preview")]
    [ReadOnly]
    [ShowInInspector]
    private string previewInfo =>
        $"Will spawn {amount} objects with offset ({offsetX}, {offsetY}, {offsetZ})";

    [Button("Spawn Objects", ButtonSizes.Large)]
    [GUIColor(0.4f, 0.8f, 1f)]
    public void SpawnObjects()
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned!");
            return;
        }

        if (setAsChild)
        {
            ClearChildren();
        }

        Vector3 startPosition = new Vector3(0, 0, 0);
        Vector3 offset = new Vector3(offsetX, offsetY, offsetZ);

        for (int i = 0; i < amount; i++)
        {
            Vector3 spawnPosition = startPosition + (offset * i);
            GameObject newObj = Instantiate(prefab);
            newObj.name = $"{namePrefix}{i + 1}";

            if (setAsChild)
            {
                newObj.transform.SetParent(transform);
            }

            newObj.transform.localPosition = spawnPosition;
        }

        Debug.Log($"Successfully spawned {amount} objects!");
    }

    [Button("Clear All Spawned Objects")]
    [GUIColor(1f, 0.4f, 0.4f)]
    public void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        Debug.Log("All child objects cleared!");
    }

    [Title("Spawn Pattern Options")]
    [BoxGroup("Advanced")]
    [Tooltip("Choose spawn pattern")]
    public SpawnPattern pattern = SpawnPattern.Line;

    [BoxGroup("Advanced")]
    [ShowIf("pattern", SpawnPattern.Grid)]
    [Tooltip("Number of rows in grid")]
    public int rows = 3;

    [BoxGroup("Advanced")]
    [ShowIf("pattern", SpawnPattern.Circle)]
    [Tooltip("Circle radius")]
    public float radius = 5f;

    [BoxGroup("Advanced")]
    [Button("Spawn By Pattern")]
    [GUIColor(0.4f, 1f, 0.8f)]
    public void SpawnByPattern()
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned!");
            return;
        }

        if (setAsChild)
        {
            ClearChildren();
        }

        switch (pattern)
        {
            case SpawnPattern.Line:
                SpawnObjects();
                break;

            case SpawnPattern.Grid:
                SpawnGrid();
                break;

            case SpawnPattern.Circle:
                SpawnCircle();
                break;
        }
    }

    private void SpawnGrid()
    {
        int columns = Mathf.CeilToInt((float)amount / rows);
        int index = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                if (index >= amount) break;

                Vector3 spawnPosition = transform.position + new Vector3(
                    col * offsetX,
                    row * offsetY,
                    0
                );

                GameObject newObj = Instantiate(prefab, spawnPosition, Quaternion.identity);
                newObj.name = $"{namePrefix}{index + 1}";

                if (setAsChild)
                {
                    newObj.transform.SetParent(transform);
                }

                index++;
            }

            if (index >= amount) break;
        }

        Debug.Log($"Successfully spawned {amount} objects in grid pattern!");
    }

    private void SpawnCircle()
    {
        float anglePerObject = 360f / amount;

        for (int i = 0; i < amount; i++)
        {
            float angle = i * anglePerObject * Mathf.Deg2Rad;

            Vector3 spawnPosition = transform.position + new Vector3(
                Mathf.Cos(angle) * radius,
                offsetY * i,
                Mathf.Sin(angle) * radius
            );

            GameObject newObj = Instantiate(prefab, spawnPosition, Quaternion.identity);
            newObj.name = $"{namePrefix}{i + 1}";

            // Make object face center
            newObj.transform.LookAt(transform.position);

            if (setAsChild)
            {
                newObj.transform.SetParent(transform);
            }
        }

        Debug.Log($"Successfully spawned {amount} objects in circle pattern!");
    }

    public enum SpawnPattern
    {
        Line,    // Spawn in straight line
        Grid,    // Spawn in grid layout
        Circle   // Spawn in circle layout
    }

#endif
}
