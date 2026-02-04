using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcFitoutManager : BaseFitoutManager
{
    public void Init()
    {
        EquipRandomFitout();
    }

    private void EquipRandomFitout()
    {
        if (fitoutMap == null) return;

        var keys = new List<string>(fitoutMap.Keys);
        var randomId = keys[Random.Range(0, keys.Count)];

        Equip(randomId);
    }
}
