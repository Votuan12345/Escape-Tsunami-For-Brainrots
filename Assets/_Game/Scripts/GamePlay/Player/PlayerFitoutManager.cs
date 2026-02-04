using Game.Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFitoutManager : BaseFitoutManager
{
    public void Init(PlayerData playerData)
    {
        var outFitId = playerData.EquippedOutfitId;
     
        Equip(outFitId);
    }
}
