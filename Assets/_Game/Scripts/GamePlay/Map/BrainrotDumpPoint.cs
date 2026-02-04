using Sirenix.OdinInspector;
using UnityEngine;

public class BrainrotDumpPoint : MonoBehaviour
{
    [SerializeField] private Transform dropPoint;
    [SerializeField] private int capacity = 1;

    [SerializeField, ReadOnly] private int currentCount;

    public bool CanUse => currentCount < capacity;

    public Vector3 DropPosition => dropPoint.position;

    public void OnBrainrotDropped()
    {
        currentCount++;
    }

    public void ResetBrainrotDropped()
    {
        currentCount = 0;
    }
}
