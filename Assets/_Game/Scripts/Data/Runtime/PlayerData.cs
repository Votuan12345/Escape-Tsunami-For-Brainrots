using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PlayerData
{
    [SerializeField] private bool isSoundOn;
    [SerializeField] private bool isMusicOn;
    [SerializeField] private bool isVibrateOn;

    [SerializeField] private int money;
    [SerializeField] private int strengthLevel;
    [SerializeField] private int speedLevel;
    [SerializeField] private int cup;

    [SerializeField] private List<string> brainrotsCollected;
    [SerializeField] private List<EquippedInventory> equippedInventories;
    [SerializeField] private List<string> roomVips;
    [SerializeField] private string equippedOutfitId;
    [SerializeField] bool tutorialPickupBrainrotDone;
    
    public bool IsSoundOn { get => isSoundOn; set => isSoundOn = value; }
    public bool IsMusicOn { get => isMusicOn; set => isMusicOn = value; }
    public bool IsVibrateOn { get => isVibrateOn; set => isVibrateOn = value; }
    public int Money => money;
    public int StrengthLevel => strengthLevel;
    public IReadOnlyList<string> BrainrotsCollected => brainrotsCollected;
    public int Cup { get => cup; set => cup = value; }
    public IReadOnlyList<EquippedInventory> EquippedInventories => equippedInventories;
    public string EquippedOutfitId => equippedOutfitId;
    public bool TutorialPickupBrainrotDone { get => tutorialPickupBrainrotDone; set => tutorialPickupBrainrotDone = value; }
    public List<string> RoomVips => roomVips;
    
    public int SpeedLevel
    {
        get => speedLevel;
        set => speedLevel = value;
    }

    public PlayerData()
    {
        money = 0;
        strengthLevel = 1;
        cup = 0;
        isMusicOn = true;
        isSoundOn = true;
        isVibrateOn = true;
        equippedOutfitId = "";
        tutorialPickupBrainrotDone = false;
        speedLevel = 1;
        
        brainrotsCollected = new List<string>();
        equippedInventories = new List<EquippedInventory>();
        roomVips = new List<string>();
    }

    public PlayerData(bool isSoundOn, bool isMusicOn, bool isVibrateOn, int money, int strengthLevel, 
        int cup, List<string> brainrotsCollected, List<EquippedInventory> equippedInventories)
    {
        this.isSoundOn = isSoundOn;
        this.isMusicOn = isMusicOn;
        this.isVibrateOn = isVibrateOn;
        this.money = money;
        this.strengthLevel = strengthLevel;
        this.cup = cup;
        this.brainrotsCollected = brainrotsCollected;
        this.equippedInventories = equippedInventories;
    }

    public void SetStrengthLevel(int value)
    {
        strengthLevel = Mathf.Max(1, value);
    }
    
    public void SetSpeedLevel(int value)
    {
        speedLevel = Mathf.Max(1, value);
    }
    
    public void SetMoney(int value)
    {
        money = Mathf.Max(0, value);
    }

    public bool UpdateBrainrotsCollected(string idBrainrot)
    {
        if(brainrotsCollected.Contains(idBrainrot)) return false;

        brainrotsCollected.Add(idBrainrot);

        return true;
    }
    
    public bool UpdateRoomVipCollected(string roomVipId)
    {
        if (roomVips.Contains(roomVipId)) return false;

        roomVips.Add(roomVipId);

        return true;
    }
    
    public bool HasBrainrot(string id)
    {
        return brainrotsCollected.Contains(id);
    }

    #region Inventory Equip Logic

    public void EquipInventory(InventoryType type, string inventoryId)
    {
        for (int i = 0; i < equippedInventories.Count; i++)
        {
            if (equippedInventories[i].type == type)
            {
                equippedInventories[i].inventoryId = inventoryId;
                return;
            }
        }

        equippedInventories.Add(new EquippedInventory
        {
            type = type,
            inventoryId = inventoryId
        });
    }

    public void UnequipInventory(InventoryType type)
    {
        equippedInventories.RemoveAll(e => e.type == type);
    }

    public string GetEquippedInventoryId(InventoryType type)
    {
        var data = equippedInventories.Find(e => e.type == type);
        return data?.inventoryId;
    }

    public bool HasWeapon()
    {
        return equippedInventories.Any(e => e.type == InventoryType.Weapon);
    }

    public bool HasOutfit()
    {
        return !string.IsNullOrEmpty(equippedOutfitId);
    }

    public void SetEquippedOutfitId(string equippedOutfitId)
    {
        this.equippedOutfitId = equippedOutfitId;
    }

    #endregion
}

[Serializable]
public class EquippedInventory
{
    public InventoryType type;
    public string inventoryId;
}
