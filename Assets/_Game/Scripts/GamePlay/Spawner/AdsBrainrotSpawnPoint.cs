using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AdsBrainrotSpawnPoint
{
    public List<string> brainrotIds;
    public Transform spawnPoint;
    public Quaternion localRot = Quaternion.Euler(0f, 90f, 0f);
    
    [HideInInspector]
    public bool spawned;
}
