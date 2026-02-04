using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AdsBrainrotSpawnPoint
{
    public List<string> brainrotIds;
    public Transform spawnPoint;

    [HideInInspector]
    public bool spawned;
}
