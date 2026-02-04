using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class BrainrotDumpRegistry : MonoBehaviour
{
    [SerializeField] private List<BrainrotDumpPoint> dumpPoints = new();

    [Button("Find Brainrot DumpPoint")]
    public void FindBrainrotDumpPoint()
    {
        dumpPoints.Clear();
        dumpPoints.AddRange(GetComponentsInChildren<BrainrotDumpPoint>());
    }

    public BrainrotDumpPoint GetAvailablePoint()
    {
        foreach (var p in dumpPoints)
            if (p.CanUse)
                return p;

        return null;
    }
}
